using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using FossTech.Data;
using FossTech.Helpers;
using FossTech.Models;
using InstaSharp.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Razorpay.Api;
using FossTech.Helpers;
using FossTech.Models;

namespace FossTech.Controllers
{
    [Authorize]
    public class BuyNowController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private IRazorPayConfiguration _razorPay;

        private readonly IEmailService _emailService;
        private readonly IEmailConfiguration _emailConfiguration;
        private readonly ITemplateHelper _templateHelper;

        public BuyNowController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IInstaMojoConfiguration instaMojo, IRazorPayConfiguration razorPay, IEmailConfiguration emailConfiguration, ITemplateHelper templateHelper, IEmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _razorPay = razorPay;
            _emailConfiguration = emailConfiguration;
            _templateHelper = templateHelper;
            _emailService = emailService;
        }

        public async Task<IActionResult> Index(int productId, int qty, int? variantId)
        {
            if (productId == 0 || qty == 0)
            {
                return BadRequest();
            }

            ApplicationUser user = await _userManager.GetUserAsync(HttpContext.User);

            var addresses = await _context.Addresses.Where(u => u.UserId == user.Id).ToListAsync();
            ViewData["productId"] = productId;
            ViewData["qty"] = qty;
            ViewData["variantId"] = variantId;
            ViewData["Addresses"] = addresses;

            return View();
        }
        public IActionResult ThankYou()
        {
            return View();
        }
        public IActionResult ThankYou2()
        {
            return View();
        }

        public async Task<IActionResult> Address(Address address, int productId, int qty, int? variantId)
        {
            if (!ModelState.IsValid)
            {
                ViewData["productId"] = productId;
                ViewData["qty"] = qty;
                ViewData["variantId"] = variantId;

                return View(nameof(Index), address);
            }
            ApplicationUser user = await _userManager.GetUserAsync(HttpContext.User);
            address.UserId = user.Id;
            _context.Add(address);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PaymentOptions), new { addressId = address.Id, productId, qty, variantId });
        }

        public async Task<IActionResult> CheckOutOptions(int productId, int qty)
        {
            if (productId == 0 || qty == 0)
            {
                return BadRequest();
            }

            var cOptions = new ACheckoutoptions
            {
                ProductId = productId,
                Qty = qty
            };

            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                return NotFound();
            }
            var subtotal = (double)(product.FinalPrice * qty);

            ViewData["Items"] = subtotal;

            return View(cOptions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckOutOptions(string PaymentMode, int productId, int qty)
        {
            if (productId == 0 || qty == 0)
            {
                return BadRequest();
            }
            double subtotal = 0;

            var product = await _context.Products.FindAsync(productId);
            subtotal = (double)(product.FinalPrice * qty);

            ViewData["Items"] = subtotal;


            if (PaymentMode == null)
            {
                ModelState.AddModelError("PaymentMode", "Please Select Payment Mode.");
                var cOptions = new ACheckoutoptions
                {
                    ProductId = productId,
                    Qty = qty
                };

                return View(cOptions);
            }

            ApplicationUser user = await _userManager.GetUserAsync(HttpContext.User);



            if (PaymentMode == "payOnline")
            {

                try
                {
                    var transactionId = Guid.NewGuid().ToString();

                    #region   1. Create Payment Order

                    RazorpayClient client = new RazorpayClient(_razorPay.KeyID, _razorPay.KeySecret);

                    Dictionary<string, object> options = new Dictionary<string, object>();
                    options.Add("amount", Convert.ToInt64(Math.Round(subtotal * 100)));
                    options.Add("currency", "INR");
                    options.Add("payment_capture", true);
                    Razorpay.Api.Order order = client.Order.Create(options);

                    var orderId = order["id"].ToString();
                    var orderJson = order.Attributes.ToString();
                    return Ok(orderJson);




                    #endregion

                }
                catch (BaseException ex)
                {
                    throw ex;
                }
                catch (Exception ex)
                {
                    throw ex;
                }

                return BadRequest();
            }

            if (PaymentMode == "payAtShop")
            {
                var order = new FossTech.Models.Order
                {
                    UserId = user.Id,
                    AddressId = null,
                    PaymentStatus = "Pay At Shop",
                    //TransactionId = transactionId,
                    Amount = subtotal,
                };
                _context.Add(order);
                await _context.SaveChangesAsync();

                OrderProduct orderProduct = new OrderProduct
                {
                    ProductId = product.Id,
                    OrderId = order.Id,
                    Quantity = qty
                };
                _context.Add(orderProduct);


                await _context.SaveChangesAsync();


                return View(nameof(ThankYou));
            }

            return BadRequest();
        }


        [HttpGet]
        public async Task<IActionResult> PaymentOptions(int addressId, int productId, int qty, int? variantId, string CouponCode)
        {
            if (addressId == 0 || productId == 0 || qty == 0)
            {
                return BadRequest();
            }
            ApplicationUser user = await _userManager.GetUserAsync(HttpContext.User);


            double items = 0;
            double delivery = 0;
            double subtotal = 0;
            double ordertotal;
            double coupon = 0;

            var product = await _context.Products
                .Include(x => x.Deals)
                .FirstOrDefaultAsync(x => x.Id == productId);

            var deal = product.Deals.FirstOrDefault(x => x.Date.ToString() == DateTime.Today.AddDays(1).ToString());
            if (deal != null)
            {
                items = (double)(deal.Price * qty);
            }
            else if (variantId != null)
            {
                var variant = await _context.Variants.FindAsync(variantId);
                if (variant == null)
                {
                    return BadRequest();
                }

                items = (double)(variant.FinalPrice * qty);
            }
            else
            {
                items = (double)(product.FinalPrice * qty);
            }

            if (CouponCode != null)
            {
                var couponData = await _context.Coupons.Where(x => x.IsActive == true)
                    .Where(x => x.Code == CouponCode.Trim() || x.Name == CouponCode.Trim())
                    .Where(x => x.ExpiryDate > DateTime.Now)
                    .FirstOrDefaultAsync();
                if (couponData != null)
                {
                    if (couponData.CouponType == "0" && items > couponData.MinimumAmount)
                    {
                        coupon = (items * couponData.Discount / 100);
                    }
                    else if (couponData.CouponType == "1" && items > couponData.MinimumAmount)
                    {
                        coupon = couponData.Discount;
                    }
                }
            }
            subtotal = items + delivery;
            ordertotal = items + delivery - coupon;
            if (ordertotal < 0) ordertotal = 0;

            ViewData["items"] = items;
            ViewData["delivery"] = delivery;
            ViewData["subtotal"] = subtotal;
            ViewData["ordertotal"] = ordertotal;
            ViewData["coupon"] = coupon;


            var transactionId = Guid.NewGuid().ToString();

            RazorpayClient client = new RazorpayClient(_razorPay.KeyID, _razorPay.KeySecret);

            // Generate random receipt number for order
            //Random randomObj = new Random();

            long rzpAmount = Convert.ToInt64(Math.Round(ordertotal * 100));
            Dictionary<string, object> options = new Dictionary<string, object>();
            options.Add("amount", rzpAmount);  // Amount will be in paise
            options.Add("receipt", transactionId);
            options.Add("currency", "INR");
            options.Add("payment_capture", "0");


            Razorpay.Api.Order orderResponse = client.Order.Create(options);
            string orderId = orderResponse["id"].ToString();

            //Payment payment = client.Payment.Fetch(orderId);

            //return Ok(payment);


            var aPaymentOptions = new APaymentOptions
            {
                AddressId = addressId,
                ProductId = productId,
                Qty = qty,
                orderId = orderId,
                razorpayKey = _razorPay.KeyID,
                amount = rzpAmount,
                currency = "INR",
                name = user.FullName,
                email = user.Email,
                contactNumber = user.PhoneNumber,
                CouponCode = CouponCode?.Trim(),
                VariantId = variantId
            };

            return View(aPaymentOptions);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PaymentOptions(int AddressId, string PaymentOption, int productId, int qty, int? variantId, string CouponCode)
        {

            double items = 0;
            double delivery = 0;
            double subtotal = 0;
            double ordertotal;
            double coupon = 0;

            var product = await _context.Products.FindAsync(productId);
            items = (double)(product.FinalPrice * qty);

            if (CouponCode != null)
            {
                var couponData = await _context.Coupons.Where(x => x.IsActive == true)
                    .Where(x => x.Code == CouponCode.Trim() || x.Name == CouponCode.Trim())
                    .Where(x => x.ExpiryDate > DateTime.Now)
                    .FirstOrDefaultAsync();
                if (couponData != null)
                {
                    if (couponData.CouponType == "0" && items > couponData.MinimumAmount)
                    {
                        coupon = (items * couponData.Discount / 100);
                    }
                    else if (couponData.CouponType == "1" && items > couponData.MinimumAmount)
                    {
                        coupon = couponData.Discount;
                    }
                }
            }
            subtotal = items + delivery;
            ordertotal = items + delivery - coupon;

            ViewData["items"] = items;
            ViewData["delivery"] = delivery;
            ViewData["subtotal"] = subtotal;
            ViewData["ordertotal"] = ordertotal;
            ViewData["coupon"] = coupon;

            if (PaymentOption == null || AddressId == 0 || productId == 0 || qty == 0)
            {
                ModelState.AddModelError("PaymentOption", "Please Select Payment option.");

                var aPaymentOptions = new APaymentOptions
                {
                    AddressId = AddressId,
                    ProductId = productId,
                    Qty = qty
                };
                return View(aPaymentOptions);
            }

            ApplicationUser user = await _userManager.GetUserAsync(HttpContext.User);
            var add = await _context.Addresses.FirstOrDefaultAsync(i => i.Id == AddressId);

            if (add == null)
            {
                return BadRequest();
            }


            if (PaymentOption == "cashOnDelivery")
            {
                var order = new FossTech.Models.Order
                {
                    UserId = user.Id,
                    AddressId = add.Id,
                    PaymentStatus = "Cash on Delivery",
                    //TransactionId = transactionId,
                    Amount = ordertotal,
                };
                _context.Add(order);
                await _context.SaveChangesAsync();

                OrderProduct orderProduct = new OrderProduct
                {
                    ProductId = product.Id,
                    OrderId = order.Id,
                    Quantity = qty
                };
                _context.Add(orderProduct);

                await _context.SaveChangesAsync();

                if (variantId != null)
                {
                    var variant = await _context.Variants
                    .Include(x => x.VariantOptions)
                    .ThenInclude(x => x.Option)
                    .Include(x => x.VariantOptions)
                    .ThenInclude(x => x.OptionValue)
                    .FirstOrDefaultAsync(x => x.Id == variantId);

                    foreach (var variantOption in variant.VariantOptions)
                    {
                        var orderProductOption = new OrderProductOption
                        {
                            OrderProductId = orderProduct.Id,
                            Name = variantOption.Option.Name,
                            Value = variantOption.OptionValue.Text
                        };
                        _context.Add(orderProductOption);
                    }
                    await _context.SaveChangesAsync();
                }

                var emailOrder = await _context.Orders
                   .Include(u => u.User)
                   .Include(a => a.Address)
                   .Include(p => p.OrderProducts)
                   .ThenInclude(p => p.Product)
                   .ThenInclude(i => i.Images)
                   .FirstOrDefaultAsync(m => m.Id == order.Id);

                try
                {

                    string adminEmail = !string.IsNullOrEmpty(_emailConfiguration?.OrderEmail)
                        ? _emailConfiguration.OrderEmail
                        : "devtravels1989@gmail.com";

                    // 1. Send Order Notification to Admin (devtravels1989@gmail.com)
                    EmailService.EmailMessage adminEmailMessage = new EmailService.EmailMessage
                    {
                        FromAddress = new EmailService.EmailAddress
                        {
                            Name = _emailConfiguration.Name ?? "Chalo Mumbai Darshan",
                            Address = _emailConfiguration.SmtpUsername
                        },
                        ToAddress = new EmailService.EmailAddress
                        {
                            Name = _emailConfiguration.Name ?? "Admin",
                            Address = adminEmail
                        },
                        Subject = "You received an order! #" + emailOrder.Id,
                        Content = await _templateHelper.GetTemplateHtmlAsStringAsync("Templates/OrderAdmin", emailOrder)
                    };
                    _emailService.Send(adminEmailMessage);

                    // 2. Send Order Confirmation to Customer
                    if (emailOrder?.Address != null && !string.IsNullOrWhiteSpace(emailOrder.Address.Email))
                    {
                        try
                        {
                            EmailService.EmailMessage customerEmailMessage = new EmailService.EmailMessage
                            {
                                FromAddress = new EmailService.EmailAddress
                                {
                                    Name = _emailConfiguration.Name ?? "Chalo Mumbai Darshan",
                                    Address = _emailConfiguration.SmtpUsername
                                },
                                ReplyToAddress = new EmailService.EmailAddress
                                {
                                    Name = _emailConfiguration.Name ?? "Chalo Mumbai Darshan",
                                    Address = adminEmail
                                },
                                ToAddress = new EmailService.EmailAddress
                                {
                                    Name = emailOrder.Address.FullName ?? "Customer",
                                    Address = emailOrder.Address.Email
                                },
                                Subject = "Booking Confirmation - CHALO MUMBAI #" + emailOrder.Id,
                                Content = await _templateHelper.GetTemplateHtmlAsStringAsync("Templates/Order", emailOrder)
                            };
                            _emailService.Send(customerEmailMessage);
                        }
                        catch (Exception exCust)
                        {
                            Console.WriteLine("Error sending customer email in BuyNow Complete: " + exCust.Message);
                        }
                    }
                }
                catch (Exception)
                {
                    return RedirectToAction(nameof(ThankYou));
                }

                return RedirectToAction(nameof(ThankYou));
            }
            return BadRequest();

        }



        [HttpPost]
        public async Task<ActionResult> Complete(string rzp_paymentid, string rzp_orderid, int productId, int qty, int addressId, int? variantId)
        {
            ApplicationUser user = await _userManager.GetUserAsync(HttpContext.User);


            // Payment data comes in url so we have to get it from url

            // This id is razorpay unique payment id which can be use to get the payment details from razorpay server
            string paymentId = rzp_paymentid;

            // This is orderId
            string orderId = rzp_orderid;

            Razorpay.Api.RazorpayClient client = new Razorpay.Api.RazorpayClient(_razorPay.KeyID, _razorPay.KeySecret);

            Razorpay.Api.Payment payment = client.Payment.Fetch(paymentId);

            // This code is for capture the payment 
            Dictionary<string, object> options = new Dictionary<string, object>();
            options.Add("amount", payment.Attributes["amount"]);
            Payment paymentCaptured = payment.Capture(options);
            string amt = paymentCaptured.Attributes["amount"];

            var product = await _context.Products.FindAsync(productId);

            var order = new FossTech.Models.Order
            {
                AddressId = addressId,
                UserId = user.Id,
                TransactionId = orderId,
                Amount = Double.Parse(amt) / 100,
                PaymentId = paymentId,
            };
            if (paymentCaptured.Attributes["status"] == "captured")
            {
                order.PaymentStatus = "Paid";
            }
            else
            {
                order.PaymentStatus = "Failed";
            }

            _context.Add(order);
            await _context.SaveChangesAsync();

            OrderProduct orderProduct = new OrderProduct
            {
                ProductId = product.Id,
                OrderId = order.Id,
                Quantity = qty
            };
            _context.Add(orderProduct);

            await _context.SaveChangesAsync();

            if (variantId != null)
            {
                var variant = await _context.Variants
                .Include(x => x.VariantOptions)
                .ThenInclude(x => x.Option)
                .Include(x => x.VariantOptions)
                .ThenInclude(x => x.OptionValue)
                .FirstOrDefaultAsync(x => x.Id == variantId);

                foreach (var variantOption in variant.VariantOptions)
                {
                    var orderProductOption = new OrderProductOption
                    {
                        OrderProductId = orderProduct.Id,
                        Name = variantOption.Option.Name,
                        Value = variantOption.OptionValue.Text
                    };
                    _context.Add(orderProductOption);
                }
                await _context.SaveChangesAsync();
            }


            if (paymentCaptured.Attributes["status"] == "captured")
            {
                var emailOrder = await _context.Orders
                  .Include(u => u.User)
                  .Include(a => a.Address)
                  .Include(p => p.OrderProducts)
                  .ThenInclude(p => p.Product)
                  .ThenInclude(i => i.Images)
                  .FirstOrDefaultAsync(m => m.Id == order.Id);

                string adminEmail = !string.IsNullOrEmpty(_emailConfiguration?.OrderEmail)
                    ? _emailConfiguration.OrderEmail
                    : "devtravels1989@gmail.com";

                // 1. Send Order Notification to Admin (devtravels1989@gmail.com)
                EmailService.EmailMessage adminEmailMessage = new EmailService.EmailMessage
                {
                    FromAddress = new EmailService.EmailAddress
                    {
                        Name = _emailConfiguration.Name ?? "Chalo Mumbai Darshan",
                        Address = _emailConfiguration.SmtpUsername
                    },
                    ToAddress = new EmailService.EmailAddress
                    {
                        Name = _emailConfiguration.Name ?? "Admin",
                        Address = adminEmail
                    },
                    Subject = "You received an order! #" + emailOrder.Id,
                    Content = await _templateHelper.GetTemplateHtmlAsStringAsync("Templates/OrderAdmin", emailOrder)
                };
                _emailService.Send(adminEmailMessage);

                // 2. Send Order Confirmation to Customer
                if (emailOrder?.Address != null && !string.IsNullOrWhiteSpace(emailOrder.Address.Email))
                {
                    try
                    {
                        EmailService.EmailMessage customerEmailMessage = new EmailService.EmailMessage
                        {
                            FromAddress = new EmailService.EmailAddress
                            {
                                Name = _emailConfiguration.Name ?? "Chalo Mumbai Darshan",
                                Address = _emailConfiguration.SmtpUsername
                            },
                            ReplyToAddress = new EmailService.EmailAddress
                            {
                                Name = _emailConfiguration.Name ?? "Chalo Mumbai Darshan",
                                Address = adminEmail
                            },
                            ToAddress = new EmailService.EmailAddress
                            {
                                Name = emailOrder.Address.FullName ?? "Customer",
                                Address = emailOrder.Address.Email
                            },
                            Subject = "Booking Confirmation - CHALO MUMBAI #" + emailOrder.Id,
                            Content = await _templateHelper.GetTemplateHtmlAsStringAsync("Templates/Order", emailOrder)
                        };
                        _emailService.Send(customerEmailMessage);
                    }
                    catch (Exception exCust)
                    {
                        Console.WriteLine("Error sending customer email in BuyNow VerifyRazorPayPayment: " + exCust.Message);
                    }
                }

                return RedirectToAction("ThankYou");
            }
            else
            {
                return RedirectToAction("PaymentFailed");
            }
        }
        public IActionResult PaymentFailed()
        {
            return View();
        }
        public class APaymentOptions
        {
            public string razorpayKey;
            public double amount;
            public string currency;
            public string name;
            public string orderId;
            public string email;
            public string contactNumber;

            public string CouponCode { get; set; }
            public int AddressId { get; set; }
            [Required]
            public string PaymentOption { get; set; }

            public int ProductId { get; set; }
            public int Qty { get; set; }
            public int? VariantId { get; set; }
        }
        public class ACheckoutoptions
        {
            [Required]
            public string PaymentMode { get; set; }

            public int ProductId { get; set; }
            public int Qty { get; set; }
        }

        public class OrderModel
        {
            public string orderId { get; set; }
            public string razorpayKey { get; set; }
            public double amount { get; set; }
            public string currency { get; set; }
            public string name { get; set; }
            public string email { get; set; }
            public string contactNumber { get; set; }
            public string address { get; set; }
            public string description { get; set; }
        }
    }
}

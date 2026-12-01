using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using InstaSharp;
using InstaSharp.Exceptions;
using InstaSharp.Interface;
using InstaSharp.Model;
using InstaSharp.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using FossTech.Data;
using FossTech.Helpers;
using FossTech.Models;
using FossTech.Services;
using Order = FossTech.Models.Order;
using FossTech.ViewModels;
using FossTech.Configurations;
using System.Security.Cryptography;

namespace FossTech.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEmailService _emailService;
        private readonly IEmailConfiguration _emailConfiguration;
        private readonly ITemplateHelper _templateHelper;
        private readonly IPhonePeConfiguration _phonePeConfiguration;
        private readonly IPaytmConfiguration _paytmConfiguration;
        private readonly PaytmService _paytmService;

        public CheckoutController(IHttpContextAccessor httpContextAccessor, ApplicationDbContext context, IEmailService emailService, IEmailConfiguration emailConfiguration, ITemplateHelper templateHelper, IPhonePeConfiguration phonePeConfiguration, IPaytmConfiguration paytmConfiguration, PaytmService paytmService)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
            _emailService = emailService;
            _emailConfiguration = emailConfiguration;
            _templateHelper = templateHelper;
            _phonePeConfiguration = phonePeConfiguration;
            _paytmConfiguration = paytmConfiguration;
            _paytmService = paytmService;
            //_shipRocketService = shipRocketService;
        }

        public async Task<IActionResult> Address(Address address)
        {
            if (!ModelState.IsValid)
            {
                return View(nameof(Index), address);
            }
            string userIp = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();
            address.Ip = userIp;
            _context.Add(address);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(PaymentOptions), new { addressId = address.Id });
        }

        public async Task<IActionResult> CheckOutOptions()
        {
            string userIp = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();

            double subtotal = 0;

            foreach (var item in await _context.Carts.Include(a => a.TravelRoute).ThenInclude(i => i.RoutePickupPoints)
                .ThenInclude(x => x.PickupPoint).Where(u => u.Ip == userIp).ToListAsync())
            {
                if (item.TotalPrice != null) subtotal += (double)item.SinglePrice * item.NumberOfPassengers;
            }
            ViewData["Items"] = subtotal;

            return View();
        }
     
        [HttpGet]
        public async Task<IActionResult> PaymentOptions(string CouponCode,Address address)
        {
            string userIp = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();
            double items = 0;
            double delivery = 0;
            double subtotal = 0;
            double ordertotal;
            double coupon = 0;
            var cartDetails = await _context.Carts.Include(a => a.TravelRoute).ThenInclude(i => i.RoutePickupPoints).ThenInclude(x => x.PickupPoint).Where(x => x.Ip == userIp).ToListAsync();
            var cartCount = await _context.Carts.Include(a => a.TravelRoute).ThenInclude(i => i.RoutePickupPoints).ThenInclude(x => x.PickupPoint).Where(x => x.Ip == userIp).AnyAsync();
            if (!cartCount)
            {
                return RedirectToActionPermanent("Index", "Cart");
            }

            foreach (var item in await _context.Carts.Include(a => a.TravelRoute).ThenInclude(i => i.RoutePickupPoints)
                .ThenInclude(x => x.PickupPoint).Where(u => u.Ip == userIp).ToListAsync())
            {
                    if (item.TotalPrice != 0)
                        items += (double)item.SinglePrice * item.NumberOfPassengers;
            }

            if (CouponCode != null)
            {
                var couponData = await _context.Coupons.Where(x => x.IsActive == true).Where(x => x.Code == CouponCode.Trim())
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

            var aPaymentOptions = new APaymentOptions
            {
                amount = ordertotal * 100,
                currency = "INR",
                cart = cartDetails,
                FirstName = "",
                LastName = "",
                MobileNumber = "",
                Email = "",
                CouponCode = CouponCode ?? "",
                AddressId = 0,
                PaymentOption = "phonepe"
            };

            return View(aPaymentOptions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PaymentOptions(int AddressId, string CouponCode, string PaymentOption)
        {
            string userIp = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();
            double items = 0;
            double delivery = 0;
            double subtotal = 0;
            double ordertotal;
            double coupon = 0;

            foreach (var item in await _context.Carts
                .Include(a => a.TravelRoute)
                .ThenInclude(i => i.RoutePickupPoints)
                .ThenInclude(x => x.PickupPoint)
                .Where(u => u.Ip == userIp)
                .ToListAsync())
            {
                if (item.TotalPrice != 0)
                    items += (double)item.SinglePrice * item.NumberOfPassengers;
            }

            if (CouponCode != null)
            {
                var couponData = await _context.Coupons
                    .Where(x => x.IsActive == true)
                    .Where(x => x.Code == CouponCode.Trim())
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

            if (AddressId == 0)
            {
                ModelState.AddModelError("AddressId", "Address is required");
                return BadRequest(ModelState);
            }

            if (string.IsNullOrWhiteSpace(PaymentOption))
            {
                ModelState.AddModelError("PaymentOption", "Payment option is required");
                return BadRequest(ModelState);
            }

            var add = await _context.Addresses.FirstOrDefaultAsync(i => i.Id == AddressId);

            if (add == null)
            {
                return BadRequest();
            }

            if (!await _context.Carts.AnyAsync(u => u.Ip == userIp))
            {
                return RedirectToAction("Index", "Cart");
            }

            var transactionId = Guid.NewGuid().ToString();
            var order = new Order
            {
                Ip = userIp,
                AddressId = add.Id,
                PaymentStatus = "Pending",
                TransactionId = transactionId,
                Amount = subtotal,
            };
            _context.Add(order);
            await _context.SaveChangesAsync();

            foreach (var cart in await _context.Carts.Include(a => a.TravelRoute).ThenInclude(i => i.RoutePickupPoints)
                .ThenInclude(x => x.PickupPoint).Where(u => u.Ip == userIp).ToListAsync())
            {
                OrderProduct orderProduct = new OrderProduct
                {
                    TravelRouteId = cart.TravelRoute.Id,
                    OrderId = order.Id,
                    Quantity = cart.NumberOfPassengers
                };
                _context.Add(orderProduct);
                await _context.SaveChangesAsync();
            }

            string baseUrl = $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}";

            if (PaymentOption != null && PaymentOption.Equals("paytm", StringComparison.OrdinalIgnoreCase))
            {
                #region Paytm Payment Order
                try
                {
                    string callbackUrl = $"{baseUrl}/PaytmCallback";
                    string redirectUrl = await _paytmService.InitiatePaymentAsync(order.Id.ToString(), order.Amount, add.MobileNumber, add.Email, callbackUrl);
                    return Redirect(redirectUrl);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Paytm checkout initiation error: " + ex.Message);
                    return RedirectToAction("PaymentOptions", "Checkout", new { error = "payment-failed" });
                }
                #endregion
            }
            else
            {
                #region PhonePe Payment Order
                var pPayAmount = (int)(order.Amount * 100);
                var originalPayload = new Payload()
                {
                    merchantId = _phonePeConfiguration.MerchantId,
                    merchantTransactionId = $"{order.Id}",
                    merchantUserId = $"{order.Ip}",
                    amount = pPayAmount,
                    redirectUrl = $"{baseUrl}/Checkout/ThankYou",
                    redirectMode = "REDIRECT",
                    callbackUrl = $"{baseUrl}/PhonePeCallback",
                    mobileNumber = $"{add.MobileNumber}",
                    paymentInstrument = new
                    {
                        type = "PAY_PAGE"
                    }
                };
                string jsonPayload = JsonConvert.SerializeObject(originalPayload, Formatting.Indented);
                string base64Payload = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(jsonPayload));
                string saltKey = _phonePeConfiguration.SaltKey;
                string saltIndex = "1";
                string stringToHash = base64Payload + "/pg/v1/pay" + saltKey;
                string hashedString = FossTech.Helpers.PhonePeHash.ComputeSha256Hash(stringToHash);
                string xVerifyHeader = hashedString + "###" + saltIndex;

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("X-VERIFY", xVerifyHeader);
                    var content = new StringContent(JsonConvert.SerializeObject(new { request = base64Payload }), Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(_phonePeConfiguration.BaseURL, content);

                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();
                        var responseJson = JObject.Parse(responseContent);
                        string redirectUrl = responseJson["data"]?["instrumentResponse"]?["redirectInfo"]?["url"]?.ToString();
                        return Redirect(redirectUrl);
                    }
                    else
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();
                        return RedirectToAction("PaymentOptions", "Checkout", new { error = "payment-failed" });
                    }
                }
                #endregion
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetAddress(Address address)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Invalid address data", errors = ModelState });
            }
            
            try
            {
                string addressId = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();
                address.Ip = addressId;
                
                // Construct FullName from FirstName and LastName
                if (string.IsNullOrEmpty(address.FullName) && !string.IsNullOrEmpty(address.FirstName) && !string.IsNullOrEmpty(address.LastName))
                {
                    address.FullName = $"{address.FirstName} {address.LastName}".Trim();
                }
                
                // Set timestamps
                address.CreatedAt = DateTime.Now;
                address.LastModified = DateTime.Now;
                
                _context.Add(address);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, id = address.Id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = "Failed to save address: " + ex.Message });
            }
        }

        public class APaymentOptions
        {
            public double amount;
            public string currency;
            public string name;
            public string orderId;
            public string email;
            public string contactNumber;
            public List<Cart> cart;
            public Address Address { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string MobileNumber { get; set; }
            public string Email { get; set; }
            public string CouponCode { get; set; }
            public int AddressId { get; set; }
            [Required]
            public string PaymentOption { get; set; }


        }
        public class PaymentModes
        {
            [Required]
            public string PaymentMode { get; set; }
        }

        public class ShipingDetails
        {
            public int AdrressId { get; set; }
            public int courier_company_id { get; set; }

            public string courier_name { get; set; }

            public double Rate { get; set; }
        }

        public IActionResult ThankYou()
        {
            return View();
        }

        public IActionResult PaymentFailed()
        {
            return View();
        }
    }
}
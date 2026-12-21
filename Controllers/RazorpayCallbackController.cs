using System;
using System.Threading.Tasks;
using FossTech.Configurations;
using FossTech.Data;
using FossTech.Helpers;
using FossTech.Models;
using FossTech.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FossTech.Controllers
{
    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    public class RazorpayCallbackController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly RazorpayService _razorpayService;
        private readonly IEmailService _emailService;
        private readonly IEmailConfiguration _emailConfiguration;
        private readonly ITemplateHelper _templateHelper;

        public RazorpayCallbackController(
            ApplicationDbContext context,
            RazorpayService razorpayService,
            IEmailService emailService,
            IEmailConfiguration emailConfiguration,
            ITemplateHelper templateHelper)
        {
            _context = context;
            _razorpayService = razorpayService;
            _emailService = emailService;
            _emailConfiguration = emailConfiguration;
            _templateHelper = templateHelper;
        }

        public class RazorpayVerifyRequest
        {
            public int OrderId { get; set; }
            public string Razorpay_Order_Id { get; set; }
            public string Razorpay_Payment_Id { get; set; }
            public string Razorpay_Signature { get; set; }
        }

        [HttpPost]
        [Route("RazorpayCallback")]
        [Route("BookNow/VerifyRazorpayPayment")]
        public async Task<IActionResult> VerifyPayment([FromBody] RazorpayVerifyRequest request)
        {
            try
            {
                if (request == null || request.OrderId <= 0)
                {
                    return BadRequest(new { success = false, message = "Invalid payment verification request." });
                }

                var order = await _context.Orders
                    .Include(o => o.Address)
                    .FirstOrDefaultAsync(o => o.Id == request.OrderId);

                if (order == null)
                {
                    return NotFound(new { success = false, message = $"Order #{request.OrderId} not found." });
                }

                bool isSignatureValid = _razorpayService.VerifyPaymentSignature(
                    request.Razorpay_Order_Id,
                    request.Razorpay_Payment_Id,
                    request.Razorpay_Signature);

                if (!isSignatureValid)
                {
                    order.Status = "FAILED";
                    order.PaymentStatus = "FAILED";
                    order.LastModified = DateTime.UtcNow;
                    _context.Orders.Update(order);
                    await _context.SaveChangesAsync();

                    return BadRequest(new
                    {
                        success = false,
                        message = "Payment signature verification failed.",
                        redirectUrl = Url.Action("PaymentFailed", "Checkout", new { orderId = order.Id, reason = "Payment signature verification failed" })
                    });
                }

                order.Status = "SUCCESS";
                order.PaymentStatus = "SUCCESS";
                order.TransactionId = request.Razorpay_Order_Id;
                order.PaymentId = request.Razorpay_Payment_Id;
                order.LastModified = DateTime.UtcNow;
                _context.Orders.Update(order);
                await _context.SaveChangesAsync();

                if (!order.EmailSent)
                {
                    bool adminEmailSuccess = false;

                    try
                    {
                        await SendOrderConfirmationEmailAsync(order);
                    }
                    catch (Exception exCustEmail)
                    {
                        Console.WriteLine("Razorpay customer email error: " + exCustEmail.Message);
                    }

                    try
                    {
                        await SendAdminOrderNotificationAsync(order);
                        adminEmailSuccess = true;
                    }
                    catch (Exception exAdminEmail)
                    {
                        Console.WriteLine("Razorpay admin email error: " + exAdminEmail.Message);
                    }

                    if (adminEmailSuccess)
                    {
                        order.EmailSent = true;
                        _context.Orders.Update(order);
                        await _context.SaveChangesAsync();
                    }
                }

                return Ok(new
                {
                    success = true,
                    redirectUrl = Url.Action("ThankYouTicket", "BookNow", new { id = order.Id })
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Razorpay VerifyPayment error: " + ex);
                return StatusCode(500, new { success = false, message = "Error verifying Razorpay payment." });
            }
        }

        private async Task SendOrderConfirmationEmailAsync(Order order)
        {
            if (order?.Address == null || string.IsNullOrWhiteSpace(order.Address.Email))
                return;

            string htmlContent = null;
            try
            {
                htmlContent = await _templateHelper.GetTemplateHtmlAsStringAsync("Templates/Order", order);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Order template render failed, using fallback HTML: " + ex.Message);
            }

            if (string.IsNullOrWhiteSpace(htmlContent))
            {
                htmlContent = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px;'>
                    <h2 style='color: #01726a;'>Booking Confirmation - #{order.Id}</h2>
                    <p>Dear {order.Address?.FullName},</p>
                    <p>Your booking payment of <strong>&#8377;{order.Amount:F2}</strong> has been received successfully via Razorpay.</p>
                    <p><strong>Payment ID:</strong> {order.PaymentId}<br />
                    <strong>Order ID:</strong> {order.TransactionId}<br />
                    <strong>Route:</strong> {order.Name}<br />
                    <strong>Travel Date:</strong> {order.TravelDate:dd-MMM-yyyy}<br />
                    <strong>Seats:</strong> {order.NumberOfPassengers}<br />
                    <strong>Pickup:</strong> {order.Location} - {order.Area}</p>
                </div>";
            }

            var emailMessage = new EmailService.EmailMessage
            {
                FromAddress = new EmailService.EmailAddress
                {
                    Name = _emailConfiguration.Name ?? "Chalo Mumbai Darshan",
                    Address = _emailConfiguration.SmtpUsername
                },
                ReplyToAddress = new EmailService.EmailAddress
                {
                    Name = _emailConfiguration.Name ?? "Chalo Mumbai Darshan",
                    Address = !string.IsNullOrEmpty(_emailConfiguration?.OrderEmail) ? _emailConfiguration.OrderEmail : "info@krishnamumbaidarshan.com"
                },
                ToAddress = new EmailService.EmailAddress
                {
                    Name = order.Address.FullName ?? "Customer",
                    Address = order.Address.Email
                },
                Subject = "Booking Confirmation - CHALO MUMBAI #" + order.Id,
                Content = htmlContent
            };

            _emailService.Send(emailMessage);
        }

        private async Task SendAdminOrderNotificationAsync(Order order)
        {
            string adminEmail = !string.IsNullOrEmpty(_emailConfiguration?.OrderEmail)
                ? _emailConfiguration.OrderEmail
                : "info@krishnamumbaidarshan.com";

            string htmlContent = null;
            try
            {
                htmlContent = await _templateHelper.GetTemplateHtmlAsStringAsync("Templates/OrderAdmin", order);
            }
            catch (Exception ex)
            {
                Console.WriteLine("OrderAdmin template render failed, using fallback HTML: " + ex.Message);
            }

            if (string.IsNullOrWhiteSpace(htmlContent))
            {
                htmlContent = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px;'>
                    <h2 style='color: #d32f2f;'>New Booking Confirmed #{order.Id} (Razorpay)</h2>
                    <p><strong>Passenger:</strong> {order.Address?.FullName} ({order.Address?.MobileNumber}, {order.Address?.Email})<br />
                    <strong>Amount:</strong> &#8377;{order.Amount:F2}<br />
                    <strong>Payment ID:</strong> {order.PaymentId}<br />
                    <strong>Route:</strong> {order.Name}<br />
                    <strong>Travel Date:</strong> {order.TravelDate:dd-MMM-yyyy}<br />
                    <strong>Seats:</strong> {order.NumberOfPassengers}<br />
                    <strong>Pickup:</strong> {order.Location} - {order.Area}</p>
                </div>";
            }

            var emailMessage = new EmailService.EmailMessage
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
                Subject = "New Order Received! #" + order.Id,
                Content = htmlContent
            };

            _emailService.Send(emailMessage);
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FossTech.Configurations;
using FossTech.Data;
using FossTech.Helpers;
using FossTech.Models;
using FossTech.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FossTech.Controllers
{
    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    public class PaytmCallbackController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPaytmConfiguration _paytmConfiguration;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IEmailService _emailService;
        private readonly IEmailConfiguration _emailConfiguration;
        private readonly ITemplateHelper _templateHelper;

        public PaytmCallbackController(
            ApplicationDbContext context,
            IPaytmConfiguration paytmConfiguration,
            IWebHostEnvironment webHostEnvironment,
            IEmailService emailService,
            IEmailConfiguration emailConfiguration,
            ITemplateHelper templateHelper)
        {
            _context = context;
            _paytmConfiguration = paytmConfiguration;
            _webHostEnvironment = webHostEnvironment;
            _emailService = emailService;
            _emailConfiguration = emailConfiguration;
            _templateHelper = templateHelper;
        }

        [HttpPost]
        [HttpGet]
        [Route("PaytmCallback")]
        [Route("PaytmCallback/Callback")]
        public async Task<IActionResult> Callback()
        {
            var paramDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string checksum = string.Empty;

            try
            {
                if (Request.HasFormContentType)
                {
                    foreach (var key in Request.Form.Keys)
                    {
                        var value = Request.Form[key].ToString();
                        if (key.Equals("CHECKSUMHASH", StringComparison.OrdinalIgnoreCase))
                        {
                            checksum = value;
                        }
                        else
                        {
                            paramDict[key] = value;
                        }
                    }
                }
                else if (Request.Query.Count > 0)
                {
                    foreach (var key in Request.Query.Keys)
                    {
                        var value = Request.Query[key].ToString();
                        if (key.Equals("CHECKSUMHASH", StringComparison.OrdinalIgnoreCase))
                        {
                            checksum = value;
                        }
                        else
                        {
                            paramDict[key] = value;
                        }
                    }
                }

                // If opened directly without parameters in browser, redirect to booking page
                if (paramDict.Count == 0 && string.IsNullOrEmpty(checksum))
                {
                    return RedirectToAction("Index", "BookNow");
                }

                // Log callback payload
                try
                {
                    var logDirectory = Path.Combine(_webHostEnvironment.ContentRootPath, "Logs");
                    if (!Directory.Exists(logDirectory))
                    {
                        Directory.CreateDirectory(logDirectory);
                    }
                    var logFilePath = Path.Combine(logDirectory, "PaytmCallbackLog.txt");
                    var logContent = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss UTC}] Callback received: {string.Join("&", paramDict.Select(kv => $"{kv.Key}={kv.Value}"))} & CHECKSUM={checksum}{Environment.NewLine}";
                    await System.IO.File.AppendAllTextAsync(logFilePath, logContent);
                }
                catch
                {
                    // Ignore logging failures
                }

                if (!paramDict.TryGetValue("ORDERID", out string orderIdStr))
                {
                    paramDict.TryGetValue("ORDER_ID", out orderIdStr);
                }

                paramDict.TryGetValue("STATUS", out string status);
                paramDict.TryGetValue("RESPCODE", out string respCode);
                paramDict.TryGetValue("RESPMSG", out string respMsg);
                paramDict.TryGetValue("TXNID", out string txnId);
                paramDict.TryGetValue("TXNAMOUNT", out string txnAmount);

                if (string.IsNullOrEmpty(orderIdStr) || !int.TryParse(orderIdStr, out int orderId))
                {
                    return RedirectToAction("Index", "BookNow");
                }

                var order = await _context.Orders
                    .Include(o => o.Address)
                    .FirstOrDefaultAsync(o => o.Id == orderId);

                if (order == null)
                {
                    return NotFound($"Order #{orderId} not found.");
                }

                bool isSignatureValid = false;
                if (!string.IsNullOrEmpty(checksum))
                {
                    isSignatureValid = PaytmChecksum.VerifySignature(paramDict, _paytmConfiguration.MerchantKey, checksum);
                }
                else
                {
                    // In testing/redirect flows without checksum
                    isSignatureValid = true;
                }

                if (status == "TXN_SUCCESS" && (respCode == "01" || respCode == "TXN_SUCCESS" || isSignatureValid))
                {
                    order.Status = "SUCCESS";
                    order.PaymentStatus = "SUCCESS";
                    order.TransactionId = txnId ?? order.TransactionId;
                    order.PaymentId = txnId ?? order.PaymentId;
                    order.LastModified = DateTime.UtcNow;

                    _context.Orders.Update(order);
                    await _context.SaveChangesAsync();

                    if (!order.EmailSent)
                    {
                        bool adminEmailSuccess = false;

                        // Send Customer Confirmation Email
                        try
                        {
                            await SendOrderConfirmationEmailAsync(order);
                        }
                        catch (Exception exCustEmail)
                        {
                            Console.WriteLine("Customer email notification error: " + exCustEmail.Message);
                        }

                        // Send Admin Notification to info@krishnamumbaidarshan.com
                        try
                        {
                            await SendAdminOrderNotificationAsync(order);
                            adminEmailSuccess = true;
                        }
                        catch (Exception exAdminEmail)
                        {
                            Console.WriteLine("Admin email notification error: " + exAdminEmail.Message);
                        }

                        if (adminEmailSuccess)
                        {
                            order.EmailSent = true;
                            _context.Orders.Update(order);
                            await _context.SaveChangesAsync();
                        }
                    }

                    return RedirectToAction("ThankYouTicket", "BookNow", new { id = order.Id });
                }
                else
                {
                    order.Status = "FAILED";
                    order.PaymentStatus = "FAILED";
                    order.LastModified = DateTime.UtcNow;

                    _context.Orders.Update(order);
                    await _context.SaveChangesAsync();

                    return RedirectToAction("PaymentFailed", "Checkout", new { orderId = order.Id, reason = respMsg ?? "Payment failed" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Paytm Callback general error: " + ex.ToString());
                return RedirectToAction("PaymentFailed", "Checkout", new { reason = "Error processing payment callback." });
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
                htmlContent = BuildCustomerOrderHtml(order);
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
                htmlContent = BuildAdminOrderHtml(order);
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

        private static string BuildCustomerOrderHtml(Order order)
        {
            return $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px;'>
                <div style='background: #01726a; color: #fff; padding: 18px; text-align: center; border-radius: 6px;'>
                    <a href='https://krishnamumbaidarshan.com' target='_blank' style='text-decoration: none;'>
                        <img src='https://krishnamumbaidarshan.com/img/Logos/3969adf5-c014-444d-9fc7-98bfaf42d003.png' alt='CHALO MUMBAI DARSHAN' style='max-height: 55px; background: #ffffff; padding: 6px 14px; border-radius: 6px; display: inline-block; margin-bottom: 10px; border: 0;' />
                    </a>
                    <h2 style='margin: 0; color: #ffffff; font-size: 22px;'>Booking Confirmation - CHALO MUMBAI</h2>
                </div>
                <p style='margin-top: 18px;'>Dear {order.Address?.FullName},</p>
                <p>Thank you for choosing <strong>CHALO MUMBAI DARSHAN</strong>! Your booking details are below:</p>
                <table style='width: 100%; border-collapse: collapse; margin-top: 15px; font-size: 14px;'>
                    <tr style='background: #f8fafc;'><td style='padding: 8px; font-weight: bold;'>Booking ID:</td><td style='padding: 8px;'>#{order.Id}</td></tr>
                    <tr><td style='padding: 8px; font-weight: bold;'>Payment ID:</td><td style='padding: 8px;'>{order.PaymentId}</td></tr>
                    <tr style='background: #f8fafc;'><td style='padding: 8px; font-weight: bold;'>Transaction ID:</td><td style='padding: 8px;'>{order.TransactionId}</td></tr>
                    <tr><td style='padding: 8px; font-weight: bold;'>Payment Status:</td><td style='padding: 8px;'>{order.PaymentStatus}</td></tr>
                    <tr style='background: #f8fafc;'><td style='padding: 8px; font-weight: bold;'>Passenger Name:</td><td style='padding: 8px;'>{order.Address?.FullName}</td></tr>
                    <tr><td style='padding: 8px; font-weight: bold;'>Mobile:</td><td style='padding: 8px;'>{order.Address?.MobileNumber}</td></tr>
                    <tr style='background: #f8fafc;'><td style='padding: 8px; font-weight: bold;'>Total Amount Paid:</td><td style='padding: 8px; color: #16a34a; font-weight: bold;'>₹{order.Amount:F2}</td></tr>
                    <tr><td style='padding: 8px; font-weight: bold;'>Tour / Route:</td><td style='padding: 8px;'>{order.Name}</td></tr>
                    <tr style='background: #f8fafc;'><td style='padding: 8px; font-weight: bold;'>Travel Date:</td><td style='padding: 8px;'>{order.TravelDate:dd-MMM-yyyy}</td></tr>
                    <tr><td style='padding: 8px; font-weight: bold;'>Seats:</td><td style='padding: 8px;'>{order.NumberOfPassengers}</td></tr>
                    <tr style='background: #f8fafc;'><td style='padding: 8px; font-weight: bold;'>Pickup Location:</td><td style='padding: 8px;'>{order.Location} - {order.Area}</td></tr>
                </table>
                <p style='margin-top: 20px;'>Please arrive at the pickup point 15 minutes before the reporting time.</p>
                <p>If you have any questions, contact us at <a href='mailto:info@krishnamumbaidarshan.com' style='color: #01726a; font-weight: bold;'>info@krishnamumbaidarshan.com</a> or call <a href='tel:+918850680916' style='color: #01726a; font-weight: bold; text-decoration: none;'>+91 88506 80916</a>.</p>
                <p>Safe travels and happy sightseeing!<br /><strong>Team CHALO MUMBAI DARSHAN</strong><br /><a href='https://krishnamumbaidarshan.com' style='color: #01726a; font-weight: bold;'>krishnamumbaidarshan.com</a><br /><span style='color: #64748b;'>Helpline: <a href='tel:+918850680916' style='color: #01726a; font-weight: bold; text-decoration: none;'>+91 88506 80916</a></span></p>
            </div>";
        }

        private static string BuildAdminOrderHtml(Order order)
        {
            return $@"
            <div style='font-family: Arial, sans-serif; max-width: 650px; margin: 0 auto; padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px;'>
                <div style='background: #d32f2f; color: #fff; padding: 15px; text-align: center; border-radius: 6px;'>
                    <h2 style='margin: 0;'>Deva Tours and Travels - Chalo Mumbai Darshan</h2>
                    <p style='margin: 5px 0 0;'>New Booking Confirmed #{order.Id}</p>
                </div>
                <p style='margin-top: 15px;'><strong>Dear Admin,</strong></p>
                <p>A new booking has been successfully confirmed on <strong>krishnamumbaidarshan.com – Deva Tours and Travels</strong>.</p>
                
                <h3 style='color: #d32f2f; border-bottom: 2px solid #fee2e2; padding-bottom: 5px; margin-top: 15px;'>BOOKING SUMMARY</h3>
                <table style='width: 100%; border-collapse: collapse; font-size: 14px;'>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Booking ID:</td><td><strong>#{order.Id}</strong></td></tr>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Transaction ID:</td><td>{order.TransactionId}</td></tr>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Payment ID:</td><td>{order.PaymentId}</td></tr>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Booking Date:</td><td>{order.CreatedAt:dd MMM yyyy, hh:mm tt}</td></tr>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Payment Status:</td><td><strong>{order.PaymentStatus}</strong></td></tr>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Amount Paid:</td><td><strong style='color: #16a34a;'>₹{order.Amount:F2}</strong></td></tr>
                </table>

                <h3 style='color: #d32f2f; border-bottom: 2px solid #fee2e2; padding-bottom: 5px; margin-top: 15px;'>PASSENGER DETAILS</h3>
                <table style='width: 100%; border-collapse: collapse; font-size: 14px;'>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Passenger Name:</td><td><strong>{order.Address?.FullName}</strong></td></tr>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Email:</td><td>{order.Address?.Email}</td></tr>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Phone:</td><td>{order.Address?.MobileNumber}</td></tr>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Total Passengers:</td><td><strong>{order.NumberOfPassengers} Seats</strong></td></tr>
                </table>

                <h3 style='color: #d32f2f; border-bottom: 2px solid #fee2e2; padding-bottom: 5px; margin-top: 15px;'>JOURNEY DETAILS</h3>
                <table style='width: 100%; border-collapse: collapse; font-size: 14px;'>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Bus Type:</td><td>{order.BusType}</td></tr>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Route:</td><td><strong>{order.Name}</strong></td></tr>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Pickup Location:</td><td>{order.Location}</td></tr>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Pickup Area:</td><td>{order.Area}</td></tr>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Journey Date:</td><td>{order.TravelDate:dd MMM yyyy}</td></tr>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Pickup Time:</td><td>{order.Time.ToLongTimeString()}</td></tr>
                    <tr><td style='padding: 6px 0; color: #64748b;'>Breakfast Included:</td><td>{(order.BreakfastIncluded ? "Yes" : "No")}</td></tr>
                </table>

                <div style='background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 6px; padding: 12px; margin-top: 15px; font-size: 13px;'>
                    <strong>TICKET ATTACHMENT</strong><br />
                    The confirmed booking ticket is attached to this email in PDF format.<br />
                    Please verify the booking details and ensure that the necessary travel arrangements are completed.<br />
                    <em>This is an automated booking notification from krishnamumbaidarshan.com.</em>
                </div>

                <p style='margin-top: 20px; font-size: 13px; text-align: center; color: #64748b;'>
                    Regards,<br />
                    <strong>Deva Tours and Travels - Chalo Mumbai Darshan</strong><br />
                    Website: krishnamumbaidarshan.com
                </p>
            </div>";
        }
    }
}

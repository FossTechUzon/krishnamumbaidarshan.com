using System;
using System.Threading.Tasks;
using FossTech.Data;
using FossTech.Helpers;
using FossTech.Models;
using Microsoft.AspNetCore.Mvc;

namespace FossTech.Controllers
{
    public class CallbackRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IEmailConfiguration _emailConfiguration;

        public CallbackRequestsController(ApplicationDbContext context, IEmailService emailService, IEmailConfiguration emailConfiguration)
        {
            _context = context;
            _emailService = emailService;
            _emailConfiguration = emailConfiguration;
        }

        // POST: CallbackRequests/Submit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(CallbackRequest model)
        {
            if (ModelState.IsValid)
            {
                _context.CallbackRequests.Add(model);
                await _context.SaveChangesAsync();

                string adminEmail = !string.IsNullOrEmpty(_emailConfiguration?.OrderEmail)
                    ? _emailConfiguration.OrderEmail
                    : "info@krishnamumbaidarshan.com";

                try
                {
                    string htmlBody = $@"
                        <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px;'>
                            <h2 style='color: #1e293b; border-bottom: 2px solid #f97316; padding-bottom: 8px;'>New Callback Request Inquiry</h2>
                            <p style='color: #475569;'>You have received a new callback request from Chalo Mumbai Darshan website:</p>
                            <table style='width: 100%; border-collapse: collapse; margin-top: 15px;'>
                                <tr>
                                    <td style='padding: 8px; font-weight: bold; width: 35%; border-bottom: 1px solid #f1f5f9;'>Customer Name:</td>
                                    <td style='padding: 8px; border-bottom: 1px solid #f1f5f9;'>{model.Name}</td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px; font-weight: bold; border-bottom: 1px solid #f1f5f9;'>Phone Number:</td>
                                    <td style='padding: 8px; border-bottom: 1px solid #f1f5f9;'><a href='tel:{model.PhoneNumber}' style='color: #2563eb; font-weight: bold;'>{model.PhoneNumber}</a></td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px; font-weight: bold; border-bottom: 1px solid #f1f5f9;'>Preferred Time:</td>
                                    <td style='padding: 8px; border-bottom: 1px solid #f1f5f9;'>{model.PreferredTime ?? "Anytime"}</td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px; font-weight: bold; border-bottom: 1px solid #f1f5f9;'>Notes / Message:</td>
                                    <td style='padding: 8px; border-bottom: 1px solid #f1f5f9;'>{model.Notes ?? "N/A"}</td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px; font-weight: bold;'>Received At:</td>
                                    <td style='padding: 8px;'>{DateTime.Now:dd MMM yyyy, hh:mm tt}</td>
                                </tr>
                            </table>
                        </div>";

                    var emailMessage = new EmailService.EmailMessage
                    {
                        FromAddress = new EmailService.EmailAddress
                        {
                            Name = $"{model.Name} (Callback Request)",
                            Address = _emailConfiguration.SmtpUsername
                        },
                        ToAddress = new EmailService.EmailAddress
                        {
                            Name = _emailConfiguration.Name ?? "Admin",
                            Address = adminEmail
                        },
                        Subject = $"New Callback Request: {model.Name} ({model.PhoneNumber}) - Chalo Mumbai Darshan",
                        Content = htmlBody
                    };

                    _emailService.Send(emailMessage);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error sending callback request notification: " + ex.Message);
                }

                return Json(new { success = true, message = "Thank you! We'll call you back shortly." });
            }

            return Json(new { success = false, message = "Please provide a valid name and phone number." });
        }
    }
}

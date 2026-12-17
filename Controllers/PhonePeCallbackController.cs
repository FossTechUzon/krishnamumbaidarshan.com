using System.Text;
using FossTech.Configurations;
using FossTech.Data;
using FossTech.Helpers;
using FossTech.Models;
using FossTech.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace FossTech.Controllers
{
    public class PhonePeCallbackController : Controller
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IPhonePeConfiguration _phonePeConfiguration;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IEmailService _emailService;
        private readonly IEmailConfiguration _emailConfiguration;
        private readonly ITemplateHelper _templateHelper;

        public PhonePeCallbackController(
            IWebHostEnvironment hostingEnvironment,
            IPhonePeConfiguration phonePeConfiguration,
            ApplicationDbContext context,
            IWebHostEnvironment webHostEnvironment,
            IEmailService emailService,
            IEmailConfiguration emailConfiguration,
            ITemplateHelper templateHelper)
        {
            _hostingEnvironment = hostingEnvironment;
            _phonePeConfiguration = phonePeConfiguration;
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _emailService = emailService;
            _emailConfiguration = emailConfiguration;
            _templateHelper = templateHelper;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Index([FromBody] CheckoutOrderCompletedDto response)
        {
            using var reader = new StreamReader(Request.Body);
            var body = await reader.ReadToEndAsync();

            var logDirectory = Path.Combine(_webHostEnvironment.WebRootPath, "Logs");
            var logFilePath = Path.Combine(logDirectory, "PaymentCallbackLog.txt");

            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }
            await System.IO.File.AppendAllTextAsync(logFilePath, $"{DateTime.Now}: {body}\n\n");

            if (response.Type == "CHECKOUT_ORDER_COMPLETED")
            {
                var usma = await _context.Orders
                    .Include(x => x.Address)
                    .FirstOrDefaultAsync(x => x.PaymentId == response.Payload.OrderId
                                           || x.TransactionId == response.Payload.OrderId
                                           || x.Id.ToString() == response.Payload.OrderId);

                if (usma != null)
                {
                    usma.PaymentStatus = "SUCCESS";
                    usma.LastModified = DateTime.Now;

                    if (!usma.EmailSent)
                    {
                        try
                        {
                            await SendOrderConfirmationEmailAsync(usma);
                        }
                        catch (Exception exCust)
                        {
                            Console.WriteLine("PhonePe callback customer email err: " + exCust.Message);
                        }

                        try
                        {
                            await SendAdminOrderNotificationAsync(usma);
                        }
                        catch (Exception exAdmin)
                        {
                            Console.WriteLine("PhonePe callback admin email err: " + exAdmin.Message);
                        }

                        usma.EmailSent = true;
                    }

                    _context.Update(usma);
                    await _context.SaveChangesAsync();
                }
            }

            return Ok(response);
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
                Console.WriteLine("Order template render failed, using fallback: " + ex.Message);
            }

            if (string.IsNullOrWhiteSpace(htmlContent))
            {
                htmlContent = $@"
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
                Console.WriteLine("OrderAdmin template render failed, using fallback: " + ex.Message);
            }

            if (string.IsNullOrWhiteSpace(htmlContent))
            {
                htmlContent = $@"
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


    public class CheckoutOrderCompletedDto
    {
        public string Type { get; set; }
        public string Event { get; set; }
        public PayloadDto Payload { get; set; }
    }

    public class PayloadDto
    {
        public string MerchantId { get; set; }
        public string MerchantOrderId { get; set; }
        public string OrderId { get; set; }
        public string State { get; set; }
        public int Amount { get; set; }
        public int PayableAmount { get; set; }
        public int FeeAmount { get; set; }
        public long ExpireAt { get; set; }
        public Dictionary<string, object> MetaInfo { get; set; }
        public List<PaymentDetailDto> PaymentDetails { get; set; }
    }

    public class PaymentDetailDto
    {
        public string TransactionId { get; set; }
        public string PaymentMode { get; set; }
        public long Timestamp { get; set; }
        public int Amount { get; set; }
        public int PayableAmount { get; set; }
        public int FeeAmount { get; set; }
        public string State { get; set; }
        public InstrumentDto Instrument { get; set; }
        public RailDto Rail { get; set; }
        public List<SplitInstrumentDto> SplitInstruments { get; set; }
    }

    public class InstrumentDto
    {
        public string Type { get; set; }
        public string Ifsc { get; set; }
        public string AccountType { get; set; }
    }

    public class RailDto
    {
        public string Type { get; set; }
        public string Utr { get; set; }
        public string UpiTransactionId { get; set; }
    }

    public class SplitInstrumentDto
    {
        public InstrumentDto Instrument { get; set; }
        public RailDto Rail { get; set; }
        public int Amount { get; set; }
    }
}

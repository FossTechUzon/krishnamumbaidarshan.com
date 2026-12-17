using FossTech.Data;
using FossTech.Extensions;
using FossTech.Helpers;
using FossTech.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace FossTech.Controllers
{
    public class QuotesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IEmailConfiguration _emailConfiguration;
        private readonly ITemplateHelper _templateHelper;
        public QuotesController(ApplicationDbContext context, IEmailService emailService, IEmailConfiguration emailConfiguration, ITemplateHelper templateHelper)
        {
            _context = context;
            _emailService = emailService;
            _emailConfiguration = emailConfiguration;
            _templateHelper = templateHelper;
        }

        // GET: FossTech/Quotes
        public async Task<IActionResult> Index()
        {
            ViewBag.Vendors = await _context.Vendors.ToListAsync();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Quotes quotes)
        {
            if (ModelState.IsValid)
            {
                _context.Add(quotes);
                await _context.SaveChangesAsync();
                string adminEmail = !string.IsNullOrEmpty(_emailConfiguration?.OrderEmail)
                    ? _emailConfiguration.OrderEmail
                    : "info@krishnamumbaidarshan.com";

                try
                {
                    EmailService.EmailMessage emailMessage = new EmailService.EmailMessage
                    {
                        FromAddress = new EmailService.EmailAddress
                        {
                            Name = $"{quotes.YourName} (Chalo Mumbai Darshan Inquiry)",
                            Address = _emailConfiguration.SmtpUsername
                        },
                        ReplyToAddress = !string.IsNullOrWhiteSpace(quotes.EmailId) ? new EmailService.EmailAddress
                        {
                            Name = quotes.YourName ?? "Customer",
                            Address = quotes.EmailId
                        } : null,
                        ToAddress = new EmailService.EmailAddress
                        {
                            Name = _emailConfiguration.Name ?? "Admin",
                            Address = adminEmail
                        },
                        Subject = $"New Quote Inquiry from {quotes.YourName} - Chalo Mumbai Darshan",
                        Content = await _templateHelper.GetTemplateHtmlAsStringAsync("Templates/QuotesMessage", quotes)
                    };

                    _emailService.Send(emailMessage);
                }
                catch (System.Exception ex)
                {
                    System.Console.WriteLine("Error sending quote inquiry email: " + ex.Message);
                }
                
            }
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Where(x => x.Value.Errors.Any());

                return View(quotes).WithError("Error", "Something Wrong Please try again after some time.");

            }
            return View(quotes).WithError("Error", "Something Wrong Please try again after some time.");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Quotes quotes)
        {
            if (ModelState.IsValid)
            {
                _context.Add(quotes);
                await _context.SaveChangesAsync();
                string adminEmail = !string.IsNullOrEmpty(_emailConfiguration?.OrderEmail)
                    ? _emailConfiguration.OrderEmail
                    : "info@krishnamumbaidarshan.com";

                try
                {
                    EmailService.EmailMessage emailMessage = new EmailService.EmailMessage
                    {
                        FromAddress = new EmailService.EmailAddress
                        {
                            Name = $"{quotes.YourName} (Chalo Mumbai Darshan Inquiry)",
                            Address = _emailConfiguration.SmtpUsername
                        },
                        ReplyToAddress = !string.IsNullOrWhiteSpace(quotes.EmailId) ? new EmailService.EmailAddress
                        {
                            Name = quotes.YourName ?? "Customer",
                            Address = quotes.EmailId
                        } : null,
                        ToAddress = new EmailService.EmailAddress
                        {
                            Name = _emailConfiguration.Name ?? "Admin",
                            Address = adminEmail
                        },
                        Subject = $"New Quote Inquiry from {quotes.YourName} - Chalo Mumbai Darshan",
                        Content = await _templateHelper.GetTemplateHtmlAsStringAsync("Templates/QuotesMessage", quotes)
                    };

                    _emailService.Send(emailMessage);
                }
                catch (System.Exception ex)
                {
                    System.Console.WriteLine("Error sending quote inquiry email: " + ex.Message);
                }
                return RedirectToAction("Index", "Home").WithSuccess("Successful", "Successfully subscribed");
            }
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Where(x => x.Value.Errors.Any());

                return Json(new { errors });
            }
            return RedirectToAction("Index", "Home").WithError("Error", "Something Wrong Please try again after some time.");
        }
    }
}

using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using FossTech.Helpers;
using FossTech.Extensions;
using FossTech.Data;
using FossTech.Models;
using FossTech.Models.ProductModels;
using FossTech.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System;

namespace FossTech.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IEmailConfiguration _emailConfiguration;
        private readonly ITemplateHelper _templateHelper;
        private readonly UserManager<ApplicationUser> _userManager;
       
        private readonly RoleManager<IdentityRole> _roleManager;

        public HomeController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, ITemplateHelper templateHelper, IEmailConfiguration emailConfiguration, IEmailService emailService, ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _templateHelper = templateHelper;
            _emailConfiguration = emailConfiguration;
            _emailService = emailService;
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
           
            var about = _context.AboutUs.Any() ? await _context.AboutUs.FirstOrDefaultAsync() : new AboutUs();
            
          
            var banner = await _context.Banners.FirstOrDefaultAsync();
             
            var images = await _context.SliderImages.ToListAsync();

            var update = await _context.Posts
                .OrderByDescending(s => s.Id)
                .ToListAsync();

            var gallery = await _context.Images.OrderByDescending(s => s.Id)
                .Take(8)
                .ToListAsync();

            var posts = await _context.Posts
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
            
            var testimonials = await _context.Testimonials
                .Take(6)
                .ToListAsync();
            
            var businessProfile = await _context.BusinessProfile.FirstOrDefaultAsync();

            var items = await _context.Products
                .Where(x => x.Status)
                .Include(x => x.Images)
                .OrderByDescending(s => s.Id).ToListAsync();

            var features = await _context.Features
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

            var steps = await _context.Steps
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

            var pingproduct = await _context.Products
                .Where(x => x.Status)
                .Where(x => x.Ping)
                .Include(x => x.Images)
                .ToListAsync();

            var pingservice = await _context.Services
                .Where(x => x.Status)
                .Where(x => x.Ping)
                .ToListAsync();

            var pingpost = await _context.Posts
                .Where(x => x.Ping)
                .ToListAsync();

            var services = await _context.Services
                .Where(x => x.Status)
                .OrderBy(x => x.SortOrder)
                .Take(3)
                .ToListAsync();

            var courses = await _context.Courses
                //.Where(x => x.Status)
                //.OrderBy(x => x.SortOrder)
                .Take(4)
                .ToListAsync();

            var team = await _context.Teams
                .OrderBy(x => x.SortOrder)
                .ToListAsync();
            var categoryList = await _context.Categories
              .Where(x => x.Featured)
              .Where(x => x.Status == true)
              .Include(a => a.SubCategories.Where(x => x.Status == true))
              .ToListAsync();

            var routes = await _context.TravelRoutes.Where(x => x.Status).Include(c => c.RoutePickupPoints).ThenInclude(p => p.PickupPoint).OrderBy(x=>x.SortOrder).ToListAsync();


           /* var viewModel = new TabPaneViewModel
            {
                Categories = categories,
                ProductsByCategory = productsByCategory
            };*/

            var vendor = await _context.Vendors.OrderBy(x => x.SortOrder).ToListAsync();

            var faqs = await _context.FAQs.OrderBy(x => x.Order).ToListAsync();
            var aboutlist = await _context.AboutUs.OrderBy(x => x.SortOrder).ToListAsync();
            try
            {
                // Remove legacy/test records (Nehru Science Center, Obama, etc.) from both Places and HaltingPoints
                var nehruToRemove = await _context.Places
                    .Where(p => (p.Name != null && p.Name.Contains("Nehru") && p.Name.Contains("Science"))
                             || (p.Slug != null && p.Slug.Contains("nehru") && p.Slug.Contains("science"))
                             || (p.Name != null && p.Name.Contains("Obama"))
                             || (p.Slug != null && p.Slug.Contains("obama")))
                    .ToListAsync();
                if (nehruToRemove.Any())
                {
                    _context.Places.RemoveRange(nehruToRemove);
                    await _context.SaveChangesAsync();
                }

                var nehruToRemoveHP = await _context.HaltingPoints
                    .Where(p => (p.Name != null && p.Name.Contains("Nehru") && p.Name.Contains("Science"))
                             || (p.Slug != null && p.Slug.Contains("nehru") && p.Slug.Contains("science"))
                             || (p.Name != null && p.Name.Contains("Obama"))
                             || (p.Slug != null && p.Slug.Contains("obama")))
                    .ToListAsync();
                if (nehruToRemoveHP.Any())
                {
                    _context.HaltingPoints.RemoveRange(nehruToRemoveHP);
                    await _context.SaveChangesAsync();
                }

                // Only seed required halting points into HaltingPoints table if empty (idempotent on first run only)
                if (!await _context.HaltingPoints.AnyAsync())
                {
                    var requiredStops = new[]
                    {
                        new { Name = "Gateway of India", Slug = "gateway-of-india", ShortDesc = "Mumbai's iconic triumphal arch", Image = "/images/Gateway.jpg", Order = 1 },
                        new { Name = "Taj Mahal Hotel", Slug = "taj-mahal-hotel", ShortDesc = "Oldest 5 Star Hotel", Image = "/images/Taj Tower.jpg", Order = 2 },
                        new { Name = "Coastal Darshan", Slug = "coastal-darshan", ShortDesc = "Boating: ₹210", Image = "/images/Elephanta.jpg", Order = 3 },
                        new { Name = "CSMVS Museum", Slug = "csmvs-museum", ShortDesc = "Entry Fee ₹200", Image = "/images/Asiatic.jpg", Order = 4 },
                        new { Name = "Marine Drive — Nariman Point", Slug = "marine-drive-nariman-point", ShortDesc = "Queen's Necklace promenade", Image = "/images/Mumbai.jpg", Order = 5 },
                        new { Name = "Mahalaxmi Temple", Slug = "mahalaxmi-temple", ShortDesc = "Ancient Lakshmi shrine", Image = "/images/Mandir.jpg", Order = 6 },
                        new { Name = "Indian Film Museum", Slug = "indian-film-museum", ShortDesc = "Indian filmmaking ₹165 Mon. Closed", Image = "/images/Mumbai 2.jpg", Order = 7 },
                        new { Name = "Siddhivinayak Temple", Slug = "siddhivinayak-temple", ShortDesc = "Seek Lord Ganesh's blessings", Image = "/images/Mandir.jpg", Order = 8 },
                        new { Name = "Band Stand", Slug = "band-stand", ShortDesc = "Bandra coastal promenade & superstar homes", Image = "/images/Sealink.jpg", Order = 9 },
                        new { Name = "Bandra-Worli Sea Link", Slug = "bandra-worli-sea-link", ShortDesc = "Panoramic Drive across Arabian Sea", Image = "/images/Sealink.jpg", Order = 10 }
                    };

                    foreach (var stop in requiredStops)
                    {
                        var newHaltingPoint = new HaltingPoint
                        {
                            Name = stop.Name,
                            Slug = stop.Slug,
                            ShortDescription = stop.ShortDesc,
                            Description = $"<p>{stop.Name} is one of the premier sightseeing halting points covered in the daily Chalo Mumbai Darshan tour.</p>",
                            MainImage = stop.Image,
                            MetaKeyword = $"{stop.Name}, Mumbai Sightseeing, Mumbai Darshan Halting Points",
                            MetaDescription = $"Visit {stop.Name} on the Chalo Mumbai Darshan tour. {stop.ShortDesc}",
                            SortOrder = stop.Order,
                            CreatedAt = DateTime.UtcNow,
                            LastModified = DateTime.UtcNow
                        };
                        await _context.HaltingPoints.AddAsync(newHaltingPoint);
                    }

                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error managing halting points in HomeController: " + ex.Message);
            }

            var place = await _context.Places
                .Where(p => !(p.Name != null && p.Name.Contains("Nehru") && p.Name.Contains("Science"))
                         && !(p.Slug != null && p.Slug.Contains("nehru") && p.Slug.Contains("science")))
                .OrderBy(x => x.SortOrder)
                .ToListAsync();
            var haltingPoints = await _context.HaltingPoints
                .OrderBy(x => x.SortOrder)
                .ToListAsync();
            var mumbaiDarshanTravels = await _context.MumbaiDarshanTravels
                .Where(x => x.Status)
                .OrderBy(x => x.SortOrder)
                .Take(6)
                .ToListAsync();
            var topSellingTours = await _context.TopSellingTours
                .Where(x => x.Status)
                .OrderBy(x => x.SortOrder)
                .Take(6)
                .ToListAsync();
            
            var featureSections = await _context.FeatureSections
                .Where(x => x.IsActive)
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

            var videos = await _context.Videos
                .Where(v => v.IsActive)
                .OrderBy(v => v.SortOrder)
                .ThenBy(v => v.Id)
                .ToListAsync();


            //var categories = categoryList.ChunkBy(2);
            //var products = newProductList.ChunkBy(2);
            //var bestProducts = newProductList.ChunkBy(2);
            var websetting = await _context.WebSettings.FirstOrDefaultAsync();
            if (websetting == null)
            {
                websetting = new WebSetting();
            }

            

            HomeViewModel model = new HomeViewModel
            {
                Team = team,
                Services = services,
                Courses = courses,
                _Category = categoryList,
                SliderImages = images,
                AboutUs = about,
                FAQS = faqs,
                Updates = update,
                Gallery = gallery,
                PingProduct = pingproduct,
                PingService = pingservice,
                PingPost = pingpost,
                Posts = posts,
                BusinessProfile = businessProfile,
                _items = items,
                Testimonials = testimonials,
                Vendors = vendor,
                WebSetting = websetting,
                Features = features,  
                Seo = await _context.Seo.FirstOrDefaultAsync(),
                Counter = await _context.Counters.Where(x => x.Status).OrderBy(x => x.SortOreder).ToListAsync(),
                AboutList = aboutlist,
                Steps = steps,
                Routes = routes,
                Places=place,
                HaltingPoints = haltingPoints,
                MumbaiDarshanTravels = mumbaiDarshanTravels,
                TopSellingTours = topSellingTours,
                FeatureSections = featureSections,
                Videos = videos,
            };
           
            return View(model);
        }

        public IActionResult Thankyou()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public async Task<IActionResult> AboutUs(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var footer = await _context.AboutUs
                .FirstOrDefaultAsync(m => m.AboutUsId == id);
            if (footer == null)
            {
                return NotFound();
            }

            return View(footer);
        }
       
      
       

        public async Task<IActionResult> Contact()
        {
            var footer = new BusinessProfile();


          
            if (_context.BusinessProfile.Any())
            {
                footer = _context.BusinessProfile.FirstOrDefault();
            }
            var item = _context.Contacts.FirstOrDefault();
            var muladd = _context.MultipleAddresses.FirstOrDefault();
            ContactViewModel model = new ContactViewModel()
            {
                _contact = item,
                BusinessProfile = footer,
                MulAdd = muladd,
                Vendors = await _context.Vendors.ToListAsync(),
                
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessage contactMessage)
        {
            if (ModelState.IsValid)
            {
                _context.Add(contactMessage);
                await _context.SaveChangesAsync();

                string adminEmail = !string.IsNullOrEmpty(_emailConfiguration?.OrderEmail)
                    ? _emailConfiguration.OrderEmail
                    : "info@md.techuzon.com";

                try
                {
                    EmailService.EmailMessage emailMessage = new EmailService.EmailMessage
                    {
                        FromAddress = new EmailService.EmailAddress
                        {
                            Name = $"{contactMessage.Name} (Chalo Mumbai Darshan Inquiry)",
                            Address = _emailConfiguration.SmtpUsername
                        },
                        ReplyToAddress = new EmailService.EmailAddress
                        {
                            Name = contactMessage.Name,
                            Address = contactMessage.Email
                        },
                        ToAddress = new EmailService.EmailAddress
                        {
                            Name = _emailConfiguration.Name ?? "Admin",
                            Address = adminEmail
                        },
                        Subject = $"New Inquiry from {contactMessage.Name} - Chalo Mumbai Darshan",
                        Content = await _templateHelper.GetTemplateHtmlAsStringAsync("Templates/ContactMessage", contactMessage)
                    };

                    _emailService.Send(emailMessage);
                }
                catch (System.Exception ex)
                {
                    System.Console.WriteLine("Error sending contact inquiry email: " + ex.Message);
                }

                return RedirectToAction("Index").WithSuccess("Your message has been sent.", null);
            }

            var item = _context.Contacts.FirstOrDefault();
            var footer = _context.BusinessProfile.FirstOrDefault();
            var muladd = _context.MultipleAddresses.FirstOrDefault();

            ContactViewModel model = new ContactViewModel()
            {
                _contact = item,
                BusinessProfile = footer,
                MulAdd = muladd,
                Vendors = await _context.Vendors.ToListAsync(),

            };
            return View(model).WithWarning("Please Try again.", null);
        }
    }

}


    


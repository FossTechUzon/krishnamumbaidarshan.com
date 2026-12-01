using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;
using FossTech.Models;

namespace FossTech.Controllers
{
    public class PlacesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PlacesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Places
        [HttpGet]
        [Route("Places")]
        [Route("Places/Index")]
        public async Task<IActionResult> Index()
        {
            try
            {
                // Remove legacy/test records (Nehru Science Center, Obama, etc.)
                var toRemove = await _context.Places
                    .Where(p => (p.Name != null && p.Name.Contains("Nehru") && p.Name.Contains("Science"))
                             || (p.Slug != null && p.Slug.Contains("nehru") && p.Slug.Contains("science"))
                             || (p.Name != null && p.Name.Contains("Obama"))
                             || (p.Slug != null && p.Slug.Contains("obama")))
                    .ToListAsync();
                if (toRemove.Any())
                {
                    _context.Places.RemoveRange(toRemove);
                    await _context.SaveChangesAsync();
                }

                // Only seed required halting points if Places table is completely empty (idempotent on first run only)
                if (!await _context.Places.AnyAsync())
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
                        var newPlace = new Place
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
                        await _context.Places.AddAsync(newPlace);
                    }

                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error managing places in PlacesController: " + ex.Message);
            }

            ViewBag.Websetting = await _context.WebSettings.FirstOrDefaultAsync();
            return View(await _context.Places
                .Where(p => !(p.Name != null && p.Name.Contains("Nehru") && p.Name.Contains("Science"))
                         && !(p.Slug != null && p.Slug.Contains("nehru") && p.Slug.Contains("science")))
                .OrderBy(p => p.SortOrder)
                .ToListAsync());
        }

        // GET: Places/elephanta-caves-boating--monday-closed--34-hours-rs-350
        // GET: Places/Details/5
        // GET: Places/Details/5/elephanta-caves
        [HttpGet]
        [Route("Places/{slug}")]
        [Route("Places/Details/{id?}/{slug?}")]
        public async Task<IActionResult> Details(string slug, int? id)
        {
            Place place = null;

            if (!string.IsNullOrEmpty(slug))
            {
                place = await _context.Places
                    .FirstOrDefaultAsync(m => m.Slug == slug);
            }

            if (place == null && id.HasValue)
            {
                place = await _context.Places
                    .FirstOrDefaultAsync(m => m.Id == id.Value);
            }

            if (place == null && !string.IsNullOrEmpty(slug) && int.TryParse(slug, out int parsedId))
            {
                place = await _context.Places
                    .FirstOrDefaultAsync(m => m.Id == parsedId);
            }

            if (place == null)
            {
                return NotFound();
            }

            // Fetch other places for recommendations/sidebar
            ViewBag.OtherPlaces = await _context.Places
                .Where(p => p.Id != place.Id
                         && !(p.Name != null && p.Name.Contains("Nehru") && p.Name.Contains("Science"))
                         && !(p.Slug != null && p.Slug.Contains("nehru") && p.Slug.Contains("science")))
                .OrderBy(p => p.SortOrder)
                .Take(6)
                .ToListAsync();

            ViewBag.Websetting = await _context.WebSettings.FirstOrDefaultAsync();

            // If linked to MumbaiDarshanTravel, fetch travel package if available
            if (place.MumbaiDarshanTravelId.HasValue)
            {
                ViewBag.RelatedTravel = await _context.MumbaiDarshanTravels
                    .FirstOrDefaultAsync(t => t.Id == place.MumbaiDarshanTravelId.Value);
            }

            return View(place);
        }

        private bool PlaceExists(int id)
        {
            return _context.Places.Any(e => e.Id == id);
        }
    }
}


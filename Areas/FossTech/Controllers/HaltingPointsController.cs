using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;
using FossTech.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Hosting;
using FossTech.ViewComponents;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    [Authorize(Roles ="Admin, Superadmin")]
    public class HaltingPointsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HaltingPointsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FossTech/HaltingPoints
        public async Task<IActionResult> Index()
        {
            try
            {
                var bollywoodExists = await _context.HaltingPoints.AnyAsync(p =>
                    (p.Name != null && p.Name.Contains("Bollywood")) ||
                    (p.Slug != null && p.Slug.Contains("bollywood")));
                if (!bollywoodExists)
                {
                    var maxOrder = await _context.HaltingPoints.MaxAsync(p => (int?)p.SortOrder) ?? 0;
                    var bollywoodPlace = new HaltingPoint
                    {
                        Name = "Bollywood Museum",
                        Slug = "bollywood-museum",
                        ShortDescription = "Experience the golden era and glamour of Indian cinema at the Bollywood Museum.",
                        Description = "<p>The Bollywood Museum (National Museum of Indian Cinema) in Mumbai offers an immersive experience celebrating the legacy, stars, and history of Bollywood with rare film memorabilia, costumes, and interactive exhibits.</p>",
                        MainImage = "/images/Mumbai 2.jpg",
                        MetaKeyword = "Bollywood Museum, National Museum of Indian Cinema, Bollywood Tour, Mumbai Sightseeing",
                        MetaDescription = "Visit Bollywood Museum in Mumbai. Discover the magic, history, and glamour of Indian cinema.",
                        SortOrder = maxOrder + 1,
                        CreatedAt = DateTime.UtcNow,
                        LastModified = DateTime.UtcNow
                    };
                    await _context.HaltingPoints.AddAsync(bollywoodPlace);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error ensuring Bollywood Museum: " + ex.Message);
            }

            return View(await _context.HaltingPoints.ToListAsync());
        }

        // GET: FossTech/HaltingPoints/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var haltingPoint = await _context.HaltingPoints
                .FirstOrDefaultAsync(m => m.Id == id);
            if (haltingPoint == null)
            {
                return NotFound();
            }

            return View(haltingPoint);
        }

        // GET: FossTech/HaltingPoints/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.MumbaiDarshanTravelList = new SelectList(
                await _context.MumbaiDarshanTravels.OrderBy(t => t.Name).ToListAsync(),
                "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HaltingPoint haltingPoint, IFormFile image, List<IFormFile> multipleImages)
        {
            if (ModelState.IsValid)
            {
                // Handle the main image upload
                if (image != null)
                {
                    var headerImageName = Guid.NewGuid() + Path.GetExtension(image.FileName);

                    var mainImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/haltingpoint");
                    if (!Directory.Exists(mainImagePath))
                    {
                        Directory.CreateDirectory(mainImagePath);
                    }

                    var headerSavePath = Path.Combine(mainImagePath, headerImageName);
                    await using (var stream = new FileStream(headerSavePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    haltingPoint.MainImage = $"/img/haltingpoint/{headerImageName}";
                }

                // Handle multiple images upload
                if (multipleImages != null && multipleImages.Count > 0)
                {
                    haltingPoint.MultipleImages = new List<string>();
                    foreach (var img in multipleImages)
                    {
                        if (img.Length > 0)
                        {
                            var multipleImageName = Guid.NewGuid() + Path.GetExtension(img.FileName);
                            var multipleImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/haltingpoint");

                            if (!Directory.Exists(multipleImagePath))
                            {
                                Directory.CreateDirectory(multipleImagePath);
                            }

                            var imageSavePath = Path.Combine(multipleImagePath, multipleImageName);
                            await using (var stream = new FileStream(imageSavePath, FileMode.Create))
                            {
                                await img.CopyToAsync(stream);
                            }

                            haltingPoint.MultipleImages.Add($"/img/haltingpoint/{multipleImageName}");
                        }
                    }
                }
                await _context.HaltingPoints.AddAsync(haltingPoint);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "FossTech");
            }

            return View(haltingPoint);
        }


        // GET: FossTech/HaltingPoints/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var haltingPoint = await _context.HaltingPoints.FindAsync(id);
            if (haltingPoint == null)
            {
                return NotFound();
            }

            ViewBag.MumbaiDarshanTravelList = new SelectList(
                await _context.MumbaiDarshanTravels.OrderBy(t => t.Name).ToListAsync(),
                "Id", "Name", haltingPoint.MumbaiDarshanTravelId);

            return View(haltingPoint);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HaltingPoint haltingPoint, IFormFile image, List<IFormFile> multipleImages)
        {
            if (id != haltingPoint.Id)
            {
                return NotFound();
            }

            var thisPost = await _context.HaltingPoints.FindAsync(id);
            if (thisPost == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid) return View(haltingPoint);

            if (image != null && image.Length > 0)
            {
                var imageName = Guid.NewGuid() + Path.GetExtension(image.FileName);
                var mainImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/haltingpoint");

                if (!Directory.Exists(mainImagePath))
                {
                    Directory.CreateDirectory(mainImagePath);
                }

                var savePath = Path.Combine(mainImagePath, imageName);
                await using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                thisPost.MainImage = $"/img/haltingpoint/{imageName}";
            }

            if (multipleImages != null && multipleImages.Count > 0)
            {
                // Delete old multiple images
                foreach (var imgPath in thisPost.MultipleImages)
                {
                    //var oldMultipleImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", imgPath.TrimStart('/'));
                    var oldMultipleImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/haltingpoint");
                    if (System.IO.File.Exists(oldMultipleImagePath))
                    {
                        System.IO.File.Delete(oldMultipleImagePath);
                    }
                }

                thisPost.MultipleImages = new List<string>();

                foreach (var img in multipleImages)
                {
                    if (img.Length > 0)
                    {
                        var multipleImageName = Guid.NewGuid() + Path.GetExtension(img.FileName);
                        var multipleImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/haltingpoint");

                        if (!Directory.Exists(multipleImagePath))
                        {
                            Directory.CreateDirectory(multipleImagePath);
                        }

                        var imageSavePath = Path.Combine(multipleImagePath, multipleImageName);
                        await using (var stream = new FileStream(imageSavePath, FileMode.Create))
                        {
                            await img.CopyToAsync(stream);
                        }

                        thisPost.MultipleImages.Add($"/img/haltingpoint/{multipleImageName}");
                    }
                }
            }


            thisPost.Name = haltingPoint.Name;
            thisPost.Slug = haltingPoint.Slug;
            thisPost.SortOrder = haltingPoint.SortOrder;
            thisPost.ShortDescription = haltingPoint.ShortDescription;
            thisPost.Description = haltingPoint.Description;
            thisPost.VideoUrl = haltingPoint.VideoUrl;
            thisPost.ShortsUrl = haltingPoint.ShortsUrl;
            thisPost.MetaDescription= haltingPoint.MetaDescription;
            thisPost.MetaKeyword = haltingPoint.MetaKeyword;
            thisPost.SortOrder= haltingPoint.SortOrder;
            thisPost.MumbaiDarshanTravelId = haltingPoint.MumbaiDarshanTravelId;
            _context.Entry(thisPost).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "FossTech");
        }




        // GET: FossTech/HaltingPoints/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var haltingPoint = await _context.HaltingPoints
                .FirstOrDefaultAsync(m => m.Id == id);
            if (haltingPoint == null)
            {
                return NotFound();
            }

            return View(haltingPoint);
        }

        // POST: FossTech/HaltingPoints/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var haltingPoint = await _context.HaltingPoints.FindAsync(id);
                if (haltingPoint != null)
                {
                    _context.HaltingPoints.Remove(haltingPoint);
                    await _context.SaveChangesAsync();
                }
                
                // Redirect to Dashboard after successful deletion
                return RedirectToAction("Index", "FossTech");
            }
            catch (Exception ex)
            {
                // Log error if needed
                return RedirectToAction("Index", "FossTech");
            }
        }

        private bool HaltingPointExists(int id)
        {
            return _context.HaltingPoints.Any(e => e.Id == id);
        }
    }
}

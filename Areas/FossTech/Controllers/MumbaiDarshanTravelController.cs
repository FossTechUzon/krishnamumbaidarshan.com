using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;
using FossTech.Models;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    [Authorize(Roles = "Admin, Superadmin")]
    public class MumbaiDarshanTravelController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MumbaiDarshanTravelController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FossTech/MumbaiDarshanTravel
        public async Task<IActionResult> Index()
        {
            return View(await _context.MumbaiDarshanTravels.OrderBy(x => x.SortOrder).ToListAsync());
        }

        // GET: FossTech/MumbaiDarshanTravel/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mumbaiDarshanTravel = await _context.MumbaiDarshanTravels
                .FirstOrDefaultAsync(m => m.Id == id);
            if (mumbaiDarshanTravel == null)
            {
                return NotFound();
            }

            return View(mumbaiDarshanTravel);
        }

        // GET: FossTech/MumbaiDarshanTravel/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MumbaiDarshanTravel mumbaiDarshanTravel, IFormFile image, List<IFormFile> galleryImages)
        {
            if (ModelState.IsValid)
            {
                if (image != null && image.Length > 0)
                {
                    var imageName = Guid.NewGuid() + Path.GetExtension(image.FileName);
                    var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/mumbaidarshan");

                    if (!Directory.Exists(imagePath))
                    {
                        Directory.CreateDirectory(imagePath);
                    }

                    var savePath = Path.Combine(imagePath, imageName);
                    await using (var stream = new FileStream(savePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    mumbaiDarshanTravel.Image = $"/images/mumbaidarshan/{imageName}";
                }

                if (galleryImages != null && galleryImages.Count > 0)
                {
                    var galleryPaths = new List<string>();
                    var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/mumbaidarshan");
                    if (!Directory.Exists(imagePath))
                    {
                        Directory.CreateDirectory(imagePath);
                    }
                    foreach (var file in galleryImages)
                    {
                        if (file.Length > 0)
                        {
                            var imageName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                            var savePath = Path.Combine(imagePath, imageName);
                            await using (var stream = new FileStream(savePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }
                            galleryPaths.Add($"/images/mumbaidarshan/{imageName}");
                        }
                    }
                    if (galleryPaths.Count > 0)
                    {
                        mumbaiDarshanTravel.GalleryImages = string.Join(",", galleryPaths);
                    }
                }

                _context.Add(mumbaiDarshanTravel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(mumbaiDarshanTravel);
        }

        // GET: FossTech/MumbaiDarshanTravel/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mumbaiDarshanTravel = await _context.MumbaiDarshanTravels.FindAsync(id);
            if (mumbaiDarshanTravel == null)
            {
                return NotFound();
            }
            return View(mumbaiDarshanTravel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MumbaiDarshanTravel mumbaiDarshanTravel, IFormFile image, List<IFormFile> galleryImages)
        {
            if (id != mumbaiDarshanTravel.Id)
            {
                return NotFound();
            }

            var existingItem = await _context.MumbaiDarshanTravels.FindAsync(id);
            if (existingItem == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (image != null && image.Length > 0)
                    {
                        // Delete old image if exists
                        if (!string.IsNullOrEmpty(existingItem.Image))
                        {
                            var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingItem.Image.TrimStart('/'));
                            if (System.IO.File.Exists(oldImagePath))
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                        }

                        var imageName = Guid.NewGuid() + Path.GetExtension(image.FileName);
                        var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/mumbaidarshan");

                        if (!Directory.Exists(imagePath))
                        {
                            Directory.CreateDirectory(imagePath);
                        }

                        var savePath = Path.Combine(imagePath, imageName);
                        await using (var stream = new FileStream(savePath, FileMode.Create))
                        {
                            await image.CopyToAsync(stream);
                        }

                        existingItem.Image = $"/images/mumbaidarshan/{imageName}";
                    }

                    existingItem.GalleryImages = mumbaiDarshanTravel.GalleryImages;
                    if (galleryImages != null && galleryImages.Count > 0)
                    {
                        var galleryPaths = new List<string>();
                        if (!string.IsNullOrEmpty(existingItem.GalleryImages))
                        {
                            galleryPaths.AddRange(existingItem.GalleryImages.Split(',', StringSplitOptions.RemoveEmptyEntries));
                        }

                        var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/mumbaidarshan");
                        if (!Directory.Exists(imagePath))
                        {
                            Directory.CreateDirectory(imagePath);
                        }

                        foreach (var file in galleryImages)
                        {
                            if (file.Length > 0)
                            {
                                var imageName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                                var savePath = Path.Combine(imagePath, imageName);
                                await using (var stream = new FileStream(savePath, FileMode.Create))
                                {
                                    await file.CopyToAsync(stream);
                                }
                                galleryPaths.Add($"/images/mumbaidarshan/{imageName}");
                            }
                        }

                        existingItem.GalleryImages = string.Join(",", galleryPaths);
                    }

                    existingItem.Name = mumbaiDarshanTravel.Name;
                    existingItem.ShortDescription = mumbaiDarshanTravel.ShortDescription;
                    existingItem.BookNowUrl = mumbaiDarshanTravel.BookNowUrl;
                    existingItem.SortOrder = mumbaiDarshanTravel.SortOrder;
                    existingItem.Status = mumbaiDarshanTravel.Status;
                    existingItem.DetailedDescription = mumbaiDarshanTravel.DetailedDescription;
                    existingItem.BestTimeToVisit = mumbaiDarshanTravel.BestTimeToVisit;
                    existingItem.Duration = mumbaiDarshanTravel.Duration;
                    existingItem.LocationName = mumbaiDarshanTravel.LocationName;
                    existingItem.Timings = mumbaiDarshanTravel.Timings;
                    existingItem.EntryFee = mumbaiDarshanTravel.EntryFee;
                    existingItem.MapEmbedUrl = mumbaiDarshanTravel.MapEmbedUrl;
                    existingItem.VideoUrl = mumbaiDarshanTravel.VideoUrl;
                    existingItem.Highlights = mumbaiDarshanTravel.Highlights;
                    existingItem.TravelerTips = mumbaiDarshanTravel.TravelerTips;
                    existingItem.ActivitiesJson = mumbaiDarshanTravel.ActivitiesJson;
                    existingItem.ItineraryJson = mumbaiDarshanTravel.ItineraryJson;
                    existingItem.Rating = mumbaiDarshanTravel.Rating;
                    existingItem.ReviewsCount = mumbaiDarshanTravel.ReviewsCount;

                    _context.Update(existingItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MumbaiDarshanTravelExists(mumbaiDarshanTravel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(mumbaiDarshanTravel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Superadmin")]
        public async Task<IActionResult> DeleteGalleryImage(int id, string imagePath)
        {
            var item = await _context.MumbaiDarshanTravels.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrEmpty(item.GalleryImages))
            {
                var images = item.GalleryImages.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                if (images.Contains(imagePath))
                {
                    images.Remove(imagePath);
                    item.GalleryImages = string.Join(",", images);
                    _context.Update(item);
                    await _context.SaveChangesAsync();

                    // Delete file from disk
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", imagePath.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
            }

            return RedirectToAction(nameof(Edit), new { id = id });
        }

        // GET: FossTech/MumbaiDarshanTravel/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mumbaiDarshanTravel = await _context.MumbaiDarshanTravels
                .FirstOrDefaultAsync(m => m.Id == id);
            if (mumbaiDarshanTravel == null)
            {
                return NotFound();
            }

            return View(mumbaiDarshanTravel);
        }

        // POST: FossTech/MumbaiDarshanTravel/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mumbaiDarshanTravel = await _context.MumbaiDarshanTravels.FindAsync(id);
            if (mumbaiDarshanTravel != null)
            {
                // Delete image file if exists
                if (!string.IsNullOrEmpty(mumbaiDarshanTravel.Image))
                {
                    var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", mumbaiDarshanTravel.Image.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.MumbaiDarshanTravels.Remove(mumbaiDarshanTravel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MumbaiDarshanTravelExists(int id)
        {
            return _context.MumbaiDarshanTravels.Any(e => e.Id == id);
        }
    }
}


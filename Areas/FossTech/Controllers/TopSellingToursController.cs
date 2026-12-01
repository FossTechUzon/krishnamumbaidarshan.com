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
    public class TopSellingToursController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TopSellingToursController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FossTech/TopSellingTours
        public async Task<IActionResult> Index()
        {
            return View(await _context.TopSellingTours.OrderBy(x => x.SortOrder).ToListAsync());
        }

        // GET: FossTech/TopSellingTours/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var topSellingTour = await _context.TopSellingTours
                .FirstOrDefaultAsync(m => m.Id == id);
            if (topSellingTour == null)
            {
                return NotFound();
            }

            return View(topSellingTour);
        }

        // GET: FossTech/TopSellingTours/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TopSellingTour topSellingTour, IFormFile image)
        {
            if (ModelState.IsValid)
            {
                if (image != null && image.Length > 0)
                {
                    var imageName = Guid.NewGuid() + Path.GetExtension(image.FileName);
                    var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/topsellingtours");

                    if (!Directory.Exists(imagePath))
                    {
                        Directory.CreateDirectory(imagePath);
                    }

                    var savePath = Path.Combine(imagePath, imageName);
                    await using (var stream = new FileStream(savePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    topSellingTour.Image = $"/images/topsellingtours/{imageName}";
                }

                _context.Add(topSellingTour);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(topSellingTour);
        }

        // GET: FossTech/TopSellingTours/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var topSellingTour = await _context.TopSellingTours.FindAsync(id);
            if (topSellingTour == null)
            {
                return NotFound();
            }
            return View(topSellingTour);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TopSellingTour topSellingTour, IFormFile image)
        {
            if (id != topSellingTour.Id)
            {
                return NotFound();
            }

            var existingItem = await _context.TopSellingTours.FindAsync(id);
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
                        var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/topsellingtours");

                        if (!Directory.Exists(imagePath))
                        {
                            Directory.CreateDirectory(imagePath);
                        }

                        var savePath = Path.Combine(imagePath, imageName);
                        await using (var stream = new FileStream(savePath, FileMode.Create))
                        {
                            await image.CopyToAsync(stream);
                        }

                        existingItem.Image = $"/images/topsellingtours/{imageName}";
                    }

                    existingItem.Name = topSellingTour.Name;
                    existingItem.ShortDescription = topSellingTour.ShortDescription;
                    existingItem.BookNowUrl = topSellingTour.BookNowUrl;
                    existingItem.Duration = topSellingTour.Duration;
                    existingItem.Price = topSellingTour.Price;
                    existingItem.Badge = topSellingTour.Badge;
                    existingItem.BadgeType = topSellingTour.BadgeType;
                    existingItem.SortOrder = topSellingTour.SortOrder;
                    existingItem.Status = topSellingTour.Status;

                    _context.Update(existingItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TopSellingTourExists(topSellingTour.Id))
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
            return View(topSellingTour);
        }

        // GET: FossTech/TopSellingTours/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var topSellingTour = await _context.TopSellingTours
                .FirstOrDefaultAsync(m => m.Id == id);
            if (topSellingTour == null)
            {
                return NotFound();
            }

            return View(topSellingTour);
        }

        // POST: FossTech/TopSellingTours/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var topSellingTour = await _context.TopSellingTours.FindAsync(id);
            if (topSellingTour != null)
            {
                // Delete image file if exists
                if (!string.IsNullOrEmpty(topSellingTour.Image))
                {
                    var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", topSellingTour.Image.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.TopSellingTours.Remove(topSellingTour);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TopSellingTourExists(int id)
        {
            return _context.TopSellingTours.Any(e => e.Id == id);
        }
    }
}


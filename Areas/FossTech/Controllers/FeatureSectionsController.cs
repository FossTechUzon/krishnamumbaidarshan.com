using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;
using FossTech.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    [Authorize(Roles = "Admin, Superadmin")]
    public class FeatureSectionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FeatureSectionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FossTech/FeatureSections
        public async Task<IActionResult> Index()
        {
            return View(await _context.FeatureSections.OrderBy(x => x.SortOrder).ToListAsync());
        }

        // GET: FossTech/FeatureSections/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var featureSection = await _context.FeatureSections
                .FirstOrDefaultAsync(m => m.Id == id);
            if (featureSection == null)
            {
                return NotFound();
            }

            return View(featureSection);
        }

        // GET: FossTech/FeatureSections/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FeatureSection featureSection, IFormFile image)
        {
            // Remove Image from ModelState validation since it's uploaded separately
            ModelState.Remove("Image");

            // Validate image upload
            if (image == null || image.Length == 0)
            {
                ModelState.AddModelError("Image", "Please upload an image.");
                return View(featureSection);
            }

            if (ModelState.IsValid)
            {
                // Handle the image upload
                var imageName = Guid.NewGuid() + Path.GetExtension(image.FileName);
                var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/features");
                
                if (!Directory.Exists(imagePath))
                {
                    Directory.CreateDirectory(imagePath);
                }

                var savePath = Path.Combine(imagePath, imageName);
                await using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                featureSection.Image = $"/img/features/{imageName}";

                await _context.FeatureSections.AddAsync(featureSection);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(featureSection);
        }

        // GET: FossTech/FeatureSections/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var featureSection = await _context.FeatureSections.FindAsync(id);
            if (featureSection == null)
            {
                return NotFound();
            }

            return View(featureSection);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FeatureSection featureSection, IFormFile image)
        {
            if (id != featureSection.Id)
            {
                return NotFound();
            }

            var existingFeature = await _context.FeatureSections.FindAsync(id);
            if (existingFeature == null)
            {
                return NotFound();
            }

            // Remove Image from ModelState validation
            ModelState.Remove("Image");

            if (!ModelState.IsValid)
            {
                return View(featureSection);
            }

            // Handle image upload if new image is provided
            if (image != null && image.Length > 0)
            {
                // Delete old image if exists
                if (!string.IsNullOrEmpty(existingFeature.Image))
                {
                    var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingFeature.Image.TrimStart('/'));
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                var imageName = Guid.NewGuid() + Path.GetExtension(image.FileName);
                var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/features");

                if (!Directory.Exists(imagePath))
                {
                    Directory.CreateDirectory(imagePath);
                }

                var savePath = Path.Combine(imagePath, imageName);
                await using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                existingFeature.Image = $"/img/features/{imageName}";
            }

            existingFeature.Title = featureSection.Title;
            existingFeature.ShortDescription = featureSection.ShortDescription;
            existingFeature.Description = featureSection.Description;
            existingFeature.ButtonText = featureSection.ButtonText;
            existingFeature.ButtonLink = featureSection.ButtonLink;
            existingFeature.Icon = featureSection.Icon;
            existingFeature.SortOrder = featureSection.SortOrder;
            existingFeature.IsActive = featureSection.IsActive;

            _context.Entry(existingFeature).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: FossTech/FeatureSections/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var featureSection = await _context.FeatureSections
                .FirstOrDefaultAsync(m => m.Id == id);
            if (featureSection == null)
            {
                return NotFound();
            }

            return View(featureSection);
        }

        // POST: FossTech/FeatureSections/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var featureSection = await _context.FeatureSections.FindAsync(id);
            if (featureSection != null)
            {
                // Delete associated image
                if (!string.IsNullOrEmpty(featureSection.Image))
                {
                    var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", featureSection.Image.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.FeatureSections.Remove(featureSection);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool FeatureSectionExists(int id)
        {
            return _context.FeatureSections.Any(e => e.Id == id);
        }
    }
}

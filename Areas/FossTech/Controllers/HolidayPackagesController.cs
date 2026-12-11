using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FossTech.Data;
using FossTech.Extensions;
using FossTech.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class HolidayPackagesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HolidayPackagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _context.HolidayPackages
                .OrderBy(x => x.SortOrder)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
            return View(items);
        }

        public IActionResult Create()
        {
            return View(new HolidayPackage { Badge = "POPULAR", LinkUrl = "/Places", Status = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HolidayPackage model, IFormFile imageFile)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                model.Image = await SaveImageAsync(imageFile);
            }

            _context.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index)).WithSuccess("Holiday Package created.", null);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.HolidayPackages.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HolidayPackage model, IFormFile imageFile)
        {
            if (id != model.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existing = await _context.HolidayPackages.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (existing == null) return NotFound();

            if (imageFile != null && imageFile.Length > 0)
            {
                model.Image = await SaveImageAsync(imageFile);
            }
            else
            {
                model.Image = existing.Image;
            }

            _context.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index)).WithSuccess("Holiday Package updated.", null);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.HolidayPackages.FindAsync(id);
            if (item != null)
            {
                _context.HolidayPackages.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index)).WithSuccess("Holiday Package deleted.", null);
        }

        private static async Task<string> SaveImageAsync(IFormFile file)
        {
            var dir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "holidaypackages");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(dir, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return $"/img/holidaypackages/{fileName}";
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;
using FossTech.Models;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class ServicesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServicesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FossTech/Services
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Services.Include(s => s.Category).Include(s => s.SubCategory);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: FossTech/Services/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var service = await _context.Services
                .Include(s => s.Category)
                .Include(s => s.SubCategory)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        // GET: FossTech/Services/Create
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            ViewData["SubCategoryId"] = new SelectList(_context.SubCategories, "Id", "Name");
            return View();
        }

        // POST: FossTech/Services/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormFile mainImage, Service service, IFormFile brochure)
        {
            if (ModelState.IsValid)
            {
                if (mainImage == null)
                {
                    ModelState.AddModelError("Image", "Image is required.");
                    return View(service);
                }
                if (brochure == null)
                {
                    ModelState.AddModelError("Brochure", "Brochure is required.");
                    return View(service);
                }
                if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/services")))
                {
                    Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(),
                        "wwwroot/img/services"));
                }
                var mainImageName = Guid.NewGuid() + Path.GetExtension(mainImage.FileName);
                var mainBrochureName = Guid.NewGuid() + Path.GetExtension(brochure.FileName);
                //Get url To Save
                var mainImageSavePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/services", mainImageName);
                var mainBrochureSavePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/services", mainBrochureName);

                await using (var stream = new FileStream(mainImageSavePath, FileMode.Create))
                {
                    await mainImage.CopyToAsync(stream);
                }
                await using (var stream = new FileStream(mainBrochureSavePath, FileMode.Create))
                {
                    await brochure.CopyToAsync(stream);
                }
                service.Image = $"/img/services/{mainImageName}";
                service.Brochure = $"/img/services/{mainBrochureName}";

                _context.Add(service);

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", service.CategoryId);
            ViewData["SubCategoryId"] = new SelectList(_context.SubCategories, "Id", "Name", service.SubCategoryId);
            return View(service);
        }

        // GET: FossTech/Services/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var service = await _context.Services.FindAsync(id);
            if (service == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", service.CategoryId);
            ViewData["SubCategoryId"] = new SelectList(_context.SubCategories, "Id", "Name", service.SubCategoryId);
            return View(service);
        }

        // POST: FossTech/Services/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormFile mainImage, Service service, IFormFile brochure)
        {
            if (id != service.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var thisService = await _context.Services.FirstOrDefaultAsync(i => i.Id == service.Id);
                    if (thisService == null)
                    {
                        return NotFound();
                    }

                    if (mainImage != null)
                    {
                        var mainImageName = Guid.NewGuid() + Path.GetExtension(mainImage.FileName);
                        if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/services")))
                        {
                            Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(),
                                "wwwroot/img/services"));
                        }
                        //Get url To Save
                        var mainImageSavePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/services", mainImageName);

                        await using (var stream = new FileStream(mainImageSavePath, FileMode.Create))
                        {
                            await mainImage.CopyToAsync(stream);
                        }

                        thisService.Image = $"/img/services/{mainImageName}";
                    }

                    if (brochure != null)
                    {
                        var mainBrochureName = Guid.NewGuid() + Path.GetExtension(brochure.FileName);
                        if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/services")))
                        {
                            Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(),
                                "wwwroot/img/services"));
                        }
                        //Get url To Save
                        var mainBrochureSavePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/services", mainBrochureName);

                        await using (var stream = new FileStream(mainBrochureSavePath, FileMode.Create))
                        {
                            await brochure.CopyToAsync(stream);
                        }

                        thisService.Brochure = $"/img/services/{mainBrochureName}";
                    }

                    thisService.Name = service.Name;
                    thisService.Slug = service.Slug;
                    thisService.Description = service.Description;
                    thisService.ShortDescription = service.ShortDescription;
                    thisService.CategoryId = service.CategoryId;
                    thisService.SubCategoryId = service.SubCategoryId;
                    thisService.ProductTags = service.ProductTags;
                    thisService.Status = service.Status;
                    thisService.Ping = service.Ping;
                    thisService.SortOrder = service.SortOrder;


                    _context.Update(thisService);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ServiceExists(service.Id))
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
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", service.CategoryId);
            ViewData["SubCategoryId"] = new SelectList(_context.SubCategories, "Id", "Name", service.SubCategoryId);
            return View(service);
        }

        // GET: FossTech/Services/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var service = await _context.Services
                .Include(s => s.Category)
                .Include(s => s.SubCategory)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        // POST: FossTech/Services/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var service = await _context.Services.FindAsync(id);
            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ServiceExists(int id)
        {
            return _context.Services.Any(e => e.Id == id);
        }
    }
}

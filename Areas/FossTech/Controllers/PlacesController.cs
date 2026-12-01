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
    public class PlacesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PlacesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FossTech/Places
        public async Task<IActionResult> Index()
        {
            return View(await _context.Places.ToListAsync());
        }

        // GET: FossTech/Places/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var place = await _context.Places
                .FirstOrDefaultAsync(m => m.Id == id);
            if (place == null)
            {
                return NotFound();
            }

            return View(place);
        }

        // GET: FossTech/Places/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.MumbaiDarshanTravelList = new SelectList(
                await _context.MumbaiDarshanTravels.OrderBy(t => t.Name).ToListAsync(),
                "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Place place, IFormFile image, List<IFormFile> multipleImages)
        {
            if (ModelState.IsValid)
            {
                // Handle the main image upload
                if (image != null)
                {
                    var headerImageName = Guid.NewGuid() + Path.GetExtension(image.FileName);

                    var mainImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/place");
                    if (!Directory.Exists(mainImagePath))
                    {
                        Directory.CreateDirectory(mainImagePath);
                    }

                    var headerSavePath = Path.Combine(mainImagePath, headerImageName);
                    await using (var stream = new FileStream(headerSavePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    place.MainImage = $"/img/place/{headerImageName}";
                }

                // Handle multiple images upload
                if (multipleImages != null && multipleImages.Count > 0)
                {
                    place.MultipleImages = new List<string>();
                    foreach (var img in multipleImages)
                    {
                        if (img.Length > 0)
                        {
                            var multipleImageName = Guid.NewGuid() + Path.GetExtension(img.FileName);
                            var multipleImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/place");

                            if (!Directory.Exists(multipleImagePath))
                            {
                                Directory.CreateDirectory(multipleImagePath);
                            }

                            var imageSavePath = Path.Combine(multipleImagePath, multipleImageName);
                            await using (var stream = new FileStream(imageSavePath, FileMode.Create))
                            {
                                await img.CopyToAsync(stream);
                            }

                            place.MultipleImages.Add($"/img/place/{multipleImageName}");
                        }
                    }
                }
                await _context.Places.AddAsync(place);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "FossTech");
            }

            return View(place);
        }


        // GET: FossTech/Places/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var place = await _context.Places.FindAsync(id);
            if (place == null)
            {
                return NotFound();
            }

            ViewBag.MumbaiDarshanTravelList = new SelectList(
                await _context.MumbaiDarshanTravels.OrderBy(t => t.Name).ToListAsync(),
                "Id", "Name", place.MumbaiDarshanTravelId);

            return View(place);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Place place, IFormFile image, List<IFormFile> multipleImages)
        {
            if (id != place.Id)
            {
                return NotFound();
            }

            var thisPost = await _context.Places.FindAsync(id);
            if (thisPost == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid) return View(place);

            if (image != null && image.Length > 0)
            {
                var imageName = Guid.NewGuid() + Path.GetExtension(image.FileName);
                var mainImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/place");

                if (!Directory.Exists(mainImagePath))
                {
                    Directory.CreateDirectory(mainImagePath);
                }

                var savePath = Path.Combine(mainImagePath, imageName);
                await using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                thisPost.MainImage = $"/img/place/{imageName}";
            }

            if (multipleImages != null && multipleImages.Count > 0)
            {
                // Delete old multiple images
                foreach (var imgPath in thisPost.MultipleImages)
                {
                    //var oldMultipleImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", imgPath.TrimStart('/'));
                    var oldMultipleImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/place");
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
                        var multipleImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/place");

                        if (!Directory.Exists(multipleImagePath))
                        {
                            Directory.CreateDirectory(multipleImagePath);
                        }

                        var imageSavePath = Path.Combine(multipleImagePath, multipleImageName);
                        await using (var stream = new FileStream(imageSavePath, FileMode.Create))
                        {
                            await img.CopyToAsync(stream);
                        }

                        thisPost.MultipleImages.Add($"/img/place/{multipleImageName}");
                    }
                }
            }


            thisPost.Name = place.Name;
            thisPost.Slug = place.Slug;
            thisPost.SortOrder = place.SortOrder;
            thisPost.ShortDescription = place.ShortDescription;
            thisPost.Description = place.Description;
            thisPost.VideoUrl = place.VideoUrl;
            thisPost.ShortsUrl = place.ShortsUrl;
            thisPost.MetaDescription= place.MetaDescription;
            thisPost.MetaKeyword = place.MetaKeyword;
            thisPost.SortOrder= place.SortOrder;
            thisPost.MumbaiDarshanTravelId = place.MumbaiDarshanTravelId;
            _context.Entry(thisPost).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "FossTech");
        }






        // GET: FossTech/Places/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var place = await _context.Places
                .FirstOrDefaultAsync(m => m.Id == id);
            if (place == null)
            {
                return NotFound();
            }

            return View(place);
        }

        // POST: FossTech/Places/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var place = await _context.Places.FindAsync(id);
                if (place != null)
                {
                    _context.Places.Remove(place);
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

        private bool PlaceExists(int id)
        {
            return _context.Places.Any(e => e.Id == id);
        }
    }
}

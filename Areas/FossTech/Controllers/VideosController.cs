using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;
using FossTech.Models;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class VideosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string VideoUploadFolder = "wwwroot/videos";

        public VideosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FossTech/Videos
        public async Task<IActionResult> Index()
        {
            return View(await _context.Videos
                .OrderBy(v => v.SortOrder)
                .ThenBy(v => v.Id)
                .ToListAsync());
        }

        // GET: FossTech/Videos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var video = await _context.Videos.FirstOrDefaultAsync(m => m.Id == id);
            if (video == null) return NotFound();
            return View(video);
        }

        // GET: FossTech/Videos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: FossTech/Videos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormFile backgroundVideo, [Bind("Id,Title,Code,Description,SortOrder,IsActive")] Video video)
        {
            if (ModelState.IsValid)
            {
                // Ensure non-nullable DB columns never receive null
                video.Code = video.Code ?? string.Empty;
                video.VideoFile = video.VideoFile ?? string.Empty;

                // Handle optional background video upload
                if (backgroundVideo != null && backgroundVideo.Length > 0)
                {
                    var folder = Path.Combine(Directory.GetCurrentDirectory(), VideoUploadFolder);
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    var fileName = Guid.NewGuid() + Path.GetExtension(backgroundVideo.FileName);
                    var savePath = Path.Combine(folder, fileName);
                    await using (var stream = new FileStream(savePath, FileMode.Create))
                    {
                        await backgroundVideo.CopyToAsync(stream);
                    }
                    video.VideoFile = $"/videos/{fileName}";
                }

                _context.Add(video);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(video);
        }

        // GET: FossTech/Videos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var video = await _context.Videos.FindAsync(id);
            if (video == null) return NotFound();
            return View(video);
        }

        // POST: FossTech/Videos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormFile backgroundVideo, [Bind("Id,Title,Code,Description,SortOrder,IsActive")] Video video)
        {
            if (id != video.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _context.Videos.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);
                    if (existing == null) return NotFound();

                    // Ensure non-nullable DB columns never receive null
                    video.Code = video.Code ?? string.Empty;

                    if (backgroundVideo != null && backgroundVideo.Length > 0)
                    {
                        // Delete old file from disk
                        if (!string.IsNullOrEmpty(existing.VideoFile))
                        {
                            var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existing.VideoFile.TrimStart('/'));
                            if (System.IO.File.Exists(oldPath))
                                System.IO.File.Delete(oldPath);
                        }

                        var folder = Path.Combine(Directory.GetCurrentDirectory(), VideoUploadFolder);
                        if (!Directory.Exists(folder))
                            Directory.CreateDirectory(folder);

                        var fileName = Guid.NewGuid() + Path.GetExtension(backgroundVideo.FileName);
                        var savePath = Path.Combine(folder, fileName);
                        await using (var stream = new FileStream(savePath, FileMode.Create))
                        {
                            await backgroundVideo.CopyToAsync(stream);
                        }
                        video.VideoFile = $"/videos/{fileName}";
                    }
                    else
                    {
                        // Preserve existing file
                        video.VideoFile = existing.VideoFile ?? string.Empty;
                    }

                    _context.Update(video);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VideoExists(video.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(video);
        }

        // GET: FossTech/Videos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var video = await _context.Videos.FirstOrDefaultAsync(m => m.Id == id);
            if (video == null) return NotFound();
            return View(video);
        }

        // POST: FossTech/Videos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var video = await _context.Videos.FindAsync(id);
            if (video != null)
            {
                // Delete uploaded file from disk if exists
                if (!string.IsNullOrEmpty(video.VideoFile))
                {
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", video.VideoFile.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }
                _context.Videos.Remove(video);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VideoExists(int id)
        {
            return _context.Videos.Any(e => e.Id == id);
        }
    }
}

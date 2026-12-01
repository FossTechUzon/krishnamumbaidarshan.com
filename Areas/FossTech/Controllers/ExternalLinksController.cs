using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;
using FossTech.Models;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    public class ExternalLinksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExternalLinksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FossTech/ExternalLinks
        public async Task<IActionResult> Index()
        {
              return View(await _context.ExternalLinks.ToListAsync());
        }

        // GET: FossTech/ExternalLinks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.ExternalLinks == null)
            {
                return NotFound();
            }

            var externalLink = await _context.ExternalLinks
                .FirstOrDefaultAsync(m => m.Id == id);
            if (externalLink == null)
            {
                return NotFound();
            }

            return View(externalLink);
        }

        // GET: FossTech/ExternalLinks/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: FossTech/ExternalLinks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Url,SortOrder")] ExternalLink externalLink)
        {
            if (ModelState.IsValid)
            {
                _context.Add(externalLink);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(externalLink);
        }

        // GET: FossTech/ExternalLinks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.ExternalLinks == null)
            {
                return NotFound();
            }

            var externalLink = await _context.ExternalLinks.FindAsync(id);
            if (externalLink == null)
            {
                return NotFound();
            }
            return View(externalLink);
        }

        // POST: FossTech/ExternalLinks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Url,SortOrder")] ExternalLink externalLink)
        {
            if (id != externalLink.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(externalLink);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExternalLinkExists(externalLink.Id))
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
            return View(externalLink);
        }

        // GET: FossTech/ExternalLinks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.ExternalLinks == null)
            {
                return NotFound();
            }

            var externalLink = await _context.ExternalLinks
                .FirstOrDefaultAsync(m => m.Id == id);
            if (externalLink == null)
            {
                return NotFound();
            }

            return View(externalLink);
        }

        // POST: FossTech/ExternalLinks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.ExternalLinks == null)
            {
                return Problem("Entity set 'ApplicationDbContext.ExternalLinks'  is null.");
            }
            var externalLink = await _context.ExternalLinks.FindAsync(id);
            if (externalLink != null)
            {
                _context.ExternalLinks.Remove(externalLink);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ExternalLinkExists(int id)
        {
          return _context.ExternalLinks.Any(e => e.Id == id);
        }
    }
}

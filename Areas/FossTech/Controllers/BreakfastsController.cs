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
    public class BreakfastsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BreakfastsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FossTech/Breakfasts
        public async Task<IActionResult> Index()
        {
              return View(await _context.Breakfasts.OrderBy(x => x.SortOrder).ToListAsync());
        }

        // GET: FossTech/Breakfasts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Breakfasts == null)
            {
                return NotFound();
            }

            var breakfast = await _context.Breakfasts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (breakfast == null)
            {
                return NotFound();
            }

            return View(breakfast);
        }

        // GET: FossTech/Breakfasts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: FossTech/Breakfasts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Price,Status,SortOrder")] Breakfast breakfast)
        {
            if (ModelState.IsValid)
            {
                _context.Add(breakfast);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(breakfast);
        }

        // GET: FossTech/Breakfasts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Breakfasts == null)
            {
                return NotFound();
            }

            var breakfast = await _context.Breakfasts.FindAsync(id);
            if (breakfast == null)
            {
                return NotFound();
            }
            return View(breakfast);
        }

        // POST: FossTech/Breakfasts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Price,Status,SortOrder")] Breakfast breakfast)
        {
            if (id != breakfast.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(breakfast);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BreakfastExists(breakfast.Id))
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
            return View(breakfast);
        }

        // GET: FossTech/Breakfasts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Breakfasts == null)
            {
                return NotFound();
            }

            var breakfast = await _context.Breakfasts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (breakfast == null)
            {
                return NotFound();
            }

            return View(breakfast);
        }

        // POST: FossTech/Breakfasts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Breakfasts == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Breakfasts'  is null.");
            }
            var breakfast = await _context.Breakfasts.FindAsync(id);
            if (breakfast != null)
            {
                _context.Breakfasts.Remove(breakfast);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSelected(List<int> leadIds)
        {

            var leadsToDelete = await _context.Breakfasts
            .Where(lead => leadIds.Contains(lead.Id))
            .ToListAsync();

            _context.Breakfasts.RemoveRange(leadsToDelete);
            await _context.SaveChangesAsync();


            return Ok("Success");
        }

        private bool BreakfastExists(int id)
        {
          return _context.Breakfasts.Any(e => e.Id == id);
        }
    }
}


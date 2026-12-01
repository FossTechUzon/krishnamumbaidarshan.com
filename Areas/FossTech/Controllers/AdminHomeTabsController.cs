using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FossTech.Areas.FossTech.Models;
using FossTech.Data;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class AdminHomeTabsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminHomeTabsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FossTech/AdminHomeTabs
        public async Task<IActionResult> Index()
        {
            return View(await _context.AdminHomeTabs.ToListAsync());
        }

        // GET: FossTech/AdminHomeTabs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adminHomeTab = await _context.AdminHomeTabs
                .FirstOrDefaultAsync(m => m.Id == id);
            if (adminHomeTab == null)
            {
                return NotFound();
            }

            return View(adminHomeTab);
        }

        // GET: FossTech/AdminHomeTabs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: FossTech/AdminHomeTabs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdminHomeTab adminHomeTab)
        {
            if (ModelState.IsValid)
            {
                _context.Add(adminHomeTab);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(adminHomeTab);
        }

        // GET: FossTech/AdminHomeTabs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adminHomeTab = await _context.AdminHomeTabs.FindAsync(id);
            if (adminHomeTab == null)
            {
                return NotFound();
            }
            return View(adminHomeTab);
        }

        // POST: FossTech/AdminHomeTabs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AdminHomeTab adminHomeTab)
        {
            if (id != adminHomeTab.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(adminHomeTab);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AdminHomeTabExists(adminHomeTab.Id))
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
            return View(adminHomeTab);
        }

        // GET: FossTech/AdminHomeTabs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adminHomeTab = await _context.AdminHomeTabs
                .FirstOrDefaultAsync(m => m.Id == id);
            if (adminHomeTab == null)
            {
                return NotFound();
            }

            return View(adminHomeTab);
        }

        // POST: FossTech/AdminHomeTabs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var adminHomeTab = await _context.AdminHomeTabs.FindAsync(id);
            _context.AdminHomeTabs.Remove(adminHomeTab);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AdminHomeTabExists(int id)
        {
            return _context.AdminHomeTabs.Any(e => e.Id == id);
        }
    }
}

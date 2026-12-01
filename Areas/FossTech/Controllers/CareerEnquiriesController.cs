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
    public class CareerEnquiriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CareerEnquiriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FossTech/CareerEnquiries
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.CareerEnquiries.Include(c => c.Career);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: FossTech/CareerEnquiries/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CareerEnquiries == null)
            {
                return NotFound();
            }

            var careerEnquiry = await _context.CareerEnquiries
                .Include(c => c.Career)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (careerEnquiry == null)
            {
                return NotFound();
            }

            return View(careerEnquiry);
        }

        // GET: FossTech/CareerEnquiries/Create
        public IActionResult Create()
        {
            ViewData["CareerId"] = new SelectList(_context.Careers, "Id", "Id");
            return View();
        }

        // POST: FossTech/CareerEnquiries/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FullName,MobileNumber,Email,AreaLocation,CareerId")] CareerEnquiry careerEnquiry)
        {
            if (ModelState.IsValid)
            {
                _context.Add(careerEnquiry);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CareerId"] = new SelectList(_context.Careers, "Id", "Id", careerEnquiry.CareerId);
            return View(careerEnquiry);
        }

        // GET: FossTech/CareerEnquiries/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CareerEnquiries == null)
            {
                return NotFound();
            }

            var careerEnquiry = await _context.CareerEnquiries.FindAsync(id);
            if (careerEnquiry == null)
            {
                return NotFound();
            }
            ViewData["CareerId"] = new SelectList(_context.Careers, "Id", "Id", careerEnquiry.CareerId);
            return View(careerEnquiry);
        }

        // POST: FossTech/CareerEnquiries/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,MobileNumber,Email,AreaLocation,CareerId")] CareerEnquiry careerEnquiry)
        {
            if (id != careerEnquiry.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(careerEnquiry);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CareerEnquiryExists(careerEnquiry.Id))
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
            ViewData["CareerId"] = new SelectList(_context.Careers, "Id", "Id", careerEnquiry.CareerId);
            return View(careerEnquiry);
        }

        // GET: FossTech/CareerEnquiries/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CareerEnquiries == null)
            {
                return NotFound();
            }

            var careerEnquiry = await _context.CareerEnquiries
                .Include(c => c.Career)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (careerEnquiry == null)
            {
                return NotFound();
            }

            return View(careerEnquiry);
        }

        // POST: FossTech/CareerEnquiries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CareerEnquiries == null)
            {
                return Problem("Entity set 'ApplicationDbContext.CareerEnquiries'  is null.");
            }
            var careerEnquiry = await _context.CareerEnquiries.FindAsync(id);
            if (careerEnquiry != null)
            {
                _context.CareerEnquiries.Remove(careerEnquiry);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSelected(List<int> leadIds)
        {

            var leadsToDelete = await _context.CareerEnquiries
            .Where(lead => leadIds.Contains(lead.Id))
            .ToListAsync();

            _context.CareerEnquiries.RemoveRange(leadsToDelete);
            await _context.SaveChangesAsync();


            return Ok("Success");
        }

        private bool CareerEnquiryExists(int id)
        {
          return _context.CareerEnquiries.Any(e => e.Id == id);
        }
    }
}

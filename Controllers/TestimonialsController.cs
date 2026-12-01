using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;

namespace FossTech.Controllers
{
    public class TestimonialsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TestimonialsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Vendors = await _context.Vendors.ToListAsync();
            var mebmbers = await _context.Testimonials.OrderBy(x => x.Order).ToListAsync();

            return View(mebmbers);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id == 0)
            {
                return BadRequest();
            }
            var member = await _context.Testimonials.FindAsync(id);

            if (member == null)
            {
                return BadRequest();
            }

            return View(member);

        }
    }
}

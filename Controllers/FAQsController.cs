using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;

namespace FossTech.Controllers
{
    public class FAQsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FAQsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var faq = await _context.FAQs
                .OrderBy(x => x.Order)
                .ToListAsync();
            ViewBag.Vendors = await _context.Vendors.ToListAsync();
           
            return View(faq);
        }

        
    }
}

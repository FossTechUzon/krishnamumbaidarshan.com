using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FossTech.Data;
using FossTech.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FossTech.Controllers
{
    public class AboutUsController : Controller
    {
        private readonly ILogger<AboutUsController> _logger;
        private readonly ApplicationDbContext _context;

       

        public AboutUsController(ILogger<AboutUsController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;



        }
        public async Task<IActionResult> Index()
        {

            AboutViewModel model = new AboutViewModel()
            {
                Images = await _context.Images.Take(5).ToListAsync(),
                AboutUsList = await _context.AboutUs.ToListAsync(),
                vendor = await _context.Vendors.OrderBy(x => x.SortOrder).ToListAsync()
        };

            return View(model);
        }

        public class AboutViewModel
        {
            public List<Vendor> vendor { get; set; }

            public List<Image> Images { get; set; }
            public List<AboutUs> AboutUsList { get; set; }
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var footer = await _context.AboutUs
                .FirstOrDefaultAsync(m => m.AboutUsId == id);
            if (footer == null)
            {
                return NotFound();
            }

            return View(footer);
        }
    }
}
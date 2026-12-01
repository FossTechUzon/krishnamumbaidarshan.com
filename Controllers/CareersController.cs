using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FossTech.Data;
using FossTech.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FossTech.Models.ProductModels;
using X.PagedList;
using FossTech.Extensions;

namespace FossTech.Controllers
{
    public class CareersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CareersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Categories
        public async Task<IActionResult> Index()
        {
            var cats = await _context.Careers.OrderBy(x => x.SortOrder).ToListAsync();
            ViewBag.Vendors = await _context.Vendors.ToListAsync();
            return View(cats);
        }

        [HttpPost]
        public async Task<IActionResult> Index(CareerEnquiry careerEnquiry)
        {
            if (ModelState.IsValid)
            {
                _context.Add(careerEnquiry);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index)).WithSuccess("Your Enquiry has submitted successfully we will reach you shortly");
            }
        
            return View(careerEnquiry).WithError("Error");
        }
    }
}

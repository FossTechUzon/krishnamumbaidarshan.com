using FossTech.Data;
using FossTech.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace FossTech.Controllers
{
    public class OurStoryController : Controller
    {

        private readonly ApplicationDbContext _context;
        public OurStoryController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.AboutUs = await _context.AboutUs.FirstOrDefaultAsync();
            ViewBag.Vendors = await _context.Vendors.ToListAsync();
            return View();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;
using FossTech.Models;

namespace FossTech.Controllers
{
    public class MumbaiDarshanTravelController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MumbaiDarshanTravelController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: MumbaiDarshanTravel/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var travel = await _context.MumbaiDarshanTravels
                .FirstOrDefaultAsync(m => m.Id == id);
            if (travel == null)
            {
                return NotFound();
            }

            return View(travel);
        }
    }
}

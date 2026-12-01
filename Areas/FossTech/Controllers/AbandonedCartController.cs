using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class AbandonedCartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AbandonedCartController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var result = await _context.Users.Where(x => x.Cart.Any())
                .Include(x => x.Cart)
                .ToListAsync();

            return View(result);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .Include(x => x.Cart)
                .ThenInclude(x => x.TravelRoute)
                .ThenInclude(x => x.RoutePickupPoints)
                .ThenInclude(x => x.PickupPoint)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }
    }
}

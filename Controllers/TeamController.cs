using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;

namespace FossTech.Controllers
{
    public class TeamController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TeamController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var mebmbers = await _context.Teams
                .OrderBy(x => x.SortOrder)
                .ToListAsync();
            ViewBag.Vendors = await _context.Vendors.ToListAsync();
            //foreach (var item in mebmbers)
            //{
            //    _context.Testimonials.Add(new Models.Testimonial
            //    {
            //        Image = item.Image,
            //        Name = item.Name,
            //        Review = item.Post,
            //        Order = item.SortOrder
            //    });

            //    await _context.SaveChangesAsync();
            //}

            return View(mebmbers);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id == 0)
            {
                return BadRequest();
            }
            var member = await _context.Teams.FindAsync(id);

            if (member == null)
            {
                return BadRequest();
            }

            return View(member);

        }
    }
}

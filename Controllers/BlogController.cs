using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FossTech.Data;
using FossTech.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList;

namespace FossTech.Controllers
{
    public class BlogController : Controller
    {
        private readonly ApplicationDbContext _context;
        public BlogController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Route("blog")]
        public async Task<IActionResult> Index(string query = null)
        {
			ViewBag.Vendors = await _context.Vendors.ToListAsync();
			ViewBag.Posts = await _context.Posts.OrderByDescending(a => a.CreatedAt).Take(3).ToListAsync();
            if (query == null)
            {
                return View(await _context.Posts.OrderByDescending(o => o.CreatedAt).ToListAsync());
            }

            ViewBag.Query = query;

            var posts = await _context.Posts.Where(x => x.Title.Contains(query)).OrderByDescending(o => o.CreatedAt).ToListAsync();

            return View(posts);
        }

        [Route("blog/{Id?}/{slug?}")]
        public async Task<IActionResult> Details(int? id, string slug)
        {

            if (id == null)
            {
                return NotFound();
            }

            var post = await _context.Posts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (post == null)
            {
                return NotFound();
            }
            ViewBag.Vendors = await _context.Vendors.ToListAsync();
            ViewBag.Posts = await _context.Posts.OrderByDescending(a => a.CreatedAt).Take(4).ToListAsync();

            return View(post);
        }
    }
}
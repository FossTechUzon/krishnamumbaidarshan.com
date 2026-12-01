using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FossTech.Data;
using FossTech.Extensions;
using FossTech.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FossTech.Models.ProductModels;

namespace FossTech.Controllers
{
    [Authorize]
    public class WishlistsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public WishlistsController(ApplicationDbContext context, UserManager<ApplicationUser>  userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            ApplicationUser user = await _userManager.GetUserAsync(HttpContext.User);

            List<WishList> wishList = await _context.WishList
                .Where(u => u.UserId == user.Id)
                .Include(p => p.Product)
                .ThenInclude(i => i.Images)
                .ToListAsync(); 
            return View(wishList);
        }

        public async Task<IActionResult> Remove(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ApplicationUser user = await _userManager.GetUserAsync(HttpContext.User);
            if (user != null)
            {
                WishList wishList = await _context.WishList.Where(u => u.UserId == user.Id).Where(i => i.Id == id).FirstAsync();

                if (wishList != null)
                {
                    _context.Remove(wishList);
                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index)).WithSuccess("Product has been removed from wishlist.", null);
                }
            }
            return NotFound();
        }

        public async Task<IActionResult> Add(int? productId)
        {
            if (productId == null)
            {
                return NotFound();
            }

            Product product = await _context.Products.FindAsync(productId);
            ApplicationUser user = await _userManager.GetUserAsync(HttpContext.User);

            if (product == null)
            {
                return NotFound();
            }

           
            var exist = await _context.WishList.Where(p => p.ProductId == productId).Where(u => u.UserId.ToString() == user.Id)
                .FirstOrDefaultAsync();
            if (exist != null)
            {
                return RedirectToAction(nameof(Index)).WithWarning("Product already is in wishlist.", null);
            }

            if (user != null)
            {
                WishList wishList = new WishList
                {
                    Product = product,
                    UserId = user.Id
                };
                _context.Add(wishList);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index)).WithSuccess("Product has been added to wishlist.", null);
            }
            
            return NotFound();
        }
    }
}
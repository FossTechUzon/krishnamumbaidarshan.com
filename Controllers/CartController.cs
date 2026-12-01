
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
using InstaSharp.Model;

namespace FossTech.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CartController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public IActionResult Index()
        {
            string userIp = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();

            var cart = _context.Carts
                .Include(p => p.TravelRoute)
                .ThenInclude(i => i.RoutePickupPoints)
                .ThenInclude(x => x.PickupPoint)
                .Where(u => u.Ip == userIp)
                .ToList();

            return View(cart);
        }

        public IActionResult Remove(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            string userIp = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();
            var cart = _context.Carts.Where(u => u.Ip == userIp).Where(i => i.Id == id).FirstOrDefault();

            if (cart != null)
            {
                _context.Remove(cart);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index)).WithSuccess("Item has been removed from the cart.", null);
            }

            return NotFound();
        }

        [HttpPost]
        [AllowAnonymous]
        public IActionResult UpdateCart([FromBody] List<CartItem> items)
        {
            string userIp = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();
            if (items == null || !items.Any())
            {
                return BadRequest("Atleast Pass One Item");
            }

            foreach (var cartItem in items)
            {
                var cart = _context.Carts.Include(p => p.TravelRoute)
                .ThenInclude(i => i.RoutePickupPoints)
                .ThenInclude(x => x.PickupPoint).FirstOrDefault(i => i.Id == cartItem.CartId && i.Ip == userIp);

                if (cart != null)
                {
                    cart.NumberOfPassengers = cartItem.NumberOfPassengers;
                }
            }

            _context.SaveChanges();

            return Json(items);
        }

        [HttpGet]
        public IActionResult AddToCart(TravelRouteViewModel model)
        {
            TravelRoute travelRoute = _context.TravelRoutes.Find(model.TravelRouteId);

            if (travelRoute == null)
            {
                return NotFound();
            }

            string userIp = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();

            var exist = _context.Carts.Where(p => p.TravelRouteId == model.TravelRouteId).Where(u => u.Ip == userIp).FirstOrDefault();

            if (exist != null)
            {
                return RedirectToAction("PaymentOptions", "Checkout").WithWarning("Travel Route is already in the cart.", null);
            }

            var cart = new Cart
            {
                TravelRouteId = model.TravelRouteId,
                Ip = userIp,
                NumberOfPassengers = model.NumberOfPassengers,
                IsAcBus = model.IsAcBus,
                PickupPointId = model.PickupPointId,
                SelectedLunchId = model.SelectedLunchId,
                IsBreakfastIncluded = model.IsBreakfastIncluded,
                TravelDate = model.TravelDate,

                TotalPrice = model.TotalPrice,
                SinglePrice = model.SinglePrice,
            };

            _context.Add(cart);
            _context.SaveChanges();

            return RedirectToAction("PaymentOptions", "Checkout").WithSuccess("Travel Route added to the cart", null);
        }

        public IActionResult RemoveShop(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            string userIp = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();
            var cart = _context.Carts.Where(u => u.Ip == userIp).Where(i => i.Id == id).FirstOrDefault();

            if (cart != null)
            {
                _context.Remove(cart);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index)).WithSuccess("Item has been removed from the cart.", null);
            }

            return NotFound();
        }
    }

    public class CartItem
    {
        public int CartId { get; set; }
        public int NumberOfPassengers { get; set; }
    }
}

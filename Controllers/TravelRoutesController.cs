using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;
using FossTech.Models;
using System.ComponentModel.DataAnnotations;

namespace FossTech.Controllers
{
    public class TravelRoutesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TravelRoutesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TravelRoutes
        public async Task<IActionResult> Index()
        {
            ViewBag.Websetting = await _context.WebSettings.FirstOrDefaultAsync();
            return View(await _context.TravelRoutes.Include(x => x.RoutePickupPoints).ThenInclude(x => x.PickupPoint).OrderBy(x => x.SortOrder).ToListAsync());
        }

        [Route("{controller}/{id}/{slug?}")]
        // GET: TravelRoutes/Details/5
        public async Task<IActionResult> Details(int? id, string slug)
        {
            if (id == null || _context.TravelRoutes == null)
            {
                return NotFound();
            }

            var travelRoute = await _context.TravelRoutes.Include(x => x.RoutePickupPoints).ThenInclude(x => x.PickupPoint)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (travelRoute == null)
            {
                return NotFound();
            }

            return View(travelRoute);
        }

        [Route("{controller}/Booking/{id}/{slug?}")]
        // GET: TravelRoutes/Details/5
        public async Task<IActionResult> Booking(int? id, string slug, bool? isAc)
        {
            if (id == null || _context.TravelRoutes == null)
            {
                return NotFound();
            }

            var travelRoute = await _context.TravelRoutes.Include(x => x.RoutePickupPoints).ThenInclude(x => x.PickupPoint)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (travelRoute == null)
            {
                return NotFound();
            }

            ViewBag.Meals = await _context.Meals.OrderBy(x => x.SortOrder).ToListAsync();

            var firstPickup = travelRoute.RoutePickupPoints.FirstOrDefault()?.PickupPoint;
            var acDefault = firstPickup?.AcPrice > 0 && firstPickup.AcPrice != 499 ? firstPickup.AcPrice : 300;
            var nonAcDefault = firstPickup?.NonAcPrice > 0 && firstPickup.NonAcPrice != 450 ? firstPickup.NonAcPrice : 250;
            bool selectedAc = isAc ?? true;

            var model = new TravelRouteViewModel
            {
                TravelRoute = travelRoute,
                TravelRouteId = travelRoute.Id,
                TravelDate = DateTime.Now.Date,
                NumberOfPassengers = 1,
                IsAcBus = selectedAc,
                TotalPrice = selectedAc ? acDefault : nonAcDefault,
            };

            return View(model);
        }

        [HttpGet]
        [Route("{controller}/GetPrice")]
        public async Task<IActionResult> GetPrice(bool isAcBus, int pickupPointId, int selectedLunchId, int numberOfPassengers, int? id)
        {
            var travelRoute = await _context.TravelRoutes
                .Include(x => x.RoutePickupPoints)
                .ThenInclude(x => x.PickupPoint)
                .FirstOrDefaultAsync(m => m.Id == id);

            var selectedPickupPoint = travelRoute?.RoutePickupPoints?.FirstOrDefault(p => p.PickupPoint.Id == pickupPointId);
            var pickupPointPrice = isAcBus 
                ? (selectedPickupPoint?.PickupPoint?.AcPrice > 0 && selectedPickupPoint.PickupPoint.AcPrice != 499 ? selectedPickupPoint.PickupPoint.AcPrice : 300) 
                : (selectedPickupPoint?.PickupPoint?.NonAcPrice > 0 && selectedPickupPoint.PickupPoint.NonAcPrice != 450 ? selectedPickupPoint.PickupPoint.NonAcPrice : 250);

            var selectedMeal = _context.Meals.Find(selectedLunchId);
            var mealPrice = selectedMeal?.Price ?? 0;

            var newTotalPrice = (pickupPointPrice + mealPrice) * numberOfPassengers;

            return Ok(new { totalPrice = newTotalPrice });
        }


        [Route("{controller}/{action}")]
        public async Task<IActionResult> CouponCheck(string CouponCode)
        {
            var coupon = await _context.Coupons
                .Where(x => x.IsActive == true)
                .Where(x => x.Code == CouponCode)
                .Where(x => x.ExpiryDate > DateTime.Now)
                .FirstOrDefaultAsync();

            if (coupon != null)
            {
                return new JsonResult(true);
            }
            else
            {
                return new JsonResult(false);
            }
        }

    }

    public class TravelRouteViewModel
    {
        public bool IsAcBus { get; set; } // Indicates whether it's an AC bus or not
        [DataType(dataType: DataType.Date)]
        public DateTime TravelDate { get; set; } // Date of traveling
        public string PickupPointId { get; set; } // Selected pickup point ID
        public bool IsBreakfastIncluded { get; set; } // Indicates if breakfast is included
        public string SelectedLunchId { get; set; } // Selected lunch preference ID
        public double TotalPrice { get; set; } // Total price for the booking
        public double SinglePrice { get; set; } // Total price for the booking
        public int NumberOfPassengers { get; set; } // Number of passengers
        public int TravelRouteId { get; set; }
        public TravelRoute TravelRoute { get; set; }
    }
}

using System;
using System.Linq;
using System.Threading.Tasks;
using FossTech.Areas.FossTech.ViewModels;
using FossTech.Data;
using FossTech.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    [Authorize(Roles = "Admin")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class FossTechController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FossTechController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string filter = "7days")
        {
            var now = DateTime.Now;
            var year = now.Year;
            var month = now.Month;
            var firstDayOfMonth = new DateTime(year, month, 1);
            var todayStart = now.Date;
            var todayEnd = todayStart.AddDays(1);
            var sevenDaysAgo = todayStart.AddDays(-7);

            // 1. Calculate Today's actual totals across all orders
            var todayOrders = await _context.Orders
                .Where(o => o.CreatedAt >= todayStart && o.CreatedAt < todayEnd)
                .ToListAsync();

            var todayBookingsCount = todayOrders.Count;
            var todayTotalAmount = todayOrders.Sum(o => o.Amount);
            var todaySuccessOrders = todayOrders.Where(o => 
                (o.PaymentStatus ?? "").Equals("SUCCESS", StringComparison.OrdinalIgnoreCase) || 
                (o.PaymentStatus ?? "").Equals("Paid", StringComparison.OrdinalIgnoreCase) ||
                (o.Status ?? "").Equals("SUCCESS", StringComparison.OrdinalIgnoreCase)).ToList();
            var todaySuccessCount = todaySuccessOrders.Count;
            var todaySuccessAmount = todaySuccessOrders.Sum(o => o.Amount);
            var todayPassengersCount = todayOrders.Sum(o => o.NumberOfPassengers);

            // 2. Query orders according to filter
            IQueryable<Order> ordersQuery = _context.Orders.Include(o => o.Address);
            string currentFilter = string.IsNullOrEmpty(filter) ? "7days" : filter.ToLower();

            if (currentFilter == "today")
            {
                ordersQuery = ordersQuery.Where(o => o.CreatedAt >= todayStart && o.CreatedAt < todayEnd);
            }
            else if (currentFilter == "7days")
            {
                ordersQuery = ordersQuery.Where(o => o.CreatedAt >= sevenDaysAgo);
            }
            // If "all", fetch all bookings

            var recentBookings = await ordersQuery
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var filteredBookingsCount = recentBookings.Count;
            var filteredTotalAmount = recentBookings.Sum(o => o.Amount);
            var filteredSuccessOrders = recentBookings.Where(o => 
                (o.PaymentStatus ?? "").Equals("SUCCESS", StringComparison.OrdinalIgnoreCase) || 
                (o.PaymentStatus ?? "").Equals("Paid", StringComparison.OrdinalIgnoreCase) ||
                (o.Status ?? "").Equals("SUCCESS", StringComparison.OrdinalIgnoreCase)).ToList();
            var filteredSuccessCount = filteredSuccessOrders.Count;
            var filteredSuccessAmount = filteredSuccessOrders.Sum(o => o.Amount);
            var filteredPendingCount = recentBookings.Count(o => 
                (o.PaymentStatus ?? "").Equals("Pending", StringComparison.OrdinalIgnoreCase) ||
                (o.Status ?? "").Equals("Pending", StringComparison.OrdinalIgnoreCase));
            var filteredPassengersCount = recentBookings.Sum(o => o.NumberOfPassengers);

            var model = new AdminViewModel
            {
                Posts = await _context.Posts.CountAsync(),
                Messages = await _context.ContactMessages.CountAsync(),
                Categories = await _context.Categories.CountAsync(),
                Products = await _context.Products.CountAsync(),
                UniqueVisitors = await _context.Visitors.CountAsync(),
                TotalVisitors = await _context.Visitors.SumAsync(x => x.CountOfVisit),
                Orders = await _context.Orders.CountAsync(),
                Enquiry = await _context.ContactMessages.CountAsync(),
                Reviews = await _context.Reviews.CountAsync(),
                Testimonials = await _context.Testimonials.CountAsync(),
                Carts = await _context.Users.Where(x => x.Cart.Any()).CountAsync(),
                Category = await _context.Categories.CountAsync(),
                SubCategory = await _context.SubCategories.CountAsync(),
                Coupons = await _context.Coupons.CountAsync(),
                Deals = await _context.Deals.CountAsync(),
                Blog = await _context.Posts.CountAsync(),
                CustomPages = await _context.Pages.CountAsync(),
                Tax = await _context.Taxes.CountAsync(),
                Menu = await _context.Menus.CountAsync(),
                Users = await _context.Users.CountAsync(),
                NewUsers = await _context.Users.Where(x => x.CreatedAt > Convert.ToDateTime($"01/{month}/{year}")).CountAsync(),
                RecentBookings = recentBookings,

                TodayBookingsCount = todayBookingsCount,
                TodayTotalAmount = todayTotalAmount,
                TodaySuccessCount = todaySuccessCount,
                TodaySuccessAmount = todaySuccessAmount,
                TodayPassengersCount = todayPassengersCount,

                FilteredBookingsCount = filteredBookingsCount,
                FilteredTotalAmount = filteredTotalAmount,
                FilteredSuccessCount = filteredSuccessCount,
                FilteredSuccessAmount = filteredSuccessAmount,
                FilteredPendingCount = filteredPendingCount,
                FilteredPassengersCount = filteredPassengersCount,

                CurrentFilter = currentFilter
            };

            return View(model);
        }
    }
}

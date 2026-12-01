using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using FossTech.Data;
using FossTech.Extensions;
using FossTech.Models;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(ApplicationDbContext context, ILogger<OrdersController> logger = null)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<IActionResult> Index(DateTime? travelDate, DateTime? bookingDate, string status, string pickUpPoint, string travelPoint, string busType)
        {
            // Fetch distinct values for dropdowns
            var statusList = await _context.Orders
                .Where(o => !string.IsNullOrEmpty(o.PaymentStatus))
                .Select(o => o.PaymentStatus)
                .Distinct()
                .ToListAsync();

            var pickUpPointList = await _context.Orders
                .Where(o => !string.IsNullOrEmpty(o.Location))
                .Select(o => o.Location)
                .Distinct()
                .ToListAsync();

            var travelPointList = await _context.Orders
                .Where(o => !string.IsNullOrEmpty(o.Name))
                .Select(o => o.Name)
                .Distinct()
                .ToListAsync();

            var busTypeList = await _context.Orders
                .Where(o => !string.IsNullOrEmpty(o.BusType))
                .Select(o => o.BusType)
                .Distinct()
                .ToListAsync();

            var ordersQuery = _context.Orders
                .Include(o => o.Address)
                .AsQueryable();

            // Apply filters if set
            if (travelDate.HasValue)
                ordersQuery = ordersQuery.Where(o => o.TravelDate.Date == travelDate.Value.Date);

            if (bookingDate.HasValue)
                ordersQuery = ordersQuery.Where(o => o.CreatedAt.Date == bookingDate.Value.Date);

            if (!string.IsNullOrEmpty(status))
                ordersQuery = ordersQuery.Where(o => o.PaymentStatus.Contains(status));

            if (!string.IsNullOrEmpty(pickUpPoint))
                ordersQuery = ordersQuery.Where(o => o.Location.Contains(pickUpPoint));

            if (!string.IsNullOrEmpty(travelPoint))
                ordersQuery = ordersQuery.Where(o => o.Name.Contains(travelPoint));

            if (!string.IsNullOrEmpty(busType))
                ordersQuery = ordersQuery.Where(o => o.BusType.Contains(busType));

            var orders = await ordersQuery.OrderByDescending(o => o.Id).ToListAsync();

            // Passing the data to the view
            ViewBag.StatusList = statusList;
            ViewBag.PickUpPointList = pickUpPointList;
            ViewBag.TravelPointList = travelPointList;
            ViewBag.BusTypeList = busTypeList;

            return View(orders);
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(u => u.Ip)
                .Include(a => a.Address)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            ViewData["Products"] = _context.Products;
            ViewData["Users"] = _context.Users;
            return View(order);
        }

 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Order order)
        {
            if (id != order.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index)).WithSuccess("Order has been updated.", null);
            }
            return View(order).WithError("Please recheck details.", null);
        }

        // GET: Admin/Orders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Admin/Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index)).WithSuccess("Order has been deleted", null);
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkDelete([FromForm] int[] ids)
        {
            if (ids == null || ids.Length == 0)
            {
                return RedirectToAction(nameof(Index)).WithError("No orders selected.", null);
            }

            var orders = await _context.Orders.Where(o => ids.Contains(o.Id)).ToListAsync();
            if (orders.Count == 0)
            {
                return RedirectToAction(nameof(Index)).WithError("No matching orders found.", null);
            }

            _context.Orders.RemoveRange(orders);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index)).WithSuccess($"Deleted {orders.Count} orders.", null);
        }
    }
}

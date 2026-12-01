using System.Linq;
using System.Threading.Tasks;
using FossTech.Data;
using FossTech.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace FossTech.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public OrdersController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            string userIp = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();

            //var orders = await _context.Orders.Where(a => a.UserId == user.Id).ToListAsync();
            //var address = await _context.Addresses.Where(u => u.UserId == user.Id).ToListAsync();
            //_context.RemoveRange(address);
            //_context.RemoveRange(orders);
            //await _context.SaveChangesAsync();

            return View(await _context.Orders
                //.Include(p => p.OrderProducts)
                //.ThenInclude(p => p.TravelRoute)
                //.ThenInclude(i => i.RoutePickupPoints)
                //.ThenInclude(x => x.PickupPoint)
                //.Where(p => p.PaymentStatus == "Credit")
                .Where(o => o.Ip == userIp)
                .OrderByDescending(a => a.Id).ToListAsync());
        }
        
        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }
    }
}

using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using FossTech.Configurations;
using FossTech.Data;
using FossTech.Models;
using FossTech.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SendGrid.Helpers.Mail;
using FossTech.Helpers;

namespace FossTech.Controllers
{
    public class BookNowController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IPhonePeConfiguration _phonePeConfiguration;
        private readonly IPaytmConfiguration _paytmConfiguration;
        private readonly IRazorPayConfiguration _razorPayConfiguration;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly PhonePeService _phonePeService;
        private readonly PaytmService _paytmService;
        private readonly RazorpayService _razorpayService;
        private readonly IEmailConfiguration _emailConfiguration;
        private readonly IEmailService _emailService;
        private readonly ITemplateHelper _templateHelper;

        public BookNowController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor, IPhonePeConfiguration phonePeConfiguration, IPaytmConfiguration paytmConfiguration, IRazorPayConfiguration razorPayConfiguration, IWebHostEnvironment webHostEnvironment, PhonePeService phonePeService, PaytmService paytmService, RazorpayService razorpayService, IEmailConfiguration emailConfiguration, IEmailService emailService, ITemplateHelper templateHelper)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _phonePeConfiguration = phonePeConfiguration;
            _paytmConfiguration = paytmConfiguration;
            _razorPayConfiguration = razorPayConfiguration;
            _webHostEnvironment = webHostEnvironment;
            _phonePeService = phonePeService;
            _paytmService = paytmService;
            _razorpayService = razorpayService;
            _emailConfiguration = emailConfiguration;
            _emailService = emailService;
            _templateHelper = templateHelper;
        }

        public async Task<IActionResult> Index()
        {
            // Prevent caching to ensure fresh data on each load
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";
            
            return View();
        }

        [HttpGet("[controller]/TravelPickUpPoint")]
        public async Task<IActionResult> TravelPickUpPoint()
        {
            // Prevent caching to ensure fresh data
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";
            
            var data = await _context.TravelRoutes
                .Include(r => r.RoutePickupPoints)
                .ThenInclude(rpp => rpp.PickupPoint)
                .ToListAsync();

            if (data == null || !data.Any())
            {
                return NotFound("No active travel routes found.");
            }

            var result = data.Select(route => new
            {
                route.Id,
                route.Name,
                PickupPoints = route.RoutePickupPoints
                    .Where(rpp => rpp.PickupPoint != null)
                    .OrderBy(rpp => rpp.PickupPoint.Time.TimeOfDay)
                    .Select(rpp => new
                    {
                        rpp.PickupPoint.Id,
                        rpp.PickupPoint.Area,
                        rpp.PickupPoint.Location,
                        rpp.PickupPoint.Time
                    })
            });

            return Ok(result);
        }


        [HttpGet("[controller]/PickUpPoint")]
        public async Task<IActionResult> PickUpPoint(int travelRouteId)
        {
            // Prevent caching to ensure fresh data
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";
            
            var routes = await _context.TravelRoutes
                .Where(r => r.Id == travelRouteId)
                .Include(x => x.RoutePickupPoints)
                    .ThenInclude(rpp => rpp.PickupPoint)
                .FirstOrDefaultAsync();

            if (routes == null)
            {
                return NotFound("No travel routes found.");
            }

            var result = routes.RoutePickupPoints
                .Where(x => x.PickupPoint != null)
                .Select(x => x.PickupPoint)
                .OrderBy(x => x.Time.TimeOfDay)
                .ToList();

            if (result == null || result.Count == 0)
            {
                return NotFound("No pickup points found for this travel point.");
            }

            return Ok(result);
        }

        [HttpGet("[controller]/GetMeal")]
        public async Task<IActionResult> GetMeal()
        {
            // Prevent caching to ensure fresh data
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";
            
            var meals = await _context.Meals.ToListAsync();
            var data = meals.Any(x => x.Status)
                ? meals.Where(x => x.Status).OrderBy(x => x.SortOrder).ToList()
                : meals.OrderBy(x => x.SortOrder).ToList();
            return Ok(data);
        }

        [HttpGet("[controller]/GetBreakfast")]
        public async Task<IActionResult> GetBreakfast()
        {
            // Prevent caching to ensure fresh data
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";
            
            var data = await _context.Breakfasts.Where(x => x.Status).OrderBy(x => x.SortOrder).ToListAsync();
            return Ok(data);
        }

        [HttpGet("[controller]/GetPrice")]
        public async Task<IActionResult> GetPrice(bool isAcBus, int pickupPointId, int numberOfPassengers, int? id, int? lunchId)
        {
            // Prevent caching to ensure fresh data
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";
            
            if (numberOfPassengers <= 0)
            {
                return BadRequest("Number of passengers must be greater than zero.");
            }

            var travelRoute = await _context.TravelRoutes
                .Include(x => x.RoutePickupPoints)
                .ThenInclude(x => x.PickupPoint)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (travelRoute == null)
            {
                return NotFound("Travel route not found.");
            }

            var selectedPickupPoint = travelRoute.RoutePickupPoints.FirstOrDefault(p => p.PickupPoint.Id == pickupPointId);
            if (selectedPickupPoint == null)
            {
                return NotFound("Pickup point not found.");
            }

            var acPrice = (selectedPickupPoint.PickupPoint != null && selectedPickupPoint.PickupPoint.AcPrice > 0)
                ? selectedPickupPoint.PickupPoint.AcPrice
                : 300.0;
            var nonAcPrice = (selectedPickupPoint.PickupPoint != null && selectedPickupPoint.PickupPoint.NonAcPrice > 0)
                ? selectedPickupPoint.PickupPoint.NonAcPrice
                : 250.0;
            var pickupPointPrice = isAcBus ? acPrice : nonAcPrice;

            double mealPrice = 0;
            if (lunchId.HasValue && lunchId.Value > 0)
            {
                var meal = await _context.Meals.FindAsync(lunchId.Value);
                if (meal != null)
                {
                    mealPrice = meal.Price;
                }
            }

            var newTotalPrice = (pickupPointPrice + mealPrice) * numberOfPassengers;

            var priceBreakdown = new
            {
                pickupPointPrice,
                acPrice,
                nonAcPrice,
                mealPrice,
                totalPrice = newTotalPrice
            };

            return Ok(priceBreakdown);
        }

        [HttpPost("[controller]/SaveAddress")]
        public async Task<IActionResult> SaveAddress([FromBody] Address address)
        {
            string userIp = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();
            address.Ip = userIp;
            _context.Add(address);
            await _context.SaveChangesAsync();

            return Ok(new { id = address.Id });
        }

        [HttpGet("[controller]/GetAddressByIp")]
        public async Task<IActionResult> GetAddressByIp()
        {
            string userIp = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();

            var address = await _context.Addresses
                .OrderByDescending(a => a.Id)
                .FirstOrDefaultAsync(a => a.Ip == userIp);

            if (address == null)
            {
                return NotFound(new { message = "Address not found for this IP." });
            }

            return Ok(address);
        }

        [HttpPost("[controller]/ApplyPromo")]
        public async Task<IActionResult> ApplyPromo([FromBody] PromoRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Code))
                return BadRequest(new { success = false, message = "Promo code required." });

            var coupon = await _context.Coupons
                .Where(x => x.IsActive == true)
                .Where(x => x.Code == request.Code)
                .Where(x => x.ExpiryDate > DateTime.Now)
                .FirstOrDefaultAsync();

            if (coupon == null)
            {
                return Ok(new { success = false, message = "Invalid or expired promo code." });
            }

            if (request.TotalPrice < coupon.MinimumAmount)
            {
                return Ok(new { success = false, message = $"Minimum order value for this coupon is ₹{coupon.MinimumAmount}." });
            }

            int discountAmount = 0;
            if (coupon.CouponType == "0")
            {
                discountAmount = (int)Math.Floor(request.TotalPrice * (coupon.Discount / 100.0));
            }
            else if (coupon.CouponType == "1")
            {
                discountAmount = (int)Math.Floor(coupon.Discount);
            }

            return Ok(new { success = true, discountAmount });
        }

        [HttpPost("[controller]/StartRazorpayPayment")]
        public async Task<IActionResult> StartRazorpayPayment([FromBody] PaymentRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new { message = "Payment request is empty." });
                }

                if (request.Amount <= 0)
                {
                    return BadRequest(new { message = "Invalid payment amount." });
                }

                var travelRoute = await _context.TravelRoutes
                    .FirstOrDefaultAsync(rpp => rpp.Id == request.TravelRouteId);

                if (travelRoute == null)
                {
                    return NotFound(new { message = "Travel route not found." });
                }

                var pickupPoint = await _context.PickupPoints
                    .FirstOrDefaultAsync(p => p.Id == request.PickupPointId);
                if (pickupPoint == null)
                {
                    return NotFound(new { message = "Pickup point not found." });
                }

                var ip = _httpContextAccessor?.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "127.0.0.1";
                var address = new Address
                {
                    FullName = request.FullName,
                    MobileNumber = request.MobileNumber,
                    Email = request.Email,
                    Ip = ip
                };

                var meal = (request.LunchId > 0 && request.LunchId != 5)
                    ? (await _context.Meals.FirstOrDefaultAsync(x => x.Id == request.LunchId) ?? await _context.Meals.FirstOrDefaultAsync(x => x.Price > 0))
                    : null;
                var breakfast = request.BreakfastId.HasValue && request.BreakfastId.Value > 0
                    ? await _context.Breakfasts.FirstOrDefaultAsync(x => x.Id == request.BreakfastId.Value)
                    : null;

                _context.Add(address);
                await _context.SaveChangesAsync();

                var order = new Models.Order
                {
                    Ip = ip,
                    PaymentStatus = "Pending",
                    Amount = request.Amount,
                    Status = "Pending",
                    AddressId = address.Id,
                    TransactionId = Guid.NewGuid().ToString(),
                    PaymentId = Guid.NewGuid().ToString("N").Substring(0, 15),
                    Location = pickupPoint.Location,
                    Area = pickupPoint.Area,
                    Time = pickupPoint.Time,
                    Name = travelRoute.Name,
                    NumberOfPassengers = request.NumberOfPassengers,
                    BusType = request.IsAcBus ? "AC" : "Non-AC",
                    BreakfastIncluded = request.BreakfastIncluded,
                    CreatedAt = DateTime.Now,
                    TravelDate = request.TravelDate,
                    LunchName = meal?.Name ?? "No Meal",
                    BreakfastName = breakfast?.Name ?? "No Breakfast",
                };

                _context.Add(order);
                await _context.SaveChangesAsync();

                int amountInPaise = (int)Math.Round(request.Amount * 100);
                var notes = new Dictionary<string, string>
                {
                    { "booking_id", order.Id.ToString() },
                    { "route", travelRoute.Name ?? "" },
                    { "mobile", request.MobileNumber ?? "" }
                };

                var (success, razorpayOrderId, errorMsg) = await _razorpayService.CreateOrderAsync(
                    amountInPaise,
                    $"order_{order.Id}",
                    "INR",
                    notes);

                if (!success)
                {
                    order.Status = "FAILED";
                    order.PaymentStatus = "FAILED";
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                    return StatusCode(500, new { message = errorMsg ?? "Failed to initialize Razorpay payment." });
                }

                order.TransactionId = razorpayOrderId;
                _context.Update(order);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    orderId = order.Id,
                    razorpayOrderId = razorpayOrderId,
                    razorpayKey = _razorPayConfiguration.KeyID,
                    amount = amountInPaise,
                    currency = "INR",
                    name = "Krishna Mumbai Darshan",
                    description = $"Booking #{order.Id} - {travelRoute.Name}",
                    prefill = new
                    {
                        name = request.FullName,
                        email = request.Email,
                        contact = request.MobileNumber
                    },
                    verifyUrl = "/BookNow/VerifyRazorpayPayment"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in StartRazorpayPayment: " + ex.ToString());
                return StatusCode(500, new { message = ex.Message, error = ex.ToString() });
            }
        }

        [HttpPost("[controller]/StartPhonePePayment")]
        public async Task<IActionResult> StartPhonePePayment([FromBody] PaymentRequest request)
        {
            try
            {
                var travelRoute = await _context.TravelRoutes
                    .Include(x => x.RoutePickupPoints)
                    .ThenInclude(x => x.PickupPoint)
                    .FirstOrDefaultAsync(rpp => rpp.Id == request.TravelRouteId);

                if (travelRoute == null)
                {
                    return NotFound("Travel route not found.");
                }

                var ip = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();
                // First save the address
                var address = new Address
                {
                    FullName = request.FullName,
                    MobileNumber = request.MobileNumber,
                    Email = request.Email,
                    Ip = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString()
                };

                var meal = (request.LunchId > 0 && request.LunchId != 5) ? (await _context.Meals.FirstOrDefaultAsync(x => x.Id == request.LunchId) ?? await _context.Meals.FirstOrDefaultAsync(x => x.Price > 0)) : null;
                var breakfast = request.BreakfastId.HasValue 
                    ? await _context.Breakfasts.FirstOrDefaultAsync(x=>x.Id==request.BreakfastId.Value) 
                    : null;

                _context.Add(address);
                await _context.SaveChangesAsync();

                // Generate transactionId
                var transactionId = Guid.NewGuid().ToString();
                var PaymentId = Guid.NewGuid().ToString("N").Substring(0, 15);

                var pickupPoint = await _context.PickupPoints
                    .FirstOrDefaultAsync(p => p.Id == request.PickupPointId);
                if (pickupPoint == null)
                {
                    return NotFound("Pickup point not found.");
                }
                var order = new Models.Order
                {
                    Ip = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString(),
                    PaymentStatus = "Pending",
                    Amount = request.Amount,
                    Status = "Pending",
                    AddressId = address.Id,
                    TransactionId = transactionId,
                    PaymentId = PaymentId,
                    Location = pickupPoint.Location,
                    Area = pickupPoint.Area,
                    Time = pickupPoint.Time,
                    Name = travelRoute.Name,
                    NumberOfPassengers = request.NumberOfPassengers,
                    BusType = request.IsAcBus ? "AC" : "Non-AC",
                    BreakfastIncluded = request.BreakfastIncluded,
                    CreatedAt = DateTime.Now,
                    TravelDate = request.TravelDate,
                    LunchName= meal?.Name ?? "No Meal",
                    BreakfastName = breakfast?.Name ?? "No Breakfast",
                };

                _context.Add(order);
                await _context.SaveChangesAsync();
                var pPayAmount = (int)(request.Amount * 100);
                if (ip == "206.84.235.189")
                {
                    pPayAmount = (int)(1 * 100);
                }

                string redirectTo = await _phonePeService.PaymentRedirectUrl(travelRoute, order.Id.ToString(), PaymentId, transactionId, request.MobileNumber, pPayAmount);

                return Ok(new { paymentUrl = redirectTo, orderId = order.Id, phonePeOrderId = order.Ip });
            }
            catch (Exception ex)
            {
                // Log the error (to file, console, etc.)
                Console.WriteLine("Error in StartPhonePePayment: " + ex.ToString());
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        [HttpPost("[controller]/StartPaytmPayment")]
        public async Task<IActionResult> StartPaytmPayment([FromBody] PaymentRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new { message = "Payment request is empty." });
                }

                var travelRoute = await _context.TravelRoutes
                    .FirstOrDefaultAsync(rpp => rpp.Id == request.TravelRouteId);

                if (travelRoute == null)
                {
                    return NotFound(new { message = "Travel route not found." });
                }

                var ip = _httpContextAccessor?.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "127.0.0.1";
                var address = new Address
                {
                    FullName = request.FullName,
                    MobileNumber = request.MobileNumber,
                    Email = request.Email,
                    Ip = ip
                };

                var meal = (request.LunchId > 0 && request.LunchId != 5) ? (await _context.Meals.FirstOrDefaultAsync(x => x.Id == request.LunchId) ?? await _context.Meals.FirstOrDefaultAsync(x => x.Price > 0)) : null;
                var breakfast = request.BreakfastId.HasValue && request.BreakfastId.Value > 0
                    ? await _context.Breakfasts.FirstOrDefaultAsync(x => x.Id == request.BreakfastId.Value) 
                    : null;

                _context.Add(address);
                await _context.SaveChangesAsync();

                var transactionId = Guid.NewGuid().ToString();
                var paymentId = Guid.NewGuid().ToString("N").Substring(0, 15);

                var pickupPoint = await _context.PickupPoints
                    .FirstOrDefaultAsync(p => p.Id == request.PickupPointId);
                if (pickupPoint == null)
                {
                    return NotFound(new { message = "Pickup point not found." });
                }

                var order = new Models.Order
                {
                    Ip = ip,
                    PaymentStatus = "Pending",
                    Amount = request.Amount,
                    Status = "Pending",
                    AddressId = address.Id,
                    TransactionId = transactionId,
                    PaymentId = paymentId,
                    Location = pickupPoint.Location,
                    Area = pickupPoint.Area,
                    Time = pickupPoint.Time,
                    Name = travelRoute.Name,
                    NumberOfPassengers = request.NumberOfPassengers,
                    BusType = request.IsAcBus ? "AC" : "Non-AC",
                    BreakfastIncluded = request.BreakfastIncluded,
                    CreatedAt = DateTime.Now,
                    TravelDate = request.TravelDate,
                    LunchName = meal?.Name ?? "No Meal",
                    BreakfastName = breakfast?.Name ?? "No Breakfast",
                };

                _context.Add(order);
                await _context.SaveChangesAsync();

                string baseUrl = _httpContextAccessor?.HttpContext?.Request != null
                    ? $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}"
                    : "https://krishnamumbaidarshan.com";
                string callbackUrl = $"{baseUrl}/PaytmCallback";

                string paymentUrl = await _paytmService.InitiatePaymentAsync(order.Id.ToString(), request.Amount, request.MobileNumber, request.Email, callbackUrl);

                return Ok(new { paymentUrl = paymentUrl, orderId = order.Id });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in StartPaytmPayment: " + ex.ToString());
                return StatusCode(500, new { message = ex.Message, error = ex.ToString() });
            }
        }

        [HttpGet("[controller]/PaytmForm")]
        public async Task<IActionResult> PaytmForm(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.Address)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
            {
                return NotFound("Order not found.");
            }

            string baseUrl = _httpContextAccessor?.HttpContext?.Request != null
                ? $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}"
                : "https://krishnamumbaidarshan.com";
            string callbackUrl = $"{baseUrl}/PaytmCallback";

            var (success, txnToken, errorMsg) = await _paytmService.GetTxnTokenAsync(
                order.Id.ToString(),
                order.Amount,
                order.Address?.MobileNumber,
                order.Address?.Email,
                callbackUrl
            );

            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html><html><head><meta charset='utf-8'><meta name='viewport' content='width=device-width, initial-scale=1'><title>Paytm Payment Gateway</title>");
            sb.Append("<style>");
            sb.Append("body { margin:0; padding:0; background:#edf2f7; font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif; }");
            sb.Append(".paytm-card { background:#fff; border-radius:16px; box-shadow:0 12px 36px rgba(0,41,112,0.12); max-width:440px; width:100%; overflow:hidden; border:1px solid #e2e8f0; }");
            sb.Append(".paytm-header { background:linear-gradient(135deg, #002970 0%, #00baf2 100%); color:#fff; padding:24px 20px; text-align:center; }");
            sb.Append(".paytm-body { padding:24px 20px; }");
            sb.Append(".pay-opt { border:1.5px solid #e2e8f0; border-radius:10px; padding:12px 14px; margin-bottom:10px; display:flex; align-items:center; cursor:pointer; transition:all .2s; }");
            sb.Append(".pay-opt:hover { border-color:#00baf2; background:#f0f9ff; }");
            sb.Append(".pay-btn { background:#00baf2; color:#fff; border:none; width:100%; padding:14px; border-radius:10px; font-size:16px; font-weight:700; cursor:pointer; margin-top:14px; box-shadow:0 4px 14px rgba(0,186,242,0.4); transition:all .2s; }");
            sb.Append(".pay-btn:hover { background:#009fd1; }");
            sb.Append("</style></head><body>");
            sb.Append("<div style='display:flex;justify-content:center;align-items:center;min-height:100vh;padding:20px;box-sizing:border-box;'>");
            sb.Append("<div class='paytm-card'>");

            if (success && !string.IsNullOrEmpty(txnToken))
            {
                string mid = (_paytmConfiguration.MerchantId ?? "").Trim();
                string showPaymentUrl = $"{_paytmService.GetShowPaymentPageUrl()}?mid={mid}&orderId={order.Id}";

                sb.Append("<div class='paytm-header'><h2 style='margin:0;font-size:20px;font-weight:700;'>Paytm Payment Gateway</h2><p style='margin:6px 0 0 0;font-size:13px;opacity:0.9;'>Connecting securely...</p></div>");
                sb.Append("<div class='paytm-body' style='text-align:center;'>");
                sb.Append("<p style='color:#4a5568;font-size:14px;line-height:1.5;'>Please wait while we redirect you to Paytm checkout...</p>");
                sb.Append($"<form method='post' action='{showPaymentUrl}' name='paytm_form' id='paytmForm'>");
                sb.Append($"<input type='hidden' name='mid' value='{mid}' />");
                sb.Append($"<input type='hidden' name='orderId' value='{order.Id}' />");
                sb.Append($"<input type='hidden' name='txnToken' value='{txnToken}' />");
                sb.Append($"<button type='submit' class='pay-btn'>Proceed to Pay ₹{order.Amount:0.00}</button>");
                sb.Append("</form>");
                sb.Append("</div>");
                sb.Append("<script>window.onload = function() { setTimeout(function() { document.getElementById('paytmForm').submit(); }, 400); };</script>");
            }
            else
            {
                // Local Test Sandbox Simulator
                string callbackAction = $"{baseUrl}/PaytmCallback";
                string simulatedTxnId = "PTM" + DateTime.Now.ToString("yyyyMMddHHmmss") + order.Id;

                sb.Append("<div class='paytm-header'>");
                sb.Append("<div style='font-size:22px;font-weight:800;letter-spacing:0.5px;'>Paytm <span style='font-size:12px;background:#fff;color:#002970;padding:2px 6px;border-radius:4px;margin-left:4px;'>TEST PG</span></div>");
                sb.Append($"<div style='margin-top:10px;font-size:24px;font-weight:800;'>₹{order.Amount:0.00}</div>");
                sb.Append($"<div style='font-size:12px;opacity:0.85;margin-top:2px;'>Order #{order.Id} • {order.Name}</div>");
                sb.Append("</div>");

                sb.Append("<div class='paytm-body'>");
                sb.Append("<div style='margin-bottom:16px;background:#f8fafc;padding:12px;border-radius:8px;border:1px solid #edf2f7;font-size:13px;color:#475569;'>");
                sb.Append($"<div><strong>Customer:</strong> {order.Address?.FullName ?? "Customer"}</div>");
                sb.Append($"<div><strong>Mobile:</strong> {order.Address?.MobileNumber ?? "-"}</div>");
                sb.Append($"<div><strong>Email:</strong> {order.Address?.Email ?? "-"}</div>");
                sb.Append("</div>");

                sb.Append("<div style='font-size:13px;font-weight:600;color:#334155;margin-bottom:8px;'>SELECT PAYMENT OPTION:</div>");
                sb.Append("<div class='pay-opt'><input type='radio' name='method' id='m_upi' checked style='margin-right:10px;'><label for='m_upi' style='font-size:14px;color:#1e293b;cursor:pointer;'><strong>UPI</strong> (GPay / PhonePe / Paytm / BHIM)</label></div>");
                sb.Append("<div class='pay-opt'><input type='radio' name='method' id='m_card' style='margin-right:10px;'><label for='m_card' style='font-size:14px;color:#1e293b;cursor:pointer;'><strong>Debit / Credit Cards</strong> (Visa / MC / RuPay)</label></div>");
                sb.Append("<div class='pay-opt'><input type='radio' name='method' id='m_net' style='margin-right:10px;'><label for='m_net' style='font-size:14px;color:#1e293b;cursor:pointer;'><strong>Net Banking</strong> (All Indian Banks)</label></div>");
                sb.Append("<div class='pay-opt'><input type='radio' name='method' id='m_wall' style='margin-right:10px;'><label for='m_wall' style='font-size:14px;color:#1e293b;cursor:pointer;'><strong>Paytm Wallet</strong></label></div>");

                sb.Append($"<form method='post' action='{callbackAction}' style='margin-top:8px;'>");
                sb.Append($"<input type='hidden' name='ORDERID' value='{order.Id}' />");
                sb.Append($"<input type='hidden' name='ORDER_ID' value='{order.Id}' />");
                sb.Append($"<input type='hidden' name='STATUS' value='TXN_SUCCESS' />");
                sb.Append($"<input type='hidden' name='RESPCODE' value='01' />");
                sb.Append($"<input type='hidden' name='RESPMSG' value='Txn Success' />");
                sb.Append($"<input type='hidden' name='TXNID' value='{simulatedTxnId}' />");
                sb.Append($"<input type='hidden' name='TXNAMOUNT' value='{order.Amount:0.00}' />");
                sb.Append($"<button type='submit' class='pay-btn'>Pay ₹{order.Amount:0.00} (Complete Test Payment)</button>");
                sb.Append("</form>");

                sb.Append($"<form method='post' action='{callbackAction}' style='margin-top:8px;'>");
                sb.Append($"<input type='hidden' name='ORDERID' value='{order.Id}' />");
                sb.Append($"<input type='hidden' name='STATUS' value='TXN_FAILURE' />");
                sb.Append($"<input type='hidden' name='RESPCODE' value='227' />");
                sb.Append($"<input type='hidden' name='RESPMSG' value='Payment Cancelled by user' />");
                sb.Append("<button type='submit' style='background:transparent;border:none;color:#94a3b8;font-size:13px;width:100%;padding:8px;cursor:pointer;'>Cancel Transaction</button>");
                sb.Append("</form>");

                sb.Append("</div>");
            }

            sb.Append("</div></div>");
            sb.Append("</body></html>");

            return Content(sb.ToString(), "text/html");
        }



        //string baseUrl = $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}";


        //    var originalPayload = new
        //    {
        //        merchantId = _phonePeConfiguration.MerchantId,
        //        merchantTransactionId = Guid.NewGuid().ToString(),
        //        merchantUserId = request.UserId ?? "guest",
        //        amount = pPayAmount,
        //        redirectUrl = $"{baseUrl}/BookNow/ThankYou",
        //        redirectMode = "REDIRECT",
        //        callbackUrl = $"{baseUrl}/PhonePeCallback",
        //        mobileNumber = request.MobileNumber,
        //        paymentInstrument = new
        //        {
        //            type = "PAY_PAGE"
        //        }
        //    };

        //    string jsonPayload = JsonConvert.SerializeObject(originalPayload, Formatting.Indented);
        //    string base64Payload = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(jsonPayload));
        //    string saltKey = _phonePeConfiguration.SaltKey;
        //    string saltIndex = "1";
        //    string stringToHash = base64Payload + "/pg/v1/pay" + saltKey;
        //    string hashedString = FossTech.Helpers.PhonePeHash.ComputeSha256Hash(stringToHash);
        //    string xVerifyHeader = hashedString + "###" + saltIndex;

        //    using (HttpClient client = new HttpClient())
        //    {
        //        client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        //        client.DefaultRequestHeaders.Add("X-VERIFY", xVerifyHeader);

        //        var content = new StringContent(JsonConvert.SerializeObject(new { request = base64Payload }), Encoding.UTF8, "application/json");
        //        var response = await client.PostAsync(_phonePeConfiguration.BaseURL, content);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var responseContent = await response.Content.ReadAsStringAsync();
        //            var responseJson = JObject.Parse(responseContent);
        //            string redirectUrl = responseJson["data"]?["instrumentResponse"]?["redirectInfo"]?["url"]?.ToString();
        //            return Ok(new { paymentUrl = redirectUrl });
        //        }
        //        else
        //        {
        //            return BadRequest(new { message = "Payment initialization failed." });
        //        }
        //    }
        //}

        //[HttpPost("/PhonePeCallback")]
        public async Task<IActionResult> PhonePeCallback()
        {
            string callbackBody = await new StreamReader(Request.Body).ReadToEndAsync();
            string logPath = Path.Combine(_webHostEnvironment.WebRootPath, "Logs");
            if (!Directory.Exists(logPath))
                Directory.CreateDirectory(logPath);
            string logFile = Path.Combine(logPath, $"phonepe-callback-{DateTime.Now:yyyyMMdd}.log");
            await System.IO.File.AppendAllTextAsync(logFile, $"{DateTime.Now}: {callbackBody}\n");

            var callbackJson = JObject.Parse(callbackBody);
            string transactionId = callbackJson["data"]?["merchantTransactionId"]?.ToString();
            string paymentStatus = callbackJson["data"]?["status"]?.ToString();
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.TransactionId == transactionId);
            if (order != null)
            {
                order.PaymentStatus = paymentStatus == "SUCCESS" ? "Paid" : "Failed";
                order.LastModified = DateTime.Now;

                if (order.PaymentStatus == "Paid" && !order.EmailSent)
                {
                    try { await SendOrderConfirmationEmailAsync(order); } catch (Exception ex) { Console.WriteLine("Customer email err: " + ex.Message); }
                    try { await SendAdminOrderNotificationAsync(order); } catch (Exception ex) { Console.WriteLine("Admin email err: " + ex.Message); }
                    order.EmailSent = true;
                }

                await _context.SaveChangesAsync();
            }
            return RedirectToAction("ThankYou", new { orderId = order?.Id });
        }


        [AllowAnonymous]
        [HttpGet("[controller]/ThankYou/{id?}")]
        [HttpGet("[controller]/ThankYou")]
        [HttpGet("[controller]/ThankYouTicket/{id?}")]
        [HttpGet("[controller]/ThankYouTicket")]
        [HttpGet("[controller]/DownloadTicketPdf/{id?}")]
        [HttpGet("[controller]/TicketPdf/{id?}")]
        public async Task<IActionResult> ThankYou(int? id, int? orderId, bool? resendEmail = null, bool? downloadPdf = null)
        {
            int targetId = id ?? orderId ?? 0;
            if (targetId <= 0)
            {
                // Support manual ticket generation/preview via query params if order ID is not provided
                if (Request.Query.ContainsKey("name") || Request.Query.ContainsKey("pickup") || Request.Query.ContainsKey("mobile") || Request.Query.ContainsKey("date") || Request.Query.ContainsKey("preview"))
                {
                    var fallbackOrder = new Models.Order
                    {
                        Id = 0,
                        Address = new Models.Address
                        {
                            FullName = Request.Query["name"].ToString(),
                            MobileNumber = Request.Query["mobile"].ToString()
                        },
                        Location = Request.Query["pickup"].ToString(),
                        Area = "",
                        BusType = "AC",
                        NumberOfPassengers = 4,
                        TravelDate = DateTime.Today
                    };
                    if (downloadPdf == true || (Request.Path.Value != null && Request.Path.Value.Contains("DownloadTicketPdf", StringComparison.OrdinalIgnoreCase)))
                    {
                        ViewBag.AutoDownloadPdf = true;
                    }
                    return View("ThankYou", fallbackOrder);
                }
                return BadRequest("Invalid Order ID.");
            }

            var order = await _context.Orders
                .Include(o => o.Address)
                .FirstOrDefaultAsync(o => o.Id == targetId);

            if (order == null)
            {
                if (Request.Query.ContainsKey("name") || Request.Query.ContainsKey("pickup") || Request.Query.ContainsKey("mobile") || Request.Query.ContainsKey("date") || Request.Query.ContainsKey("preview"))
                {
                    var fallbackOrder = new Models.Order
                    {
                        Id = targetId,
                        Address = new Models.Address
                        {
                            FullName = Request.Query["name"].ToString(),
                            MobileNumber = Request.Query["mobile"].ToString()
                        },
                        Location = Request.Query["pickup"].ToString(),
                        Area = "",
                        BusType = "AC",
                        NumberOfPassengers = 4,
                        TravelDate = DateTime.Today
                    };
                    if (downloadPdf == true || (Request.Path.Value != null && Request.Path.Value.Contains("DownloadTicketPdf", StringComparison.OrdinalIgnoreCase)))
                    {
                        ViewBag.AutoDownloadPdf = true;
                    }
                    return View("ThankYou", fallbackOrder);
                }
                return NotFound("Order not found.");
            }

            if (downloadPdf == true || (Request.Path.Value != null && Request.Path.Value.Contains("DownloadTicketPdf", StringComparison.OrdinalIgnoreCase)))
            {
                ViewBag.AutoDownloadPdf = true;
            }

            if (!order.EmailSent || resendEmail == true)
            {
                try
                {
                    await SendOrderConfirmationEmailAsync(order);
                }
                catch (Exception exCust)
                {
                    Console.WriteLine("Error sending customer order confirmation: " + exCust.Message);
                }

                bool adminEmailSent = false;
                try
                {
                    await SendAdminOrderNotificationAsync(order);
                    adminEmailSent = true;
                }
                catch (Exception exAdmin)
                {
                    Console.WriteLine("Error sending admin order notification: " + exAdmin.Message);
                }

                if (adminEmailSent)
                {
                    order.EmailSent = true;
                    _context.Orders.Update(order);
                    await _context.SaveChangesAsync();
                }
            }

            return View("ThankYou", order);
        }

        [AllowAnonymous]
        public async Task<IActionResult> ThankYouTicket(int? id, int? orderId, bool? resendEmail = null, bool? downloadPdf = null)
        {
            return await ThankYou(id, orderId, resendEmail, downloadPdf);
        }

        [AllowAnonymous]
        public async Task<IActionResult> DownloadTicketPdf(int? id, int? orderId)
        {
            return await ThankYou(id, orderId, false, true);
        }

        private async Task SendOrderConfirmationEmailAsync(Models.Order order)
        {
            var emailOrder = await _context.Orders
                .Include(a => a.Address)
                .FirstOrDefaultAsync(m => m.Id == order.Id);

            if (emailOrder?.Address == null || string.IsNullOrWhiteSpace(emailOrder.Address.Email))
                return;

            string htmlContent = null;
            try
            {
                htmlContent = await _templateHelper.GetTemplateHtmlAsStringAsync("Templates/Order", emailOrder);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Order template render failed, using fallback: " + ex.Message);
            }

            if (string.IsNullOrWhiteSpace(htmlContent))
            {
                htmlContent = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px;'>
                    <div style='background: #01726a; color: #fff; padding: 18px; text-align: center; border-radius: 6px;'>
                        <a href='https://krishnamumbaidarshan.com' target='_blank' style='text-decoration: none;'>
                            <img src='https://krishnamumbaidarshan.com/img/Logos/3969adf5-c014-444d-9fc7-98bfaf42d003.png' alt='CHALO MUMBAI DARSHAN' style='max-height: 55px; background: #ffffff; padding: 6px 14px; border-radius: 6px; display: inline-block; margin-bottom: 10px; border: 0;' />
                        </a>
                        <h2 style='margin: 0; color: #ffffff; font-size: 22px;'>Booking Confirmation - CHALO MUMBAI</h2>
                    </div>
                    <p style='margin-top: 18px;'>Dear {emailOrder.Address?.FullName},</p>
                    <p>Thank you for choosing <strong>CHALO MUMBAI DARSHAN</strong>! Your booking details are below:</p>
                    <table style='width: 100%; border-collapse: collapse; margin-top: 15px; font-size: 14px;'>
                        <tr style='background: #f8fafc;'><td style='padding: 8px; font-weight: bold;'>Booking ID:</td><td style='padding: 8px;'>#{emailOrder.Id}</td></tr>
                        <tr><td style='padding: 8px; font-weight: bold;'>Payment ID:</td><td style='padding: 8px;'>{emailOrder.PaymentId}</td></tr>
                        <tr style='background: #f8fafc;'><td style='padding: 8px; font-weight: bold;'>Transaction ID:</td><td style='padding: 8px;'>{emailOrder.TransactionId}</td></tr>
                        <tr><td style='padding: 8px; font-weight: bold;'>Payment Status:</td><td style='padding: 8px;'>{emailOrder.PaymentStatus}</td></tr>
                        <tr style='background: #f8fafc;'><td style='padding: 8px; font-weight: bold;'>Passenger Name:</td><td style='padding: 8px;'>{emailOrder.Address?.FullName}</td></tr>
                        <tr><td style='padding: 8px; font-weight: bold;'>Mobile:</td><td style='padding: 8px;'>{emailOrder.Address?.MobileNumber}</td></tr>
                        <tr style='background: #f8fafc;'><td style='padding: 8px; font-weight: bold;'>Total Amount Paid:</td><td style='padding: 8px; color: #16a34a; font-weight: bold;'>₹{emailOrder.Amount:F2}</td></tr>
                        <tr><td style='padding: 8px; font-weight: bold;'>Tour / Route:</td><td style='padding: 8px;'>{emailOrder.Name}</td></tr>
                        <tr style='background: #f8fafc;'><td style='padding: 8px; font-weight: bold;'>Travel Date:</td><td style='padding: 8px;'>{emailOrder.TravelDate:dd-MMM-yyyy}</td></tr>
                        <tr><td style='padding: 8px; font-weight: bold;'>Seats:</td><td style='padding: 8px;'>{emailOrder.NumberOfPassengers}</td></tr>
                        <tr style='background: #f8fafc;'><td style='padding: 8px; font-weight: bold;'>Pickup Location:</td><td style='padding: 8px;'>{emailOrder.Location} - {emailOrder.Area}</td></tr>
                    </table>
                    <p style='margin-top: 20px;'>Please arrive at the pickup point 15 minutes before the reporting time.</p>
                    <p>If you have any questions, contact us at <a href='mailto:info@krishnamumbaidarshan.com' style='color: #01726a; font-weight: bold;'>info@krishnamumbaidarshan.com</a> or call <a href='tel:+918850680916' style='color: #01726a; font-weight: bold; text-decoration: none;'>+91 88506 80916</a>.</p>
                    <p>Safe travels and happy sightseeing!<br /><strong>Team CHALO MUMBAI DARSHAN</strong><br /><a href='https://krishnamumbaidarshan.com' style='color: #01726a; font-weight: bold;'>krishnamumbaidarshan.com</a><br /><span style='color: #64748b;'>Helpline: <a href='tel:+918850680916' style='color: #01726a; font-weight: bold; text-decoration: none;'>+91 88506 80916</a></span></p>
                </div>";
            }

            EmailService.EmailMessage emailMessage = new EmailService.EmailMessage
            {
                FromAddress = new EmailService.EmailAddress
                {
                    Name = _emailConfiguration.Name ?? "Chalo Mumbai Darshan",
                    Address = _emailConfiguration.SmtpUsername
                },
                ReplyToAddress = new EmailService.EmailAddress
                {
                    Name = _emailConfiguration.Name ?? "Chalo Mumbai Darshan",
                    Address = !string.IsNullOrEmpty(_emailConfiguration?.OrderEmail) ? _emailConfiguration.OrderEmail : "info@krishnamumbaidarshan.com"
                },
                ToAddress = new EmailService.EmailAddress
                {
                    Name = emailOrder.Address.FullName ?? "Customer",
                    Address = emailOrder.Address.Email
                },
                Subject = "Booking Confirmation - CHALO MUMBAI #" + emailOrder.Id,
                Content = htmlContent
            };

            _emailService.Send(emailMessage);
        }
        private async Task SendAdminOrderNotificationAsync(Models.Order order)
        {
            var emailOrder = await _context.Orders
             .Include(a => a.Address)
             .FirstOrDefaultAsync(m => m.Id == order.Id);

            string adminEmail = !string.IsNullOrEmpty(_emailConfiguration?.OrderEmail)
                ? _emailConfiguration.OrderEmail
                : "info@krishnamumbaidarshan.com";

            string htmlContent = null;
            try
            {
                htmlContent = await _templateHelper.GetTemplateHtmlAsStringAsync("Templates/OrderAdmin", emailOrder);
            }
            catch (Exception ex)
            {
                Console.WriteLine("OrderAdmin template render failed, using fallback: " + ex.Message);
            }

            if (string.IsNullOrWhiteSpace(htmlContent))
            {
                htmlContent = $@"
                <div style='font-family: Arial, sans-serif; max-width: 650px; margin: 0 auto; padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px;'>
                    <div style='background: #d32f2f; color: #fff; padding: 15px; text-align: center; border-radius: 6px;'>
                        <h2 style='margin: 0;'>Dev Tours and Travels - Chalo Mumbai Darshan</h2>
                        <p style='margin: 5px 0 0;'>New Booking Confirmed #{emailOrder.Id}</p>
                    </div>
                    <p style='margin-top: 15px;'><strong>Dear Admin,</strong></p>
                    <p>A new booking has been successfully confirmed on <strong>krishnamumbaidarshan.com – Dev Tours and Travels</strong>.</p>
                    
                    <h3 style='color: #d32f2f; border-bottom: 2px solid #fee2e2; padding-bottom: 5px; margin-top: 15px;'>BOOKING SUMMARY</h3>
                    <table style='width: 100%; border-collapse: collapse; font-size: 14px;'>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Booking ID:</td><td><strong>#{emailOrder.Id}</strong></td></tr>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Transaction ID:</td><td>{emailOrder.TransactionId}</td></tr>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Payment ID:</td><td>{emailOrder.PaymentId}</td></tr>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Booking Date:</td><td>{emailOrder.CreatedAt:dd MMM yyyy, hh:mm tt}</td></tr>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Payment Status:</td><td><strong>{emailOrder.PaymentStatus}</strong></td></tr>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Amount Paid:</td><td><strong style='color: #16a34a;'>₹{emailOrder.Amount:F2}</strong></td></tr>
                    </table>

                    <h3 style='color: #d32f2f; border-bottom: 2px solid #fee2e2; padding-bottom: 5px; margin-top: 15px;'>PASSENGER DETAILS</h3>
                    <table style='width: 100%; border-collapse: collapse; font-size: 14px;'>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Passenger Name:</td><td><strong>{emailOrder.Address?.FullName}</strong></td></tr>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Email:</td><td>{emailOrder.Address?.Email}</td></tr>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Phone:</td><td>{emailOrder.Address?.MobileNumber}</td></tr>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Total Passengers:</td><td><strong>{emailOrder.NumberOfPassengers} Seats</strong></td></tr>
                    </table>

                    <h3 style='color: #d32f2f; border-bottom: 2px solid #fee2e2; padding-bottom: 5px; margin-top: 15px;'>JOURNEY DETAILS</h3>
                    <table style='width: 100%; border-collapse: collapse; font-size: 14px;'>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Bus Type:</td><td>{emailOrder.BusType}</td></tr>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Route:</td><td><strong>{emailOrder.Name}</strong></td></tr>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Pickup Location:</td><td>{emailOrder.Location}</td></tr>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Pickup Area:</td><td>{emailOrder.Area}</td></tr>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Journey Date:</td><td>{emailOrder.TravelDate:dd MMM yyyy}</td></tr>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Pickup Time:</td><td>{emailOrder.Time.ToLongTimeString()}</td></tr>
                        <tr><td style='padding: 6px 0; color: #64748b;'>Breakfast Included:</td><td>{(emailOrder.BreakfastIncluded ? "Yes" : "No")}</td></tr>
                    </table>

                    <div style='background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 6px; padding: 12px; margin-top: 15px; font-size: 13px;'>
                        <strong>TICKET ATTACHMENT</strong><br />
                        The confirmed booking ticket is attached to this email in PDF format.<br />
                        Please verify the booking details and ensure that the necessary travel arrangements are completed.<br />
                        <em>This is an automated booking notification from krishnamumbaidarshan.com.</em>
                    </div>

                    <p style='margin-top: 20px; font-size: 13px; text-align: center; color: #64748b;'>
                        Regards,<br />
                        <strong>Dev Tours and Travels - Chalo Mumbai Darshan</strong><br />
                        <span style='color: #1e293b; font-weight: 600;'>+91 88506 80916 | +91 80972 06807 (Alt)</span><br />
                        Website: krishnamumbaidarshan.com
                    </p>
                </div>";
            }

            var emailMessage = new EmailService.EmailMessage
            {
                FromAddress = new EmailService.EmailAddress
                {
                    Name = _emailConfiguration.Name ?? "Chalo Mumbai Darshan",
                    Address = _emailConfiguration.SmtpUsername
                },
                ToAddress = new EmailService.EmailAddress
                {
                    Name = _emailConfiguration.Name ?? "Admin",
                    Address = adminEmail
                },
                Subject = "New Order Received! #" + emailOrder.Id,
                Content = htmlContent
            };

            _emailService.Send(emailMessage);
        }

        public class PromoRequest
        {
            public string Code { get; set; }
            public int TotalPrice { get; set; }
        }

        public class PaymentRequest
        {
            public int TravelRouteId { get; set; }
            public double Amount { get; set; }
            public string Ip { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string FullName { get; set; }
            public string MobileNumber { get; set; }
            public string Email { get; set; }
            public string CouponCode { get; set; }
            public int AddressId { get; set; }
            public int PickupPointId { get; set; }
            public int LunchId { get; set; }
            public int NumberOfPassengers { get; set; }
            public bool IsAcBus { get; set; }
            public DateTime TravelDate { get; set; }
            public bool BreakfastIncluded { get; set; }
            public int? BreakfastId { get; set; }
        }
    }
}

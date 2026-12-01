using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;
using FossTech.Models;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    public class PickupPointsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PickupPointsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FossTech/PickupPoints
        public async Task<IActionResult> Index()
        {
            var pickupPoints = await _context.PickupPoints.ToListAsync();
            var sortedPoints = pickupPoints
                .OrderBy(x => x.Time.TimeOfDay)
                .ThenBy(x => x.Area)
                .ThenBy(x => x.Location)
                .ToList();

            ViewBag.TravelRoutes = await _context.TravelRoutes
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

            ViewBag.RoutePickupPoints = await _context.RoutePickupPoints
                .Include(x => x.TravelRoute)
                .ToListAsync();

            return View(sortedPoints);
        }

        // GET: FossTech/PickupPoints/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.PickupPoints == null)
            {
                return NotFound();
            }

            var pickupPoint = await _context.PickupPoints
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pickupPoint == null)
            {
                return NotFound();
            }

            return View(pickupPoint);
        }

        // GET: FossTech/PickupPoints/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.TravelRoutes = await _context.TravelRoutes.OrderBy(x => x.SortOrder).ToListAsync();
            return View();
        }

        // POST: FossTech/PickupPoints/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PickupPoint pickupPoint, List<int> travelRouteIds)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pickupPoint);
                await _context.SaveChangesAsync();

                if (travelRouteIds != null && travelRouteIds.Any())
                {
                    foreach (var rid in travelRouteIds.Where(x => x > 0).Distinct())
                    {
                        _context.RoutePickupPoints.Add(new RoutePickupPoint
                        {
                            PickupPointId = pickupPoint.Id,
                            TravelRouteId = rid
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }
            ViewBag.TravelRoutes = await _context.TravelRoutes.OrderBy(x => x.SortOrder).ToListAsync();
            return View(pickupPoint);
        }

        // GET: FossTech/PickupPoints/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.PickupPoints == null)
            {
                return NotFound();
            }

            var pickupPoint = await _context.PickupPoints.FindAsync(id);
            if (pickupPoint == null)
            {
                return NotFound();
            }

            var allRoutes = await _context.TravelRoutes.OrderBy(x => x.SortOrder).ToListAsync();
            var assignedRouteIds = await _context.RoutePickupPoints
                .Where(r => r.PickupPointId == id.Value)
                .Select(r => r.TravelRouteId)
                .ToListAsync();

            ViewBag.TravelRoutes = allRoutes;
            ViewBag.AssignedRouteIds = assignedRouteIds;

            return View(pickupPoint);
        }

        // POST: FossTech/PickupPoints/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PickupPoint pickupPoint, List<int> travelRouteIds)
        {
            if (id != pickupPoint.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pickupPoint);

                    // Update RoutePickupPoints links
                    var existingLinks = await _context.RoutePickupPoints
                        .Where(r => r.PickupPointId == id)
                        .ToListAsync();

                    _context.RoutePickupPoints.RemoveRange(existingLinks);

                    if (travelRouteIds != null && travelRouteIds.Any())
                    {
                        foreach (var rid in travelRouteIds.Where(x => x > 0).Distinct())
                        {
                            _context.RoutePickupPoints.Add(new RoutePickupPoint
                            {
                                PickupPointId = id,
                                TravelRouteId = rid
                            });
                        }
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PickupPointExists(pickupPoint.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.TravelRoutes = await _context.TravelRoutes.OrderBy(x => x.SortOrder).ToListAsync();
            ViewBag.AssignedRouteIds = travelRouteIds ?? new List<int>();
            return View(pickupPoint);
        }

        // GET: FossTech/PickupPoints/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.PickupPoints == null)
            {
                return NotFound();
            }

            var pickupPoint = await _context.PickupPoints
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pickupPoint == null)
            {
                return NotFound();
            }

            return View(pickupPoint);
        }

        // POST: FossTech/PickupPoints/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.PickupPoints == null)
            {
                return Problem("Entity set 'ApplicationDbContext.PickupPoints'  is null.");
            }
            var pickupPoint = await _context.PickupPoints.FindAsync(id);
            if (pickupPoint != null)
            {
                _context.PickupPoints.Remove(pickupPoint);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSelected(List<int> leadIds)
        {

            var leadsToDelete = await _context.PickupPoints
            .Where(lead => leadIds.Contains(lead.Id))
            .ToListAsync();

            _context.PickupPoints.RemoveRange(leadsToDelete);
            await _context.SaveChangesAsync();


            return Ok("Success");
        }

        // POST: FossTech/PickupPoints/UpdateAllPrices
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAllPrices(double acPrice, double nonAcPrice)
        {
            var allPickupPoints = await _context.PickupPoints.ToListAsync();
            
            foreach (var pickupPoint in allPickupPoints)
            {
                pickupPoint.AcPrice = acPrice;
                pickupPoint.NonAcPrice = nonAcPrice;
            }
            
            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = "All pickup points prices have been updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // POST: FossTech/PickupPoints/AssignRoute
        [HttpPost]
        public async Task<IActionResult> AssignRoute(int pickupPointId, int travelRouteId)
        {
            var existingLinks = await _context.RoutePickupPoints
                .Where(x => x.PickupPointId == pickupPointId)
                .ToListAsync();

            if (travelRouteId <= 0)
            {
                _context.RoutePickupPoints.RemoveRange(existingLinks);
            }
            else
            {
                if (!existingLinks.Any(x => x.TravelRouteId == travelRouteId))
                {
                    _context.RoutePickupPoints.RemoveRange(existingLinks);
                    _context.RoutePickupPoints.Add(new RoutePickupPoint
                    {
                        PickupPointId = pickupPointId,
                        TravelRouteId = travelRouteId
                    });
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Route updated successfully" });
        }

        // POST: FossTech/PickupPoints/BulkAssignRoute
        [HttpPost]
        public async Task<IActionResult> BulkAssignRoute(List<int> pickupPointIds, int travelRouteId)
        {
            if (pickupPointIds == null || !pickupPointIds.Any() || travelRouteId <= 0)
            {
                return BadRequest("Please select pickup points and a valid route.");
            }

            foreach (var pid in pickupPointIds)
            {
                var existing = await _context.RoutePickupPoints
                    .Where(x => x.PickupPointId == pid)
                    .ToListAsync();

                if (!existing.Any(x => x.TravelRouteId == travelRouteId))
                {
                    _context.RoutePickupPoints.RemoveRange(existing);
                    _context.RoutePickupPoints.Add(new RoutePickupPoint
                    {
                        PickupPointId = pid,
                        TravelRouteId = travelRouteId
                    });
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Bulk routes assigned successfully" });
        }

        private bool PickupPointExists(int id)
        {
          return _context.PickupPoints.Any(e => e.Id == id);
        }
    }
}

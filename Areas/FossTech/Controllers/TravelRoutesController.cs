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
    public class TravelRoutesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TravelRoutesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FossTech/Routes
        public async Task<IActionResult> Index()
        {
              return View(await _context.TravelRoutes.OrderBy(x => x.SortOrder).Include(x => x.RoutePickupPoints).ToListAsync());
        }

        // GET: FossTech/Routes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.TravelRoutes == null)
            {
                return NotFound();
            }

            var route = await _context.TravelRoutes.Include(x => x.RoutePickupPoints)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (route == null)
            {
                return NotFound();
            }

            return View(route);
        }

        // GET: FossTech/Routes/Create
        public IActionResult Create()
        {
            var pickupPoints = _context.PickupPoints.ToList().OrderBy(x => x.Time.TimeOfDay).ToList();
            ViewData["PickupPoint"] = new MultiSelectList(pickupPoints, "Id", "DisplayText");
            return View();
        }

        // POST: FossTech/Routes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(List<int> pickuppoints, IFormFile image, TravelRoute route)
        {
            if (ModelState.IsValid)
            {
                // Handle image upload
                if (image != null && image.Length > 0)
                {
                    //Set Key Name
                    var imageName = Guid.NewGuid() + Path.GetExtension(image.FileName);

                    if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/routes")))
                    {
                        Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/routes"));
                    }

                    //Get url To Save
                    var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/routes", imageName);

                    await using (var stream = new FileStream(savePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    route.ImagePath = $"/images/routes/{imageName}";
                }

                _context.Add(route);
                await _context.SaveChangesAsync();

                if (pickuppoints != null)
                {
                    pickuppoints?.ForEach(c =>
                    {
                        _context.Add(new RoutePickupPoint()
                        {
                            PickupPointId = c,
                            TravelRouteId = route.Id
                        });
                    });
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }
            var pickupPoints = _context.PickupPoints.ToList().OrderBy(x => x.Time.TimeOfDay).ToList();
            ViewData["PickupPoint"] = new MultiSelectList(pickupPoints, "Id", "DisplayText");
            return View(route);
        }

        // GET: FossTech/Routes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.TravelRoutes == null)
            {
                return NotFound();
            }

            var route = await _context.TravelRoutes.FindAsync(id);
            if (route == null)
            {
                return NotFound();
            }
            var pickupPoints = _context.PickupPoints.ToList().OrderBy(x => x.Time.TimeOfDay).ToList();
            ViewData["PickupPoint"] = new MultiSelectList(pickupPoints, "Id", "DisplayText",
               _context.RoutePickupPoints.Where(a => a.TravelRouteId == id).Select(e => e.PickupPointId).ToArray());
            return View(route);
        }

        // POST: FossTech/Routes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, List<int> pickuppoints, IFormFile image, TravelRoute route)
        {
            if (id != route.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var thisroute = await _context.TravelRoutes.FirstOrDefaultAsync(i => i.Id == route.Id);
                    if (thisroute == null)
                    {
                        return NotFound();
                    }

                    // Handle image upload
                    if (image != null && image.Length > 0)
                    {
                        // Delete old image if exists
                        if (!string.IsNullOrEmpty(thisroute.ImagePath))
                        {
                            var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", thisroute.ImagePath.TrimStart('/'));
                            if (System.IO.File.Exists(oldImagePath))
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                        }

                        //Set Key Name
                        var imageName = Guid.NewGuid() + Path.GetExtension(image.FileName);

                        if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/routes")))
                        {
                            Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/routes"));
                        }

                        //Get url To Save
                        var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/routes", imageName);

                        await using (var stream = new FileStream(savePath, FileMode.Create))
                        {
                            await image.CopyToAsync(stream);
                        }

                        thisroute.ImagePath = $"/images/routes/{imageName}";
                    }
                    else
                    {
                        // Keep existing image path if no new image uploaded
                        thisroute.ImagePath = route.ImagePath;
                    }

                    thisroute.Name = route.Name;
                    thisroute.Status = route.Status;
                    thisroute.SortOrder = route.SortOrder;
                    thisroute.NoofPickupPoint = route.NoofPickupPoint;
                    thisroute.Description = route.Description;
                    thisroute.Rules = route.Rules;
                    thisroute.StartTime = route.StartTime;
                    thisroute.Slug = route.Slug;
                    thisroute.ShortDescription = route.ShortDescription;

                    _context.RoutePickupPoints.RemoveRange(await _context.RoutePickupPoints.Where(e => e.TravelRouteId == route.Id).ToListAsync());

                    pickuppoints?.ForEach(c =>
                    {
                        _context.Add(new RoutePickupPoint()
                        {
                            PickupPointId = c,
                            TravelRouteId = route.Id
                        });
                    });

                    _context.Update(thisroute);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RouteExists(route.Id))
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
            var pickupPoints = _context.PickupPoints.ToList().OrderBy(x => x.Time.TimeOfDay).ToList();
            ViewData["PickupPoint"] = new MultiSelectList(pickupPoints, "Id", "DisplayText",
               _context.RoutePickupPoints.Where(a => a.TravelRouteId == id).Select(e => e.PickupPointId).ToArray());
            return View(route);
        }

        // GET: FossTech/Routes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.TravelRoutes == null)
            {
                return NotFound();
            }

            var route = await _context.TravelRoutes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (route == null)
            {
                return NotFound();
            }

            return View(route);
        }

        // POST: FossTech/Routes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.TravelRoutes == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Routes'  is null.");
            }
            var route = await _context.TravelRoutes.FindAsync(id);
            if (route != null)
            {
                _context.TravelRoutes.Remove(route);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSelected(List<int> leadIds)
        {

            var leadsToDelete = await _context.TravelRoutes
            .Where(lead => leadIds.Contains(lead.Id))
            .ToListAsync();

            _context.TravelRoutes.RemoveRange(leadsToDelete);
            await _context.SaveChangesAsync();


            return Ok("Success");
        }

        private bool RouteExists(int id)
        {
          return _context.TravelRoutes.Any(e => e.Id == id);
        }
    }
}

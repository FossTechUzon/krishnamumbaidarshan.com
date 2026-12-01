using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;
using FossTech.Models;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class CouponsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CouponsController( ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
           return View( await _context.Coupons.ToListAsync());
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewData["Categories"] = new MultiSelectList(_context.Categories, "Id", "Name");

            ViewData["Products"] = new MultiSelectList(_context.Products, "Id", "Name");
            ViewData["TravelRoutes"] = new MultiSelectList(_context.TravelRoutes, "Id", "Name");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Coupon coupon, List<int> travelroutes, List<int> products, List<int> categories)
        {
            if(ModelState.IsValid)
            {
               
                _context.Coupons.Add(coupon);
                await _context.SaveChangesAsync();

                if (travelroutes != null)
                {
                    travelroutes.ForEach(p =>
                    {
                        _context.Add(new CouponTravelRoute
                        {
                            CouponId = coupon.Id,
                            TravelRouteId = p
                        });
                    });
                }
                
                if (products != null)
                {
                    products.ForEach(p =>
                    {
                        _context.Add(new CouponProduct
                        {
                            CouponId = coupon.Id,
                            ProductId = p
                        });
                    });
                }


                if (categories != null)
                {
                    categories.ForEach(c =>
                    {
                        _context.Add(new CouponCategory
                        {
                            CouponId = coupon.Id,
                            CategoryId = c
                        });
                    });
                }

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["Categories"] = new MultiSelectList(_context.Categories, "Id", "Name");

            ViewData["Products"] = new MultiSelectList(_context.Products, "Id", "Name");

            ViewData["TravelRoutes"] = new MultiSelectList(_context.TravelRoutes, "Id", "Name");
            return View(coupon);
        }

        // GET: Admin/Contacts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            
            var coupon = await _context.Coupons.FindAsync(id);
            if (coupon == null)
            {
                return NotFound();
            }

            ViewData["Categories"] = new MultiSelectList(_context.Categories, "Id", "Name",
               _context.CouponCategories.Where(a => a.CouponId == id).Select(e => e.CategoryId).ToArray());


            ViewData["Products"] = new MultiSelectList(_context.Products, "Id", "Name",
           _context.CouponProducts.Where(a => a.CouponId == id).Select(e => e.ProductId).ToArray());

            ViewData["TravelRoutes"] = new MultiSelectList(_context.TravelRoutes, "Id", "Name", _context.CouponTravelRoutes.Where(a => a.CouponId == id).Select(e => e.TravelRouteId).ToArray());

            return View(coupon);
        }

        // POST: Admin/Contacts/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Coupon coupon, List<int> travelroutes, List<int> products, List<int> categories)
        {
            if (id != coupon.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(coupon);
                    await _context.SaveChangesAsync();

                    _context.RemoveRange(await _context.CouponTravelRoutes.Where(x => x.CouponId == id).ToListAsync());

                    if (travelroutes != null)
                    {
                       travelroutes.ForEach(p =>
                        {
                            _context.Add(new CouponTravelRoute
                            {
                                CouponId = coupon.Id,
                                TravelRouteId = p
                            });
                        });
                    }

                    _context.RemoveRange(await _context.CouponProducts.Where(x => x.CouponId == id).ToListAsync());

                    if (products != null)
                    {
                        products.ForEach(p =>
                        {
                            _context.Add(new CouponProduct
                            {
                                CouponId = coupon.Id,
                                ProductId = p
                            });
                        });
                    }
                    
                    _context.RemoveRange(await _context.CouponCategories.Where(x => x.CouponId == id).ToListAsync());

                    if (categories != null)
                    {
                        categories.ForEach(c =>
                        {
                            _context.Add(new CouponCategory
                            {
                                CouponId = coupon.Id,
                                CategoryId = c
                            });
                        });
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await CouponExists(coupon.Id))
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

            ViewData["Categories"] = new MultiSelectList(_context.Categories, "Id", "Name",
               _context.CouponCategories.Where(a => a.CouponId == id).Select(e => e.CategoryId).ToArray());

            ViewData["Products"] = new MultiSelectList(_context.Products, "Id", "Name",
           _context.CouponProducts.Where(a => a.CouponId == id).Select(e => e.ProductId).ToArray());

            ViewData["TravelRoutes"] = new MultiSelectList(_context.TravelRoutes, "Id", "Name", _context.CouponTravelRoutes.Where(a => a.CouponId == id).Select(e => e.TravelRouteId).ToArray());


            return View(coupon);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var coupon = await _context.Coupons.OrderBy(x => x.Id)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (coupon == null)
            {
                return NotFound();
            }

            return View(coupon);
        }

        // POST: Admin/Contacts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var coupon = await _context.Coupons.FindAsync(id);
            _context.Coupons.Remove(coupon);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        private async Task<bool> CouponExists(int id)
        {
            return await _context.Coupons.AnyAsync(e => e.Id == id);
        }

    }
}
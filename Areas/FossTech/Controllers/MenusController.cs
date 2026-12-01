using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;
using FossTech.Models.Menu;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class MenusController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MenusController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Menus
        public async Task<IActionResult> Index()
        {
            return View(await _context.Menus.OrderBy(a => a.Order).ToListAsync());
        }

        // GET: Admin/Menus/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var menu = await _context.Menus
                .Include(a => a.MenuProducts)
                .ThenInclude(p => p.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (menu == null)
            {
                return NotFound();
            }

            return View(menu);
        }

        // GET: Admin/Menus/Create
        public IActionResult Create()
        {
            ViewData["Categories"] = new SelectList(_context.Categories, "Id", "Name");
            ViewData["SubCategories"] = new SelectList(_context.SubCategories, "Id", "Name");
            ViewData["Products"] = new SelectList(_context.Products, "Id", "Name");
            ViewData["Services"] = new SelectList(_context.Services, "Id", "Name");
            ViewData["TravelRoutes"] = new SelectList(_context.TravelRoutes, "Id", "Name");

            return View();
        }

        // POST: Admin/Menus/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(List<int> travelroutes, List<int> products, List<int> services, List<int> categories, List<int> subCategories, Menu menu)
        {
            if (ModelState.IsValid)
            {
                _context.Add(menu);
                await _context.SaveChangesAsync();

                if (travelroutes != null)
                {
                    foreach (var route in travelroutes)
                    {
                        await _context.AddAsync(entity: new MenuTravelRoute
                        {
                            TravelRouteId = route,
                            MenuId = menu.Id
                        });
                    }
                }

                if (products != null)
                {
                    foreach (var product in products)
                    {
                        await _context.AddAsync(entity: new MenuProduct
                        {
                            ProductId = product,
                            MenuId = menu.Id
                        });
                    }
                }

                if (services != null)
                {
                    foreach (var service in services)
                    {
                        await _context.AddAsync(entity: new MenuService
                        {
                            ServiceId = service,
                            MenuId = menu.Id
                        });
                    }
                }

                if (categories != null)
                {
                    foreach (var category in categories)
                    {
                        await _context.AddAsync(new MenuCategory()
                        {
                            CategoryId = category,
                            MenuId = menu.Id
                        });
                    }
                }

                if (subCategories != null)
                {
                    foreach (var subCategory in subCategories)
                    {
                        await _context.AddAsync(new MenuSubCategory()
                        {
                            SubCategoryId = subCategory,
                            MenuId = menu.Id
                        });
                    }
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["Categories"] = new SelectList(_context.Categories, "Id", "Name");
            
            ViewData["SubCategories"] = new SelectList(_context.SubCategories, "Id", "Name");

            ViewData["Products"] = new SelectList(_context.Products, "Id", "Name");

            ViewData["Services"] = new SelectList(_context.Services, "Id", "Name");

            ViewData["TravelRoutes"] = new SelectList(_context.TravelRoutes, "Id", "Name");

            return View(menu);
        }

        // GET: Admin/Menus/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var menu = await _context.Menus.FindAsync(id);
            if (menu == null)
            {
                return NotFound();
            }
            ViewData["Categories"] = new MultiSelectList(_context.Categories, "Id", "Name",
                _context.MenuCategories.Where(a => a.MenuId == id).Select(e => e.CategoryId).ToArray());

            
            ViewData["SubCategories"] = new MultiSelectList(_context.SubCategories, "Id", "Name",
                _context.MenuSubCategories.Where(a => a.MenuId == id).Select(e => e.SubCategoryId).ToArray());


            ViewData["Products"] = new MultiSelectList(_context.Products, "Id", "Name",
            _context.MenuProducts.Where(a => a.MenuId == id).Select(e => e.ProductId).ToArray());


            ViewData["Services"] = new MultiSelectList(_context.Services, "Id", "Name",
            _context.MenuServices.Where(a => a.MenuId == id).Select(e => e.ServiceId).ToArray());

            ViewData["TravelRoutes"] = new MultiSelectList(_context.TravelRoutes, "Id", "Name", _context.MenuTravelRoutes.Where(a => a.MenuId == id).Select(e => e.TravelRouteId).ToArray());

            return View(menu);
        }

        // POST: Admin/Menus/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, List<int> travelroutes, List<int> products, List<int> services, List<int> categories, List<int> subCategories, Menu menu)
        {
            if (id != menu.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(menu);

                    _context.MenuTravelRoutes.RemoveRange(await _context.MenuTravelRoutes.Where(e => e.MenuId == menu.Id).ToListAsync());

                    travelroutes?.ForEach(p =>
                    {
                        _context.Add(new MenuTravelRoute()
                        {
                            TravelRouteId = p,
                            MenuId = menu.Id
                        });
                    });

                    _context.MenuProducts.RemoveRange(await _context.MenuProducts.Where(e => e.MenuId == menu.Id).ToListAsync());

                    products?.ForEach(p =>
                    {
                        _context.Add(new MenuProduct()
                        {
                            ProductId = p,
                            MenuId = menu.Id
                        });
                    });

                    _context.MenuServices.RemoveRange(await _context.MenuServices.Where(e => e.MenuId == menu.Id).ToListAsync());

                    services?.ForEach(p =>
                    {
                        _context.Add(new MenuService()
                        {
                            ServiceId = p,
                            MenuId = menu.Id
                        });
                    });

                    _context.MenuCategories.RemoveRange(await _context.MenuCategories.Where(e => e.MenuId == menu.Id).ToListAsync());

                    categories?.ForEach(c =>
                    {
                        _context.Add(new MenuCategory()
                        {
                            CategoryId = c,
                            MenuId = menu.Id
                        });
                    });

                    _context.MenuSubCategories.RemoveRange(await _context.MenuSubCategories.Where(e => e.MenuId == menu.Id).ToListAsync());

                    subCategories?.ForEach(c =>
                    {
                        _context.Add(new MenuSubCategory()
                        {
                            SubCategoryId = c,
                            MenuId = menu.Id
                        });
                    });


                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MenuExists(menu.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
                //_context.MenuProducts.Where(a => a.MenuId == id).Select(a => a.ProductId).ToList()
            }

            ViewData["Categories"] = new MultiSelectList(_context.Categories, "Id", "Name",
                _context.MenuCategories.Where(a => a.MenuId == id).Select(e => e.CategoryId).ToArray());
            
            ViewData["SubCategories"] = new MultiSelectList(_context.SubCategories, "Id", "Name",
                _context.MenuSubCategories.Where(a => a.MenuId == id).Select(e => e.SubCategoryId).ToArray());

            ViewData["Products"] = new MultiSelectList(_context.Products, "Id", "Name",
                _context.MenuProducts.Where(a => a.MenuId == id).Select(e => e.ProductId).ToArray());

            ViewData["Services"] = new MultiSelectList(_context.Services, "Id", "Name",
                _context.MenuServices.Where(a => a.MenuId == id).Select(e => e.ServiceId).ToArray());

            ViewData["TravelRoutes"] = new MultiSelectList(_context.TravelRoutes, "Id", "Name", _context.MenuTravelRoutes.Where(a => a.MenuId == id).Select(e => e.TravelRouteId).ToArray());

            return View(menu);
        }

        // GET: Admin/Menus/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var menu = await _context.Menus
                .FirstOrDefaultAsync(m => m.Id == id);
            if (menu == null)
            {
                return NotFound();
            }

            return View(menu);
        }

        // POST: Admin/Menus/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var menu = await _context.Menus.FindAsync(id);
            _context.Menus.Remove(menu);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ResetMenu()
        {
            var menus = await _context.Menus.ToListAsync();

            _context.RemoveRange(menus);

            await _context.SaveChangesAsync();

            await _context.AddRangeAsync(new List<Menu>
            {
                new Menu
                {
                    Name = "Home",
                    Url = "/",
                    Type = "interLink",
                    Order = 1
                },
                new Menu
                {
                    Name = "About us",
                    Url = "/AboutUs",
                    Type = "interLink",
                    Order = 2
                },
                new Menu
                {
                    Name = "Services",
                    Url = "/Services",
                    Type = "interLink",
                    Order = 3
                },
                new Menu
                {
                    Name = "Latest Updates",
                    Url = "/blog",
                    Type = "interLink",
                    Order = 4
                },
                new Menu
                {
                    Name = "Portfolio",
                    Url = "/Gallery",
                    Type = "interLink",
                    Order = 5
                },
                new Menu
                {
                    Name = "Contact us",
                    Url = "/Home/Contact",
                    Type = "interLink",
                    Order = 7
                }
            });

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool MenuExists(int id)
        {
            return _context.Menus.Any(e => e.Id == id);
        }
    }
}

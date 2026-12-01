using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FossTech.Data;
using FossTech.Models;
using FossTech.Models.Menu;
using FossTech.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FossTech.ViewComponents
{
    [ViewComponent(Name = "Navigation")]
    public class Navigation :ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public Navigation(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var logo = await _context.Logos.AnyAsync()
                ? await _context.Logos.FirstOrDefaultAsync()
                : new Logo();


            var businessProfile = await _context.BusinessProfile.AnyAsync()
                ? await _context.BusinessProfile.FirstOrDefaultAsync()
                : new BusinessProfile();


            List<Page> page = await _context.Pages.OrderBy(o => o.Order).ToListAsync();
            var categories = await _context.Categories.ToListAsync();
            var travroute = await _context.TravelRoutes.OrderBy(x => x.SortOrder).ToListAsync();

            //var services = await _context.Services.OrderBy(x => x.SortOrder)
            //    .Where(x => x.Status)
            //    .ToListAsync();

            var courses = await _context.Courses.OrderBy(x => x.Order)
                //.Where(x => x.Status)
                .ToListAsync();



            List<Menu> menus = await _context.Menus
                .Where(x => x.ShowInHeader)
                .Include(m => m.MenuProducts)
                .ThenInclude(p => p.Product)
                .Include(c => c.MenuCategories)
                .ThenInclude(c => c.Category)
                .Include(x => x.MenuServices)
                .ThenInclude(x => x.Service)
                .Include(c => c.MenuTravelRoutes)
                .ThenInclude(c => c.TravelRoute)
                .OrderBy(o => o.Order).ToListAsync();

            NavViewModel model = new NavViewModel
            {
                Courses = courses,
                Menus = menus,
                Logo = logo,
                More = page,
                Categories = categories,
                BusinessProfile = businessProfile,
                TravelRoutes = travroute,
               
            };

            return View("Index", model);
        }
    }
}

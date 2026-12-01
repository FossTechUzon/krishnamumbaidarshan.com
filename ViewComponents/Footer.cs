using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FossTech.Data;
using FossTech.Models;
using FossTech.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FossTech.ViewComponents
{
    [ViewComponent(Name = "Footer")]
    public class Footer : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public Footer(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var businessProfile = new Models.BusinessProfile();
            var logo = new Logo();
            var aboutUs = new AboutUs();

            if (await _context.BusinessProfile.AnyAsync())
            {
                businessProfile = await _context.BusinessProfile.FirstOrDefaultAsync();
            }

            if (await _context.Logos.AnyAsync())
            {
                logo = await _context.Logos.FirstOrDefaultAsync();
            }

            if (await _context.AboutUs.AnyAsync())
            {
                aboutUs = await _context.AboutUs.FirstOrDefaultAsync();
            }
            var travroute = await _context.TravelRoutes.OrderBy(x => x.SortOrder).ToListAsync();
            var menus = await _context.Menus
                .Where(x => x.ShowInFooter)
                .Include(m => m.MenuProducts)
                .ThenInclude(p => p.Product)
                .Include(c => c.MenuCategories)
                .ThenInclude(c => c.Category)
                .Include(c => c.MenuTravelRoutes)
                .ThenInclude(c => c.TravelRoute)
                .OrderBy(o => o.Order)
                .ToListAsync();

            NavViewModel model = new NavViewModel
            {
                BusinessProfile = businessProfile,
                Logo = logo,
                AboutUs = aboutUs,
                Pages = await _context.Pages.OrderBy(x => x.Order).ToListAsync(),
                ExternalLinks = await _context.ExternalLinks.OrderBy(x => x.SortOrder).ToListAsync(),
                Categories = await _context.Categories.ToListAsync(),
                ShowFooter = menus,
                MulAdd = await _context.MultipleAddresses?.OrderBy(x => x.SortOrder).ToListAsync(),
                TravelRoutes = travroute,
                Places = await _context.Places
                    .Where(p => !(p.Name != null && p.Name.Contains("Nehru") && p.Name.Contains("Science"))
                             && !(p.Slug != null && p.Slug.Contains("nehru") && p.Slug.Contains("science")))
                    .OrderBy(x=>x.SortOrder).ToListAsync(),
                Contact = await _context.Contacts.FirstOrDefaultAsync(),
            };

            return View("Index", model);
        }
    }
}
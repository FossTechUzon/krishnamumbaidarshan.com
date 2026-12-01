using System.Linq;
using System.Threading.Tasks;
using FossTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FossTech.Models;
using System.Collections.Generic;
using System;

namespace FossTech.ViewComponents
{
    [ViewComponent(Name = "TopBar")]
    public class TopBar : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public TopBar(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            BusinessProfile businessProfile = new BusinessProfile();
           
            if(_context.BusinessProfile.Any())
            {
                businessProfile = await _context.BusinessProfile.FirstOrDefaultAsync();
            }

            var categories = await _context.Categories.ToListAsync();

            var model = new TopBarViewModel
            {
                BusinessProfile = businessProfile,
                Categories = categories
            };

            return View("Index", model);
        }
    }

    public class TopBarViewModel
    {
        public BusinessProfile BusinessProfile { get; set; }

        public List<Models.Category> Categories { get; set; }

    }
}
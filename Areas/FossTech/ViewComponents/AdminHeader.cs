using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FossTech.Areas.FossTech.ViewModels;
using FossTech.Data;

namespace FossTech.Areas.FossTech.ViewComponents
{
    [ViewComponent(Name = "AdminHeader")]
    public class AdminHeader : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public AdminHeader(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            
            var logo = await _context.Logos.OrderBy(x => x.Id).FirstOrDefaultAsync();
            var bussinessProfile = await _context.BusinessProfile.OrderBy(x => x.Id).FirstOrDefaultAsync();

            var model = new HeaderViewModel
            {
                Logo = logo,
                BusinessProfile = bussinessProfile
            }; 

            return View("Index", model);
        }
    }
}
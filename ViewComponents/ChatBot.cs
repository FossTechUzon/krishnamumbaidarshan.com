using System.Linq;
using System.Threading.Tasks;
using FossTech.Data;
using FossTech.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FossTech.ViewComponents
{
    [ViewComponent(Name = "ChatBot")]
    public class ChatBot: ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public ChatBot(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var businessProfile = new Models.BusinessProfile();
            if (_context.BusinessProfile.Any())
            {
                 businessProfile = await _context.BusinessProfile.FirstOrDefaultAsync();
            }
           

            NavViewModel model = new NavViewModel
            {



                BusinessProfile = businessProfile,


            };

            return View("Index", model);
        }
    }
}

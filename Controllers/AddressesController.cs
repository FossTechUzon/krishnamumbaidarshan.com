using FossTech.Data;
using FossTech.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;

namespace FossTech.Controllers
{
    public class AddressesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AddressesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var add= await _context.Addresses.ToListAsync();
            return View(add);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var add = await _context.Addresses
                .FirstOrDefaultAsync(m => m.Id == id);
            if (add == null)
            {
                return NotFound();
            }

            return View(add);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var add = await _context.Addresses.FindAsync(id);
            if (add == null)
            {
                return NotFound();
            }
            _context.Addresses.Remove(add);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index)).WithSuccess("Address has been deleted", null);
        }

    }
}

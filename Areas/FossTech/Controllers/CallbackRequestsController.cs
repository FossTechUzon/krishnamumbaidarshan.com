using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FossTech.Data;
using FossTech.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    public class CallbackRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CallbackRequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FossTech/CallbackRequests
        public async Task<IActionResult> Index()
        {
            var requests = await _context.CallbackRequests
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
            return View(requests);
        }

        // GET: FossTech/CallbackRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var request = await _context.CallbackRequests.FirstOrDefaultAsync(m => m.Id == id);
            if (request == null) return NotFound();

            return View(request);
        }

        // POST: FossTech/CallbackRequests/MarkContacted/5
        [HttpPost]
        public async Task<IActionResult> MarkContacted(int id)
        {
            var request = await _context.CallbackRequests.FindAsync(id);
            if (request == null) return NotFound();

            request.IsContacted = !request.IsContacted;
            _context.Update(request);
            await _context.SaveChangesAsync();

            return Ok(new { isContacted = request.IsContacted });
        }

        // GET: FossTech/CallbackRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var request = await _context.CallbackRequests.FirstOrDefaultAsync(m => m.Id == id);
            if (request == null) return NotFound();

            return View(request);
        }

        // POST: FossTech/CallbackRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var request = await _context.CallbackRequests.FindAsync(id);
            if (request != null)
            {
                _context.CallbackRequests.Remove(request);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: FossTech/CallbackRequests/DeleteSelected
        [HttpPost]
        public async Task<IActionResult> DeleteSelected(List<int> leadIds)
        {
            var toDelete = await _context.CallbackRequests
                .Where(x => leadIds.Contains(x.Id))
                .ToListAsync();

            _context.CallbackRequests.RemoveRange(toDelete);
            await _context.SaveChangesAsync();

            return Ok("Success");
        }

        private bool CallbackRequestExists(int id)
        {
            return _context.CallbackRequests.Any(e => e.Id == id);
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;
using FossTech.Models.ProductModels;

namespace FossTech.Areas.FossTech.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OptionValuesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OptionValuesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/OptionValues
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OptionValue>>> GetOptionValues()
        {
            return await _context.OptionValues.ToListAsync();
        }

        // GET: api/OptionValues/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OptionValue>> GetProductOptionValue(int id)
        {
            var productOptionValue = await _context.OptionValues.FindAsync(id);

            if (productOptionValue == null)
            {
                return NotFound();
            }

            return productOptionValue;
        }

        // PUT: api/OptionValues/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProductOptionValue(int id, OptionValue productOptionValue)
        {
            if (id != productOptionValue.Id)
            {
                return BadRequest();
            }

            _context.Entry(productOptionValue).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductOptionValueExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/OptionValues
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<OptionValue>> PostProductOptionValue(OptionValue productOptionValue)
        {
            _context.OptionValues.Add(productOptionValue);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProductOptionValue", new { id = productOptionValue.Id }, productOptionValue);
        }

        // DELETE: api/OptionValues/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductOptionValue(int id)
        {
            var productOptionValue = await _context.OptionValues.FindAsync(id);
            if (productOptionValue == null)
            {
                return NotFound();
            }
            var variants = await _context.VariantOptions.Where(x => x.OptionValueId == productOptionValue.Id).Select(x => x.Variant).ToListAsync();
            _context.RemoveRange(variants);

            await _context.SaveChangesAsync();

            _context.OptionValues.Remove(productOptionValue);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductOptionValueExists(int id)
        {
            return _context.OptionValues.Any(e => e.Id == id);
        }
    }
}

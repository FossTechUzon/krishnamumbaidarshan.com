using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using FossTech.Areas.FossTech.ViewModels.Product;
using FossTech.Data;
using FossTech.Models;
using FossTech.Models.ProductModels;

namespace FossTech.Areas.FossTech.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class Products1Controller : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public Products1Controller(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Products1
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _context.Products.AsNoTracking().ToListAsync();
        }

        // GET: api/Products1/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(x => x.Variants)
                .ThenInclude(x => x.VariantOptions.OrderBy(x => x.OptionId))
                .ThenInclude(x => x.Option)
                .ThenInclude(x => x.Values)
                .Include(x => x.Variants)
                .ThenInclude(x => x.VariantOptions)
                .ThenInclude(x => x.OptionValue)
                .Include(x => x.Options)
                .ThenInclude(x => x.Values)
                .AsNoTracking()
                //.AsSplitQuery()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return product;
        }

        [HttpGet("{Action}/{Id}")]
        public async Task<ActionResult<Product>> GetProductOptions(int id)
        {
            var product = await _context.Products
                .Include(x => x.Options)
                .ThenInclude(x => x.Values)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return product;
        }



        // PUT: api/Products1/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduct(int id, ProductViewModel product)
        {
            if (id != product.Id)
            {
                return BadRequest();
            }

            var productUpdate = await _context.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == product.Id);
            if (productUpdate == null)
            {
                return NotFound();
            }

            productUpdate.Name = product.Name;
            //productUpdate.Slug = product.Slug;
            //productUpdate.Description = product.Description;
            //productUpdate.ShortDescription = product.ShortDescription;
            //productUpdate.BasePrice = product.BasePrice;
            //productUpdate.DiscountAmount = product.DiscountAmount;
            //productUpdate.ProductTags = product.ProductTags;
            //productUpdate.Status = product.Status;
            //productUpdate.FreeShipping = product.FreeShipping;
            productUpdate.HasOptions = product.HasOptions;

            _context.Update(productUpdate);
            await _context.SaveChangesAsync();

            foreach (var option in product.Options)
            {
                if (option.Id == 0)
                {
                    if (!string.IsNullOrEmpty(option.Name))
                    {
                        var productoption = new Option
                        {
                            Name = option.Name,
                            ProductId = productUpdate.Id
                        };
                        _context.Add(productoption);
                        await _context.SaveChangesAsync();
                        foreach (var item in option?.Values)
                        {
                            if (item.Id == 0)
                            {
                                _context.Add(new OptionValue
                                {
                                    OptionId = productoption.Id,
                                    Text = item.Text
                                });
                            }
                            else
                            {
                                _context.Update(item);
                            }
                        }
                        await _context.SaveChangesAsync();
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(option.Name))
                    {
                        _context.Update(option);
                        await _context.SaveChangesAsync();
                        foreach (var item in option?.Values)
                        {
                            if (item.Id == 0)
                            {
                                _context.Add(new OptionValue
                                {
                                    OptionId = option.Id,
                                    Text = item.Text
                                });
                            }
                            else
                            {
                                _context.Update(item);
                            }
                        }
                    }
                    await _context.SaveChangesAsync();

                }

            }
            await _context.SaveChangesAsync();

           


            _context.ProductCategories.RemoveRange(await _context.ProductCategories.Where(x => x.ProductId == product.Id)
                .ToListAsync());
            if (product.Categories.Any())
            {
                product.Categories?.ForEach(c =>
                {
                    _context.Add(new ProductCategory()
                    {
                        CategoryId = c,
                        ProductId = productUpdate.Id
                    });
                });
                await _context.SaveChangesAsync();
            }

            _context.ProductSubCategories.RemoveRange(await _context.ProductSubCategories.Where(x => x.ProductId == product.Id)
                .ToListAsync());
            if (product.SubCategories.Any())
            {
                product.SubCategories?.ForEach(c =>
                {
                    _context.Add(new ProductSubCategory()
                    {
                        SubCategoryId = c,
                        ProductId = productUpdate.Id
                    });
                });
                await _context.SaveChangesAsync();
            }

            try
            {
                await _context.SaveChangesAsync();


            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return Ok(productUpdate);
        }

        // POST: api/Products1
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct(ProductViewModel product)
        {
            var productAdd = new Product()
            {
                Name = product.Name,
                Slug = product.Slug,
                ShortDescription = product.ShortDescription,
                Description = product.Description,
                BasePrice = product.BasePrice,
                DiscountAmount = product.DiscountAmount,
                ProductTags = product.ProductTags,
                FreeShipping = product.FreeShipping,
                Status = product.Status
            };
           _context.Products.Add(productAdd);
           
            await _context.SaveChangesAsync();

            if (product.Categories.Any())
            {
                product.Categories?.ForEach(c =>
                {
                    _context.Add(new ProductCategory()
                    {
                        CategoryId = c,
                        ProductId = productAdd.Id
                    });
                });
                await _context.SaveChangesAsync();
            }

            if (product.SubCategories.Any())
            {
                product.SubCategories?.ForEach(c =>
                {
                    _context.Add(new ProductSubCategory()
                    {
                        SubCategoryId = c,
                        ProductId = productAdd.Id
                    });
                });
                await _context.SaveChangesAsync();
            }
  
            return CreatedAtAction("GetProduct", new { id = productAdd.Id }, productAdd);
        }

        // DELETE: api/Products1/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}

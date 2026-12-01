using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using FossTech.Data;
using FossTech.Extensions;
using FossTech.Models;
using FossTech.Models.ProductModels;
using X.PagedList;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(ApplicationDbContext context, ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Admin/Products
        public async Task<IActionResult> Index(string category, string subCategory, string query, int minPrice, int maxPrice, int pageindex = 1, int PageSize = 600, string orderby = null)
        {
            //var products = await _context.Products.ToListAsync();

            //foreach (var product in products)
            //{
            //    _logger.LogError(product.Name);
            //    product.Slug = UrlHelper.GetFriendlyTitle(product.Name);

            //    _context.Update(product);
            //    if (product.CategoryId != null)
            //    {
            //        _context.Add(new ProductCategory
            //        {
            //            CategoryId = (int)product.CategoryId,
            //            ProductId = product.Id
            //        });
            //    }
            //    if (product.SubCategoryId != null)
            //    {
            //        _context.Add(new ProductSubCategory
            //        {
            //            SubCategoryId = (int)product.SubCategoryId,
            //            ProductId = product.Id
            //        });
            //    }
            //}
            //await _context.SaveChangesAsync();

            var products = await _context.Products
                .AsNoTracking()
                //.Include(x => x.ProductCategories)
                //.ThenInclude(x => x.Category)
                //.Include(x => x.ProductSubCategories)
                //.ThenInclude(x => x.SubCategory)
                .ToListAsync()
                //pageNumber: pageindex, pageSize: PageSize
                //.Include(x => x.Variants)
                //.ThenInclude(x => x.VariantOptions.OrderBy(x => x.OptionId))
                //.Include(x => x.Options)
                //.ThenInclude(x => x.Values)
                ;

            return View(products);
        }

        // GET: Admin/Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                //.Include(p => p.Category)
                //.Include(p => p.SubCategory)
                .Include(i => i.Images)
                .Include(c => c.ProductCategories)
                .ThenInclude(c => c.Category)
                .Include(sc => sc.ProductSubCategories)
                .ThenInclude(sc => sc.SubCategory)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Admin/Products/Create
        public IActionResult Create()
        {
            ViewData["Categories"] = new MultiSelectList(_context.Categories, "Id", "Name");
            ViewData["SubCategories"] = new MultiSelectList(_context.SubCategories, "Id", "Name");
           
            return View();
        }
        public IActionResult Create1()
        {
            ViewData["Categories"] = new MultiSelectList(_context.Categories, "Id", "Name");
            ViewData["SubCategories"] = new MultiSelectList(_context.SubCategories, "Id", "Name");
          
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormFile mainImage, List<IFormFile> images, Product product, List<int> categories, List<int> subCategories, List<int> productVariants)
        {
            if (ModelState.IsValid)
            {
                if (mainImage == null)
                {
                    ModelState.AddModelError("Image", "Product Image is required.");
                    return View(product);
                }
                if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/products")))
                {
                    Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(),
                        "wwwroot/img/products"));
                }
                var mainImageName = Guid.NewGuid() + Path.GetExtension(mainImage.FileName);

                //Get url To Save
                var mainImageSavePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/products", mainImageName);

                await using (var stream = new FileStream(mainImageSavePath, FileMode.Create))
                {
                    await mainImage.CopyToAsync(stream);
                }

                product.Image = $"/img/products/{mainImageName}";
                _context.Add(product);
                await _context.SaveChangesAsync();

                if (categories != null)
                {
                    categories?.ForEach(c =>
                    {
                        _context.Add(new ProductCategory()
                        {
                            CategoryId = c,
                            ProductId = product.Id
                        });
                    });
                    await _context.SaveChangesAsync();
                }

                if (subCategories != null)
                {
                    subCategories?.ForEach(c =>
                    {
                        _context.Add(new ProductSubCategory()
                        {
                            SubCategoryId = c,
                            ProductId = product.Id
                        });
                    });
                    await _context.SaveChangesAsync();
                }
                

                if (images != null)
                {
                    if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/products")))
                    {
                        Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(),
                            "wwwroot/img/products"));
                    }

                    foreach (IFormFile item in images)
                    {
                        //Set Key Name
                        var imageName = Guid.NewGuid() + Path.GetExtension(item.FileName);

                        //Get url To Save
                        var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/products", imageName);

                        await using (var stream = new FileStream(savePath, FileMode.Create))
                        {
                            await item.CopyToAsync(stream);
                        }

                        var image = new ProductImage()
                        {
                            ProductId = product.Id,
                            Img = $"/img/products/{imageName}"
                        };

                        _context.Add(image);
                    }
        
                    await _context.SaveChangesAsync();
                }

              
                return RedirectToAction(nameof(Index));
            }
            ViewData["Categories"] = new MultiSelectList(_context.Categories, "Id", "Name");

            ViewData["SubCategories"] = new MultiSelectList(_context.SubCategories, "Id", "Name");
            return View(product);
        }

        public async Task<IActionResult> Edit1(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.Include(p => p.Images).FirstOrDefaultAsync(i => i.Id == id);
            if (product == null)
            {
                return NotFound();
            }
           
            return View(product);
        }

        // GET: Admin/Products/Edit/5
            public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.Include(p => p.Images ).FirstOrDefaultAsync(i => i.Id == id);
            if (product == null)
            {
                return NotFound();
            }
         
            ViewData["Categories"] = new MultiSelectList(_context.Categories, "Id", "Name",
               _context.ProductCategories.Where(a => a.ProductId == id).Select(e => e.CategoryId).ToArray());

            ViewData["SubCategories"] = new MultiSelectList(_context.SubCategories, "Id", "Name",
               _context.ProductSubCategories.Where(a => a.ProductId == id).Select(e => e.SubCategoryId).ToArray());

            if (product.EnableTaxes)
            {
                ViewData["Taxes"] = new MultiSelectList(_context.Taxes, "Id", "Name",
              _context.ProductTaxes.Where(a => a.ProductId == id).Select(e => e.TaxId).ToArray());
            }           

            return View(product);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormFile mainImage, List<IFormFile> images, List<int> Taxes, List<int> categories, List<int> subCategories, List<int> productVariants, Product product)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var thisProduct = await _context.Products.FirstOrDefaultAsync(i => i.Id == product.Id);
                    if (thisProduct == null)
                    {
                        return NotFound();
                    }

                    if (mainImage != null)
                    {
                        var mainImageName = Guid.NewGuid() + Path.GetExtension(mainImage.FileName);

                        //Get url To Save
                        var mainImageSavePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/products", mainImageName);

                        await using (var stream = new FileStream(mainImageSavePath, FileMode.Create))
                        {
                            await mainImage.CopyToAsync(stream);
                        }

                        thisProduct.Image = $"/img/products/{mainImageName}";
                    }

                    if (images != null)
                    {
                        if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/products")))
                        {
                            Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(),
                                "wwwroot/img/products"));
                        }

                        foreach (IFormFile item in images)
                        {
                            //Set Key Name
                            var imageName = Guid.NewGuid() + Path.GetExtension(item.FileName);

                            //Get url To Save
                            var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/products", imageName);

                            await using (var stream = new FileStream(savePath, FileMode.Create))
                            {
                                await item.CopyToAsync(stream);
                            }

                            var image = new ProductImage()
                            {
                                ProductId = product.Id,
                                Img = $"/img/products/{imageName}"
                            };

                            _context.Add(image);
                        }
                    }

                    thisProduct.Name = product.Name;
                    thisProduct.Mileage = product.Mileage;
                    thisProduct.Transmission = product.Transmission;
                    thisProduct.Fuel = product.Fuel;
                    thisProduct.Seats = product.Seats;
                    thisProduct.Luggage = product.Luggage;
                    thisProduct.Link = product.Link;
                    thisProduct.EnableTaxes = product.EnableTaxes;
                    thisProduct.Description = product.Description;
                    //thisProduct.SubCategoryId = product.SubCategoryId;
                    thisProduct.BasePrice = product.BasePrice;
                    thisProduct.DiscountAmount = product.DiscountAmount;
                    thisProduct.FreeShipping = product.FreeShipping;
                    thisProduct.Status = product.Status;
                    thisProduct.Ping = product.Ping;
                    thisProduct.ProductTags = product.ProductTags;
                    thisProduct.ShortDescription = product.ShortDescription;
                    thisProduct.Slug = product.Slug;
                    thisProduct.SortOrder = product.SortOrder;

                    _context.ProductCategories.RemoveRange(await _context.ProductCategories.Where(e => e.ProductId == product.Id).ToListAsync());

                    categories?.ForEach(c =>
                    {
                        _context.Add(new ProductCategory()
                        {
                            CategoryId = c,
                            ProductId = product.Id
                        });
                    });
                    _context.ProductSubCategories.RemoveRange(await _context.ProductSubCategories.Where(e => e.ProductId == product.Id).ToListAsync());

                    subCategories?.ForEach(c =>
                    {
                        _context.Add(new ProductSubCategory()
                        {
                            SubCategoryId = c,
                            ProductId = product.Id
                        });
                    });

                    
                    _context.ProductTaxes.RemoveRange(await _context.ProductTaxes.Where(e => e.ProductId == product.Id).ToListAsync());

                    Taxes?.ForEach(c =>
                    {
                        _context.Add(new ProductTax()
                        {
                            TaxId = c,
                            ProductId = product.Id
                        });
                    });


                    _context.Update(thisProduct);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                ViewData["Categories"] = new MultiSelectList(_context.Categories, "Id", "Name",
              _context.ProductCategories.Where(a => a.ProductId == id).Select(e => e.CategoryId).ToArray());

                ViewData["SubCategories"] = new MultiSelectList(_context.SubCategories, "Id", "Name",
                   _context.ProductSubCategories.Where(a => a.ProductId == id).Select(e => e.SubCategoryId).ToArray());

                if (product.EnableTaxes)
                {
                    ViewData["Taxes"] = new MultiSelectList(_context.Taxes, "Id", "Name",
                    _context.ProductTaxes.Where(a => a.ProductId == id).Select(e => e.TaxId).ToArray());
                }             

                return View(product).WithSuccess("Saved","Saved");
            }
            ViewData["Categories"] = new MultiSelectList(_context.Categories, "Id", "Name",
               _context.ProductCategories.Where(a => a.ProductId == id).Select(e => e.CategoryId).ToArray());

            ViewData["SubCategories"] = new MultiSelectList(_context.SubCategories, "Id", "Name",
               _context.ProductSubCategories.Where(a => a.ProductId == id).Select(e => e.SubCategoryId).ToArray());

            if (product.EnableTaxes)
            {
                ViewData["Taxes"] = new MultiSelectList(_context.Taxes, "Id", "Name",
                _context.ProductTaxes.Where(a => a.ProductId == id).Select(e => e.TaxId).ToArray());
            }

            return View(product);
        }

        // GET: Admin/Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                //.Include(p => p.Category)
                //.Include(p => p.SubCategory)
                .Include(i => i.Images)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            // Redirect to Dashboard instead of Products Index
            return RedirectToAction("Index", "FossTech");
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }


        public async Task<IActionResult> DeleteProductImage(int imageId, int productId)
        {
            var productImage = await _context.ProductImages.FindAsync(imageId);
            _context.ProductImages.Remove(productImage);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Edit), new { id = productId });
        }
    }
}

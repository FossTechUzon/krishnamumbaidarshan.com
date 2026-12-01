using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FossTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FossTech.Models.ProductModels;
using X.PagedList;

namespace FossTech.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Route("{controller}/{category?}")]
        public async Task<IActionResult> Index(string category, string subCategory, string query, int minPrice, int maxPrice, int pageindex = 1, int PageSize = 6, string orderby = null)
        {

            IQueryable<Product> products = from s in _context.Products
                                           select s;
            products = products.Include(a => a.Images);
            products = products.Include(x => x.Variants);
            products = products.Include(x => x.Deals);



            if (category != null)
            {
                var category1 = await _context.Categories.Where(c => c.Slug == category).FirstOrDefaultAsync();

                products = products.Include(x => x.ProductCategories).Where(x => x.ProductCategories.Any(x => x.CategoryId == category1.Id));

                //var productCategories = await _context.ProductCategories.Where(a => a.CategoryId == category1.Id).Select(a => a.Id).ToListAsync();

                //products = _context.ProductCategories.Where(a => productCategories.Contains(a.Id)).Select(a => a.Product).AsQueryable();
            }

            if (subCategory != null)
            {
                var subCategory1 = await _context.SubCategories.Where(c => c.Name == subCategory).FirstOrDefaultAsync();

                products = products.Include(x => x.ProductSubCategories)
                    .Where(x => x.ProductSubCategories.Any(x => x.SubCategoryId == subCategory1.Id));

                //var productCategories = await _context.ProductSubCategories.Where(a => a.SubCategoryId == subCategory1.Id).Select(a => a.Id).ToListAsync();

                //products = _context.ProductSubCategories.Where(a => productCategories.Contains(a.Id)).Select(a => a.Product).AsQueryable();
            }

            if (query != null)
            {
                products = products.Where(s => s.Name.Contains(query));
                products = products.Where(s => s.Description.Contains(query));
            }

            switch (orderby)
            {
                case "Date":
                    products = products.OrderBy(s => s.CreatedAt);
                    break;
                case "price":
                    products = products.OrderBy(s => s.BasePrice);
                    break;
                case "price-desc":
                    products = products.OrderByDescending(s => s.BasePrice);
                    break;

                case "name-ascending":
                    products = products.OrderBy(a => a.Name);
                    break;
                case "name-descending":
                    products = products.OrderByDescending(a => a.Name);
                    break;

                default:
                    products = products.OrderBy(s => s.Name);
                    break;
            }

            if (minPrice > 0)
            {
                products = products.Where(p => p.BasePrice >= minPrice);
                ViewBag.minPrice = minPrice;
            }

            if (maxPrice > 0)
            {
                products = products.Where(p => p.BasePrice <= maxPrice);
                ViewBag.maxPrice = maxPrice;
            }

            ViewBag.OrderByList = new List<SelectListItem>()
            {
                new SelectListItem() { Value="default", Text= "Default" },
                new SelectListItem() { Value="name-ascending", Text= "Name (A - Z)" },
                new SelectListItem() { Value="name-descending", Text= "Name (Z - A)" },
                new SelectListItem() { Value="price", Text= "Price (Low &gt; High)" },
                new SelectListItem() { Value="price-desc", Text= "Price (High &gt; Low)" },
            };

            ViewBag.PageSizes = new List<SelectListItem>()
            {
                new SelectListItem() { Value="6", Text= "6" },
                new SelectListItem() { Value="12", Text= "12" },
                new SelectListItem() { Value="24", Text= "24" },
                new SelectListItem() { Value="48", Text= "48" },
                new SelectListItem() { Value="100", Text= "100" },
            };

            ViewBag.Vendors = await _context.Vendors.ToListAsync();
            ViewBag.categoryName = category;
            ViewBag.orderby = orderby;
            ViewBag.query = query;
            ViewBag.pageSize = PageSize;
            ViewBag.subCategory = subCategory;
            

            return View(
                await products.Where(x => x.Status)
                    .ToListAsync());
        }

        //[HttpGet]
        //[Route("search/{min}/{max}")]
        //public IActionResult Search( double min, double max)
        //{
        //    ProductViewModel productViewModel = new ProductViewModel()
        //    {
        //        Item =  _context.Products.Where(x => x.Status == true).Include(m => m.Category).Include(m => m.SubCategory).ToList(),
        //        Category =  _context.Categories.ToList(),
        //        Coupon = _context.Coupons.Where(c => c.IsActive == true).ToList()
        //    };
        //    return new JsonResult(productViewModel);
        //}

        [Route("{controller}/{id}/{slug?}")]
        public async Task<IActionResult> Details(int id, string slug)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var product = await _context.Products
                .Where(x => x.Status == true)
                .Include(x => x.Reviews)
                .ThenInclude(x => x.User)
                .Include(a => a.ProductCategories)
                .ThenInclude(a => a.Category)
                //.Include(m => m.Category)
                //.Include(m => m.SubCategory)
                .Include(c => c.Images)
                .Include(x => x.Options)
                .ThenInclude(x => x.Values)
                .Include(x => x.Variants)
                .Include(x => x.Deals.Where(x => x.Date == DateTime.Today.AddDays(1)))
                .Where(m => m.Id == id).FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound();
            }
            ViewBag.businessprofile = await _context.BusinessProfile.FirstOrDefaultAsync();
            return View(product);
        }


        //public async Task<IActionResult> GetVariant(VariantViewModel model)
        //{
        //    var variant = await _context.VariantOptions.Where(x => x.OptionId == model.ProductId).Where(x => x.OptionId == model.OptionId)
        //        .Where(x => x.OptionValueId == model.valu)
        //    return Ok(variant);
        //}

        [Route("Show/{Id?}/{menuName?}")]
        public async Task<IActionResult> Show(int? id, string menuName)
        {
            if (id == null)
            {
                return NotFound();
            }

            var menu = await _context.Menus.Include(a => a.MenuProducts).ThenInclude(a => a.Product).FirstOrDefaultAsync(a => a.Id == id);
            if (menu != null)
            {
                var products = menu.MenuProducts.Where(a => a.MenuId == menu.Id).Select(a => a.Product).ToList();
                return View(products);
            }

            return NotFound();
        }

        [Route("{controller}/{action}/{productId}")]
        public async Task<IActionResult> QuickVIew(int productId)
        {
            if (productId == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Where(x => x.Status == true)
                .Include(a => a.ProductCategories)
                .ThenInclude(a => a.Category)
                //.Include(m => m.Category)
                //.Include(m => m.SubCategory)
                .Include(c => c.Images)
                .FirstOrDefaultAsync(x => x.Id == productId);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
        [Route("{controller}/{action}")]
        public async Task<IActionResult> CouponCheck(string CouponCode)
        {
            var coupon = await _context.Coupons
                .Where(x => x.IsActive == true)
                .Where(x => x.Name == CouponCode)
                .Where(x => x.ExpiryDate > DateTime.Now)
                .FirstOrDefaultAsync();

            if (coupon != null)
            {
                return new JsonResult(true);
            }
            else
            {
                return new JsonResult(false);
            }
        }

        public class VariantViewModel
        {
            public int ProductId { get; set; }
            public int OptionId { get; set; }
            public int OptionValueId { get; set; }
        }
    }
}
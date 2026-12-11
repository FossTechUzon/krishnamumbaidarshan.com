using FossTech.Models.Menu;
using FossTech.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using FossTech.Models.ProductModels;
using FossTech.Areas.FossTech.Models;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using System;

namespace FossTech.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
               
        public DbSet<AboutUs> AboutUs { get; set; }
       
        public DbSet<SliderImage> SliderImages { get; set; }
      
        public DbSet<Banner> Banners { get; set; }
        
        public DbSet<Page> Pages { get; set; }
        public DbSet<ExternalLink> ExternalLinks { get; set; }
        public DbSet<FAQ> FAQs { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<CallbackRequest> CallbackRequests { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Counter> Counters { get; set; }
        public DbSet<Career> Careers { get; set; }
        public DbSet<CareerEnquiry> CareerEnquiries { get; set; }

        public DbSet<Logo> Logos { get; set; }
        public DbSet<Seo> Seo { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProdutFaq> ProdutFaqs { get; set; }

        public  DbSet<CouponProduct> CouponProducts {  get; set; }

        public DbSet<CouponCategory> CouponCategories { get; set; }
        public DbSet<CouponTravelRoute> CouponTravelRoutes { get; set; }

        public DbSet<Service> Services { get; set; }
        public DbSet<Course> Courses { get; set; }
        
        public DbSet<Cart> Carts { get; set; }        
        public DbSet<Quotes> Quotess { get; set; }
        public DbSet<BusinessProfile> BusinessProfile { get; set; }

        public DbSet<Image> Images { get; set; }

        public DbSet<Menu> Menus { get; set; }
        public DbSet<MultipleAddress> MultipleAddresses { get; set; }

        public DbSet<MenuProduct> MenuProducts { get; set; }
        public DbSet<MenuTravelRoute> MenuTravelRoutes { get; set; }
        public DbSet<MenuService> MenuServices { get; set; }
        public DbSet<MenuCategory> MenuCategories { get; set; }

        public DbSet<MenuSubCategory> MenuSubCategories { get; set; }

        public DbSet<Address> Addresses { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<NewsSubscriber> NewsSubscribers { get;  set; }

        public DbSet<WishList> WishList { get; set; }
        public DbSet<Variant> Variants { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<ProductSubCategory> ProductSubCategories { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<Video> Videos { get; set; }

        public DbSet<Review> Reviews { get; set; }

        public DbSet<Deal> Deals { get; set; }
        public DbSet<Models.TravelRoute> TravelRoutes { get; set; }
        public DbSet<RoutePickupPoint> RoutePickupPoints { get; set; }

        public DbSet<PickupPoint> PickupPoints { get; set; }
        public DbSet<Option> Options { get; set; }
        public DbSet<Meal> Meals { get; set; }
        public DbSet<Breakfast> Breakfasts { get; set; }

        public DbSet<OptionValue> OptionValues { get; set; }

        public DbSet<Place> Places { get; set; }
        public DbSet<HolidayPackage> HolidayPackages { get; set; }
        public DbSet<HaltingPoint> HaltingPoints { get; set; }
        public DbSet<MumbaiDarshanTravel> MumbaiDarshanTravels { get; set; }
        public DbSet<TopSellingTour> TopSellingTours { get; set; }
        public DbSet<FeatureSection> FeatureSections { get; set; }
        public DbSet<VariantOption> VariantOptions { get; set; }


        public DbSet<AdminHomeTab> AdminHomeTabs { get; set; }

        public DbSet<SellerApplication> SellerApplications { get; set; }

        public DbSet<Tax> Taxes { get; set; }

        public DbSet<ProductTax> ProductTaxes { get; set; }

        public DbSet<OrderProductTax> OrderProductTax { get; set; }


        public DbSet<Collection> Collections { get; set; }

        public DbSet<CollectionProduct> CollectionProducts { get; set; }
        public DbSet<Visitor> Visitors { get; set; }

        public DbSet<WebSetting> WebSettings { get; set; }
        public DbSet<SiteFont> SiteFonts { get; set; }
        public DbSet<Feature> Features { get; set; }
        public DbSet<Step> Steps { get; set; }
        public DbSet<Update> Updates { get; set; }

		protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>()
              .HasMany(p => p.SubCategories)
              .WithOne(t => t.Category)
              .OnDelete(DeleteBehavior.SetNull);

            

            builder.Entity<VariantOption>()
                .HasOne(e => e.Option)
                .WithMany()
                .HasForeignKey(x => x.OptionId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<VariantOption>()
               .HasOne(e => e.OptionValue)
               .WithMany()
               .HasForeignKey(x => x.OptionValueId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<VariantOption>()
               .HasOne(e => e.Product)
               .WithMany()
               .HasForeignKey(x => x.ProductId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Service>()
                .Property(p => p.CreatedAt)
                .HasDefaultValueSql("getdate()"); 
            
            builder.Entity<Product>()
                .Property(p => p.CreatedAt)
                .HasDefaultValueSql("getdate()");

            builder.Entity<Post>()
                .Property(p => p.CreatedAt)
                .HasDefaultValueSql("getdate()");


            builder.Entity<Order>()
                .Property(o => o.Date)
                .HasDefaultValueSql("getdate()");
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var newEntities = this.ChangeTracker.Entries()
                .Where(
                    x => x.State == EntityState.Added &&
                         x.Entity != null &&
                         x.Entity as ITimeStampedModel != null
                )
                .Select(x => x.Entity as ITimeStampedModel);

            var modifiedEntities = this.ChangeTracker.Entries()
                .Where(
                    x => x.State == EntityState.Modified &&
                         x.Entity != null &&
                         x.Entity as ITimeStampedModel != null
                )
                .Select(x => x.Entity as ITimeStampedModel);

            foreach (var newEntity in newEntities)
            {
                newEntity.CreatedAt = DateTime.UtcNow;
                newEntity.LastModified = DateTime.UtcNow;
            }

            foreach (var modifiedEntity in modifiedEntities)
            {
                modifiedEntity.LastModified = DateTime.UtcNow;
            }

            return base.SaveChangesAsync(cancellationToken);
        }

    }
}

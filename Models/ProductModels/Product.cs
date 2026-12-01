using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FossTech.Models.ProductModels
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        public string Slug { get; set; }
        [DisplayName("Sample Website Link")]
        public string Link { get; set; }

        [DisplayName("Main Image")]
        public string Image { get; set; }
        public string Mileage { get; set; }
        public string Transmission { get; set; }
        public string Seats { get; set; }
        public string Luggage { get; set; }
        public string Fuel { get; set; }

        public ICollection<ProductImage> Images { get; set; }
        public string Description { get; set; }

        [DisplayName("Short Description")]
        [MaxLength(200)]
        public string ShortDescription { get; set; }

        public bool HasOptions { get; set; }

        //[Display(Name = "Category")]
        //public int? CategoryId { get; set; }

        //[ForeignKey("CategoryId")]
        //public virtual Category Category { get; set; }

        //[Display(Name = "Sub Category")]
        //public int? SubCategoryId { get; set; }

        //[DisplayName("Sub Category")]
        //[ForeignKey("SubCategoryId")]
        //public virtual SubCategory SubCategory { get; set; }

        [DisplayName("Product Categories")]
        public ICollection<ProductCategory> ProductCategories { get; set; }

        [DisplayName("Product SubCategories")]
        public ICollection<ProductSubCategory> ProductSubCategories { get; set; }

        [DisplayName("Product variants")]
        public ICollection<Variant> Variants { get; set; }

        public ICollection<Option> Options { get; set; }
        [DisplayName("Brochure")]
        public string Brochure { get; set; }

        [DisplayName("Base Price")]
        public double? BasePrice { get; set; }


        [DisplayName("Discount Amount")]
        public double? DiscountAmount { get; set; }


        [DisplayName("Product Tags")]
        public string ProductTags { get; set; }

        [DisplayName("Free Shipping")]
        public bool FreeShipping { get; set; }

        public bool Status { get; set; }
        [DisplayName("Ping to Top")]
        public bool Ping { get; set; }

        [DisplayName("Enable Taxes")]
        public bool EnableTaxes { get; set; }

        [DisplayName("Product Taxes")]
        public ICollection<ProductTax> ProductTaxes { get; set; }
        public ICollection<ProdutFaq> ProdutFaq { get; set; }
        public DateTime CreatedAt { get; set; }
        public int SortOrder { get; set; }
        public ICollection<Review> Reviews { get; set; }
        public ICollection<Deal> Deals { get; set; }

        [DisplayName("Final Price")]
        public double? FinalPrice =>
            BasePrice != null
                ? DiscountAmount == null ? BasePrice : Math.Round((double)(BasePrice - DiscountAmount), 2)
                : null;

        [DisplayName("Discount Percentage")]
        public double? DiscountPercentage =>
            DiscountAmount == null ? null :
            BasePrice != null ? (double?) Math.Round((double) (DiscountAmount / BasePrice * 100), 2) : null;

        public double? RoundedBasePrice => BasePrice != null ? (double?) Math.Round((double) BasePrice, 2) : null;
    }
}

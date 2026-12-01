using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using FossTech.Models.ProductModels;

namespace FossTech.Models
{
    public class Coupon : ITimeStampedModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Coupon Name")]
        public string Name { get; set; }


        [Required]
        [Display(Name = "Coupon Code")]
        public string Code { get; set; }
        
        [Required]
        [Display(Name = "Coupon Type")]
        public string CouponType { get; set; }
        
        public enum ECouponType { Percent =0, Inr=1}
        
        [Required]
        public double Discount { get; set; }
        
        [Required]
        [Display(Name = "Minimum Amount")]
        public double MinimumAmount { get; set; }

        public string Picture { get; set; }

        
        [DisplayName("Expiry Date-Time")]
        public DateTime ExpiryDate { get; set; }


        [DisplayName("Maximum Uses")]
        public int MaxUses { get; set; }

        [DisplayName("Include Products")]
        public List<CouponProduct> Products { get; set; }

        [DisplayName("Include Travel Routes")]
        public List<CouponTravelRoute> TravelRoutes { get; set; }

        [DisplayName("Include Categories")]
        public List<CouponCategory> Categories { get; set; }

        [DisplayName("Can Be Used with other Coupons?")]
        public bool AllowMutiple { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }

    }
}

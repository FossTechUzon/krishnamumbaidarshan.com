using System;

namespace FossTech.Models
{
    public class CartCoupon : ITimeStampedModel
    {
        public int Id { get; set; }

        public int CartId { get; set; }
        public Cart  Cart { get; set; }

        public int CouponId { get; set; }

        public Coupon Coupon { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}
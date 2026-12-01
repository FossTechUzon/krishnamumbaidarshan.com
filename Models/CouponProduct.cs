using FossTech.Models.ProductModels;

namespace FossTech.Models
{
    public class CouponProduct
    {
        public int Id { get; set; }

        public int CouponId { get; set; }
        public Coupon Coupon { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

    }
}
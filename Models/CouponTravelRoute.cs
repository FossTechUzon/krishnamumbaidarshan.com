namespace FossTech.Models
{
    public class CouponTravelRoute
    {
        public int Id { get; set; }

        public int CouponId { get; set; }
        public Coupon Coupon { get; set; }

        public int TravelRouteId { get; set; }
        public TravelRoute TravelRoute { get; set; }
    }
}
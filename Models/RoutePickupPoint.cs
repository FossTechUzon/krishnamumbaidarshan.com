using System.ComponentModel.DataAnnotations.Schema;

namespace FossTech.Models
{
    public class RoutePickupPoint
    {
        public int Id { get; set; }

        public int TravelRouteId { get; set; }
        public TravelRoute TravelRoute { get; set; }
        public int PickupPointId { get; set; }
        public PickupPoint PickupPoint { get; set; }
    }
}

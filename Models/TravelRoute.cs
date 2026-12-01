using System.ComponentModel;

namespace FossTech.Models
{
    public class TravelRoute
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        [DisplayName("No. of Pickup Point")]
        public string NoofPickupPoint { get; set; }
        [DisplayName("Start Time")]
        public string StartTime { get; set; }
        public string ShortDescription { get; set; }
        public string Description { get; set; }
        public string Rules { get; set; }
        [DisplayName("Image Path")]
        public string ImagePath { get; set; }
        [DisplayName("Pickup Points")]
        public ICollection<RoutePickupPoint> RoutePickupPoints { get; set; }
        public int SortOrder { get; set; }
        public bool Status { get; set; }
    }
}

using System.ComponentModel;

namespace FossTech.Models
{
    public class PickupPoint
    {
        public int Id { get; set; }
        [DisplayName("Pickup Area")]
        public string Area { get; set; }
        [DisplayName("Pickup Location")]
        public string Location { get; set; }
        [DisplayName("Pickup Time")]
        public DateTime Time { get; set; }
        [DisplayName("AC Bus Price")]
        public double AcPrice { get; set; }
        [DisplayName("Non AC Bus")]
        public double NonAcPrice { get; set; }
        public string DisplayText
        {
            get { return $"{Time.ToLongTimeString()} - {Area} - {Location}"; }
        }
    }
}

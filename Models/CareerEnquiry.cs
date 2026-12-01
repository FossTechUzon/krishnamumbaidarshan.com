using System;
using System.ComponentModel;

namespace FossTech.Models
{
    public class CareerEnquiry : ITimeStampedModel
    {
        public int Id { get; set; }
        [DisplayName("Full Name")]
        public string FullName { get; set; }
        [DisplayName("Mobile Number")]
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        [DisplayName("Area/Location")]
        public string AreaLocation { get; set; }
        [DisplayName("Applied for")]
        public int CareerId { get; set; }
        public Career Career { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

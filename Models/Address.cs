using System;
using System.ComponentModel.DataAnnotations;

namespace FossTech.Models
{
    public class Address : ITimeStampedModel
    {
        public int Id { get; set; }

        public string Ip { get; set; }

        [Display(Name = "First Name")]
        public string  FirstName { get; set; }
        [Display(Name = "Last Name")]
        public string LastName { get; set; }
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [Display(Name = "Mobile Number")]
        public string MobileNumber { get; set; }
        [Required]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        public int TravelRouteId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }

    }
}
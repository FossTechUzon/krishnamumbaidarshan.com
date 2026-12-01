using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FossTech.Models
{
    public class CallbackRequest : ITimeStampedModel
    {
        public int Id { get; set; }

        [Required]
        [DisplayName("Full Name")]
        public string Name { get; set; }

        [Required]
        [DisplayName("Phone Number")]
        [MinLength(10, ErrorMessage = "Phone number must be at least 10 digits.")]
        [MaxLength(15, ErrorMessage = "Phone number must not exceed 15 digits.")]
        public string PhoneNumber { get; set; }

        [DisplayName("Preferred Callback Time")]
        public string PreferredTime { get; set; }

        [DisplayName("Notes / Message")]
        public string Notes { get; set; }

        [DisplayName("Contacted")]
        public bool IsContacted { get; set; } = false;

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

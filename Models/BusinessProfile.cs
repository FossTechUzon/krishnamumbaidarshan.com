using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FossTech.Models
{
    public class BusinessProfile : ITimeStampedModel
    {
        public int Id { get; set; }

        [DisplayName("Business Name")]
        [Required]
        public string BusinessName{ get; set; }
        public string Title { get; set; }

        [DisplayName("Email Address")]
        [Required]
        public string EmailAddress { get; set; }

        [DisplayName("Registered Contact Number")]
        [Required]
        public string RegisteredContactNumber{ get; set; }

        [DisplayName("Alternate Contact Number")]
        public string AlternateContactNumber { get; set; }

        [DisplayName("Display Contact 1")] 
        public string DisplayContact1 { get; set; }

        [DisplayName("Display Contact 2")]
        public string DisplayContact2 { get; set; }
        
        [DisplayName("Display Contact 3")]
        public string DisplayContact3 { get; set; }

        [DisplayName("WhatsApp for Business Number")]
        public string WhatsAppForBusinessNumber { get; set; }

        [DisplayName("Facebook Page URL")]
        public string FacebookPageURL { get; set; }

        [DisplayName("Instagram Page URL")]
        public string InstagramPageURL { get; set; }

        [DisplayName("Twitter URL")]
        public string TwitterURL { get; set; }

        [DisplayName("LinkedIn URL")]
        public string LinkedInURL { get; set; }

        [DisplayName("Youtube URL")]
        public string YoutubeURL { get; set; }

        [DisplayName("Other Website")]
        public string OtherWebsite { get; set; }

        [DisplayName("Iframe")]
        public string Iframe { get; set; }

        public string Copyright { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

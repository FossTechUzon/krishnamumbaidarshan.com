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

        [DisplayName("Top Bar Badge Text")]
        public string TopBarBadgeText { get; set; }

        [DisplayName("Top Bar Support Text")]
        public string TopBarSupportText { get; set; }

        [DisplayName("Counter 1 Value")]
        public string Counter1Value { get; set; }
        [DisplayName("Counter 1 Title")]
        public string Counter1Title { get; set; }
        [DisplayName("Counter 1 Subtitle")]
        public string Counter1Subtitle { get; set; }

        [DisplayName("Counter 2 Value")]
        public string Counter2Value { get; set; }
        [DisplayName("Counter 2 Title")]
        public string Counter2Title { get; set; }
        [DisplayName("Counter 2 Subtitle")]
        public string Counter2Subtitle { get; set; }

        [DisplayName("Counter 3 Value")]
        public string Counter3Value { get; set; }
        [DisplayName("Counter 3 Title")]
        public string Counter3Title { get; set; }
        [DisplayName("Counter 3 Subtitle")]
        public string Counter3Subtitle { get; set; }

        [DisplayName("Counter 4 Value")]
        public string Counter4Value { get; set; }
        [DisplayName("Counter 4 Title")]
        public string Counter4Title { get; set; }
        [DisplayName("Counter 4 Subtitle")]
        public string Counter4Subtitle { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

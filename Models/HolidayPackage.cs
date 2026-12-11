using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FossTech.Models
{
    public class HolidayPackage : ITimeStampedModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Title { get; set; }

        [StringLength(50)]
        public string Badge { get; set; } = "POPULAR";

        [StringLength(150)]
        public string Subtitle { get; set; }

        [StringLength(80)]
        public string Duration { get; set; }

        public decimal? Price { get; set; }

        [StringLength(120)]
        public string Location { get; set; }

        public string Description { get; set; }

        public string Image { get; set; }

        [DisplayName("Link URL")]
        public string LinkUrl { get; set; } = "/Places";

        [DisplayName("Sort Order")]
        public int SortOrder { get; set; }

        public bool Status { get; set; } = true;

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

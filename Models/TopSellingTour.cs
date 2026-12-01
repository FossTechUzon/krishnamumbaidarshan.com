using System.ComponentModel.DataAnnotations;

namespace FossTech.Models
{
    public class TopSellingTour : ITimeStampedModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string ShortDescription { get; set; }

        public string Image { get; set; }

        public string BookNowUrl { get; set; }

        [StringLength(100)]
        public string Duration { get; set; }

        [StringLength(100)]
        public string Price { get; set; }

        [StringLength(50)]
        public string Badge { get; set; }

        [StringLength(20)]
        public string BadgeType { get; set; } // "danger", "success", "warning", etc.

        public int SortOrder { get; set; }

        public bool Status { get; set; } = true;

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}


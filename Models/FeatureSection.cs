using System.ComponentModel.DataAnnotations;

namespace FossTech.Models
{
    public class FeatureSection : ITimeStampedModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [StringLength(500)]
        public string ShortDescription { get; set; }

        public string Description { get; set; }

        [Required]
        public string Image { get; set; }

        public string ButtonText { get; set; }

        public string ButtonLink { get; set; }

        public string Icon { get; set; }

        public int SortOrder { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime LastModified { get; set; }
    }
}

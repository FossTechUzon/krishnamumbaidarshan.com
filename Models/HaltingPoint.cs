using System.ComponentModel.DataAnnotations;

namespace FossTech.Models
{
    public class HaltingPoint:ITimeStampedModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string Slug { get; set; }

        [StringLength(500)]
        public string ShortDescription { get; set; }

        public string Description { get; set; }

        public string MainImage { get; set; }

        public List<string> MultipleImages { get; set; }

        public string VideoUrl { get; set; }
        public string ShortsUrl { get; set; }

        [StringLength(250)]
        public string MetaKeyword { get; set; }

        [StringLength(250)]
        public string MetaDescription { get; set; }

        public int SortOrder { get; set; }

        /// <summary>Links this HaltingPoint to a MumbaiDarshanTravel record for the details page.</summary>
        public int? MumbaiDarshanTravelId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

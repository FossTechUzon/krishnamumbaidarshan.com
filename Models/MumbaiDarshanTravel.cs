using System.ComponentModel.DataAnnotations;

namespace FossTech.Models
{
    public class MumbaiDarshanTravel : ITimeStampedModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string ShortDescription { get; set; }

        public string Image { get; set; }

        public string BookNowUrl { get; set; }

        public int SortOrder { get; set; }

        public bool Status { get; set; } = true;

        public string DetailedDescription { get; set; }
        public string BestTimeToVisit { get; set; }
        public string Duration { get; set; }
        public string LocationName { get; set; }
        public string Timings { get; set; }
        public string EntryFee { get; set; }
        public string MapEmbedUrl { get; set; }
        public string VideoUrl { get; set; }
        public string Highlights { get; set; }
        public string TravelerTips { get; set; }
        public string ActivitiesJson { get; set; }
        public string ItineraryJson { get; set; }
        public double Rating { get; set; } = 4.8;
        public int ReviewsCount { get; set; } = 120;
        public string GalleryImages { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace FossTech.Models
{
    public class Team : ITimeStampedModel
    {
        public int Id { get; set; }

        public string Image { get; set; }
        public string Slug { get; set; }

        [Required]
        public string Name { get; set; }
        public string Designation { get; set; }

        [DisplayName("Experience (e.g. 5 Years)")]
        public string Experience { get; set; }

        public string Post { get; set; }

        [DisplayName("Languages Spoken")]
        public string LanguagesSpoken { get; set; }

        [DisplayName("Specialty Tours")]
        public string SpecialtyTours { get; set; }

        [DisplayName("Short Bio")]
        public string ShortBio { get; set; }

        [DisplayName("Guide Rating (e.g. 4.9)")]
        public double Rating { get; set; } = 4.9;

        [DisplayName("Tours Conducted")]
        public int ToursCount { get; set; }

        [DisplayName("Sort Order")]
        public int SortOrder { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace FossTech.Models
{
    public class Testimonial : ITimeStampedModel
    {
        public int Id { get; set; }

        public string Image { get; set; }

        [Required]
        public string Name { get; set; }
        public string Slug { get; set; }

        [Required]
        public string Review { get; set; }

        [DisplayName("Sort Order")]
        public int Order { get; set; }

        public string Designation { get; set; }

        [DefaultValue(5)]
        public int Rating { get; set; } = 5;

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

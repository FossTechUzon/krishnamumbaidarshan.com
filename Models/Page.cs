using System;
using System.ComponentModel.DataAnnotations;

namespace FossTech.Models
{
    public class Page : ITimeStampedModel
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        [Required]
        public string Slug { get; set; }

        public int Order { get; set; }
        [Required]
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

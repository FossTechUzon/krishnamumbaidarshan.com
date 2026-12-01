using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using FossTech.Models.ProductModels;

namespace FossTech.Models
{
    public class Category : ITimeStampedModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Slug { get; set; }

        public string Image { get; set; }

        public bool Featured { get; set; }
        public bool Status { get; set; }
        public int SortOrder { get; set; }

        public string ShortDescription { get; set; }    
        public string Description { get; set; } 
        public ICollection<SubCategory> SubCategories { get; set; }

        public virtual ICollection<Product> Products { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

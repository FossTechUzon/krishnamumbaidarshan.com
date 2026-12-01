using FossTech.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FossTech.Models
{
    public class Service
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        public string Slug { get; set; }

        [DisplayName("Main Image")]
        public string Image { get; set; }
        [DisplayName("Brochure")]
        public string Brochure { get; set; }
        public string Description { get; set; }


        [DisplayName("Short Description")]
        [MaxLength(200)]
        public string ShortDescription { get; set; }

        [Display(Name = "Category")]
        public int? CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        [Display(Name = "Sub Category")]
        public int? SubCategoryId { get; set; }

        [ForeignKey("SubCategoryId")]
        public virtual SubCategory SubCategory { get; set; }


        [DisplayName("Tags")]
        public string ProductTags { get; set; }

        public bool Status { get; set; }
        [DisplayName("Ping to Top")]
        public bool Ping { get; set; }

        public int SortOrder { get; set; }

        public DateTime CreatedAt { get; set; }

    }
}

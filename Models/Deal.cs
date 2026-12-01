using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using FossTech.Models.ProductModels;

namespace FossTech.Models
{
    public class Deal : ITimeStampedModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Product")]
        public int ProductId { get; set; }
        public Product Product { get; set; }
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }
        [DisplayName("Deal Price")]
        
        [Required]
        public double Price { get; set; }
        // public DateTime CreatedAt { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

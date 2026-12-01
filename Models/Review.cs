using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using FossTech.Models.ProductModels;

namespace FossTech.Models
{
    public class Review : ITimeStampedModel
    {
        public int Id { get; set; }
        [DisplayName("Product")]
        public int ProductId { get; set; }
        public Product Product { get; set; }

        [DisplayName("User")]
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        
        [Required]
        public int Rating { get; set; }
        [Required]
        public string Headline { get; set; }
        [Required]
        [DisplayName("Add a written review")]
        public string WrittenReview { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

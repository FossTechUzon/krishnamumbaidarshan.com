using System;
using System.ComponentModel.DataAnnotations;

namespace FossTech.Models
{
    public class NewsSubscriber : ITimeStampedModel
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }
        public bool? Status { get; set; }
        public DateTime Created { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}
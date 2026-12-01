using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using FossTech.Models.ProductModels;

namespace FossTech.Models
{
    public class Collection : ITimeStampedModel
    {
        public int Id { get; set; }

        [Required]
        public string Slug { get; set; }

        [Required]
        public string Name { get; set; }

        public string Image { get; set; }

        public virtual ICollection<CollectionProduct> Products { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

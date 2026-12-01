using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using FossTech.Models.ProductModels;

namespace FossTech.Models
{
    public class ProductTax
    {
        public int Id { get; set; }

        [Required]
        [DisplayName("Product")]
        public int ProductId { get; set; }

        public Product Product { get; set; }
        
        [Required]
        [DisplayName("Tax")]
        public int TaxId { get; set; }

        public Tax Tax { get; set; }
    }
}

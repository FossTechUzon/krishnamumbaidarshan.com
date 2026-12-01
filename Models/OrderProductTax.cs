using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace FossTech.Models
{
    public class OrderProductTax
    {
        public int Id { get; set; }

        public int OrderProductId { get; set; }

        public OrderProduct OrderProduct { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Type { get; set; }
        public enum TaxType { Percent = 0, Inr = 1 }

        [Required]
        public double Amount { get; set; }


    }
}

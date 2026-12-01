using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FossTech.Models.ProductModels
{
    public class Option
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        [Required]
        public string Name { get; set; }

        public int? Order { get; set; }

        public ICollection<OptionValue> Values { get; set; }

        //public ICollection<VariantOption> VariantOptions { get; set; }
    }
}

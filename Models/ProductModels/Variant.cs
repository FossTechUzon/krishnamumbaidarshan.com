using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace FossTech.Models.ProductModels
{
    public class Variant
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public Product Product { get; set; }

        public string Image { get; set; }

        [DisplayName("Base Price")]
        public double? BasePrice { get; set; }

        [DisplayName("Discount Amount")]
        public double? DiscountAmount { get; set; }

        [DisplayName("Final Price")]
        public double? FinalPrice =>
            BasePrice != null
                ? DiscountAmount == null ? BasePrice : Math.Round((double)(BasePrice - DiscountAmount), 2)
                : null;
        public ICollection<VariantOption> VariantOptions { get; set; }

    }
}

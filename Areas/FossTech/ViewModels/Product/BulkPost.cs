using System.Collections.Generic;
using FossTech.Models.ProductModels;

namespace FossTech.Areas.FossTech.ViewModels.Product
{
    public class BulkPost
    {
        public int ProductId { get; set; }
        public List<Variant> Variants { get; set; }
    }
}
using System.Collections.Generic;
using System.ComponentModel;
using FossTech.Models.ProductModels;

namespace FossTech.Models
{
    public class OrderProduct
    {
        public int Id { get; set; }
        public int OrderId { get; set; }    
        public Order Order { get; set; }
        public int TravelRouteId { get; set; }
        public TravelRoute TravelRoute { get; set; }
        public int Quantity { get; set; }

        public IEnumerable<OrderProductOption> OrderProductOptions { get; set; }
        public IEnumerable<OrderProductTax> OrderProductTax { get; set; }

        public double? NetAmount { get;  set; }
        public string Name { get;  set; }
    }

}
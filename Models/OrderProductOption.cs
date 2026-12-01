using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FossTech.Models
{
    public class OrderProductOption
    {
        public int Id { get; set; }

        public int OrderProductId { get; set; }
        public OrderProduct OrderProduct { get; set; }

        public string Name { get; set; }
        public string Value { get; set; }
    }
}

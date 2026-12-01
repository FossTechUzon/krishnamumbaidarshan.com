using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FossTech.Models
{
    public class Visitor : ITimeStampedModel
    {
        public int Id { get; set; }
        public string ClientIp { get; set; }
        public int? CountOfVisit { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

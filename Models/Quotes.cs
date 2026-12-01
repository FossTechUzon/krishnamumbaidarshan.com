using System.ComponentModel.DataAnnotations;

namespace FossTech.Models
{
    public class Quotes
    {
        public int Id { get; set; }
        public string YourName { get; set; }
        [MaxLength(10)]
        public string  MobileNumber { get; set; }
        public string CompanyName { get; set; }
        public string EmailId { get; set; }
        public string YourRequirement { get; set; }

    }
}

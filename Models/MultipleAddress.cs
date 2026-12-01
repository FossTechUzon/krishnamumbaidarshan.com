using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace FossTech.Models
{
    public class MultipleAddress
    {
        public int Id { get; set; }
        [DisplayName("Address")]
        [Required]
        public string Address { get; set; }

        [DisplayName("Google My Business Link")]
        public string GoogleMyBusinessLink { get; set; }
        public int SortOrder { get; set; }
    }
}

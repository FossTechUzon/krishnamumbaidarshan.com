using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FossTech.Models
{
    public class Breakfast
    {
        public int Id { get; set; }
        [DisplayName("Breakfast Name")]
        public string Name { get; set; }
        public double Price { get; set; }
        public bool Status { get; set; }
        public int SortOrder { get; set; }

    }
}


using System.ComponentModel.DataAnnotations;

namespace FossTech.Models.ProductModels
{
    public class OptionValue
    {
        public int Id { get; set; }

        public int OptionId { get; set; }
        public Option Option { get; set; }
        
        [Required]
        public string Text { get; set; }

        public int? Order { get; set; }

        //public ICollection<VariantOption> VariantOptions { get; set; }
    }
}

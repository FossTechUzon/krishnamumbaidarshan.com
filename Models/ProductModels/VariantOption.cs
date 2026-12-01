namespace FossTech.Models.ProductModels
{
    public class VariantOption
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int VariantId { get; set; }
        public Variant Variant { get; set; }
        public int OptionId { get; set; }
        public Option Option { get; set; }
        public int OptionValueId { get; set; }
        public OptionValue OptionValue { get; set; }
    }
}

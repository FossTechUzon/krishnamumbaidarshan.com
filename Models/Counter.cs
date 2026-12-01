namespace FossTech.Models
{
    public class Counter : ITimeStampedModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Number { get; set; }
        public string Icon { get; set; }
        public int SortOreder { get; set; }
        public bool Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

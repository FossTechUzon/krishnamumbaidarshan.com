using System;

namespace FossTech.Models
{
    public class SliderImage : ITimeStampedModel
    {
        public int Id { get; set; }
        public string Image { get; set; }
        public string Title { get; set; }
        public int Order { get; set; }
         public string OnImageTitle { get; set; }
        public string OnImageSubtitle { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}
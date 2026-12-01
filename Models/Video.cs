using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FossTech.Models
{
    public class Video
    {
        public int Id { get; set; }

        [Required]
        [DisplayName("Video Title")]
        public string Title { get; set; } = string.Empty;

        [DisplayName("YouTube Video ID")]
        public string Code { get; set; } = string.Empty;

        [DisplayName("Background Video File")]
        public string VideoFile { get; set; } = string.Empty;

        [DisplayName("Description")]
        public string Description { get; set; } = string.Empty;

        [DisplayName("Sort Order")]
        public int SortOrder { get; set; } = 0;

        [DisplayName("Active")]
        public bool IsActive { get; set; } = true;
    }
}

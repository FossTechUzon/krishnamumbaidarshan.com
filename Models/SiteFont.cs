using System;

namespace FossTech.Models
{
    public class SiteFont
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsCustom { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

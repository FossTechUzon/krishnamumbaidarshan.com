using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using FossTech.Models;

namespace FossTech.Areas.FossTech.ViewModels
{
    public class Fonts
    {
        [Required]
        [DisplayName("Body & Paragraph Font")]
        public string BodyFont { get; set; } = "Montserrat";

        [Required]
        [DisplayName("Heading Font (H1 - H6)")]
        public string HeadingFont { get; set; } = "Montserrat";

        [Required]
        [DisplayName("Navbar & Navigation Menu Font")]
        public string NavFont { get; set; } = "Montserrat";

        [Required]
        [DisplayName("Buttons & Action Callouts Font")]
        public string ButtonFont { get; set; } = "Montserrat";

        [Required]
        [DisplayName("Footer Section Font")]
        public string FooterFont { get; set; } = "Montserrat";

        [DisplayName("Add Custom Google Font Name (Optional)")]
        public string CustomFontName { get; set; } = "";

        public List<SiteFont> AvailableFonts { get; set; } = new List<SiteFont>();
    }
}

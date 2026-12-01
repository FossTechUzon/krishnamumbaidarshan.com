using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FossTech.Areas.FossTech.ViewModels
{
    public class Colors
    {
        [Required]
        [DisplayName("Primary / Accent Color")]
        public string PrimaryColor { get; set; } = "#f7971e";

        [DisplayName("Header Background Color")]
        public string HeaderBgColor { get; set; } = "#09425A";

        [DisplayName("Header Text Color")]
        public string HeaderTextColor { get; set; } = "#ffffff";

        [DisplayName("Header Hover / Highlight Color")]
        public string HeaderHoverColor { get; set; } = "#ffbd30";

        [DisplayName("Mobile Navigation / Hamburger Icon Color")]
        public string MobileNavColor { get; set; } = "#ffffff";

        [DisplayName("Page Background Color")]
        public string PageBgColor { get; set; } = "#ffffff";

        [DisplayName("Page Text Color")]
        public string PageTextColor { get; set; } = "#333333";

        [DisplayName("Footer Background Color")]
        public string FooterBgColor { get; set; } = "#0f1f2e";

        [DisplayName("Footer Text Color")]
        public string FooterTextColor { get; set; } = "#a8c0cc";

        [DisplayName("Footer Heading Color")]
        public string FooterHeadingColor { get; set; } = "#ffffff";
    }
}


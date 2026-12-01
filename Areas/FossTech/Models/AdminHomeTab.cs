using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace FossTech.Areas.FossTech.Models
{
    public class AdminHomeTab
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string SubTitle { get; set; }

        [Required]
        public string URL { get; set; }

        public string Icon { get; set; }

        [Required]
        public string BackgroundColor { get; set; }
        [Required]
        public string TextColor { get; set; }

        public string ModelType { get; set; }


        [DisplayName("Custom CSS5")]
        public string CustomCSS5 { get; set; }

        public bool IsActive { get; set; }

    }
}

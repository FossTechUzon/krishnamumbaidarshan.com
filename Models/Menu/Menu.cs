using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FossTech.Models.Menu
{
    public class Menu
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Url { get; set; }

        public int Order { get; set; }

        public bool ShowInHeader { get; set; } = true;
        public bool ShowInFooter { get; set; } = true;

        [DisplayName("Menu Type")]
        public string Type { get; set; }

        [DisplayName("Show On Home Screen?")]
        public bool ShowOnHomeScreen { get; set; }

        [DisplayName("Display as a")]
        public string DisplayAs { get; set; }

        [DisplayName("Menu Products")]
        public ICollection<MenuProduct> MenuProducts { get; set; }

        [DisplayName("Menu Travel Routes")]
        public ICollection<MenuTravelRoute> MenuTravelRoutes { get; set; }
        [DisplayName("Menu Services")]
        public ICollection<MenuService> MenuServices  { get; set; }

        [DisplayName("Menu Categories")]
        public ICollection<MenuCategory>  MenuCategories { get; set; }

        [DisplayName("Menu Sub Categories")]
        public ICollection<MenuSubCategory> MenuSubCategories { get; set; }
    }
}

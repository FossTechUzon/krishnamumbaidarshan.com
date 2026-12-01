using System.Collections.Generic;
using FossTech.Models;
using FossTech.Models.Menu;
using FossTech.Models.ProductModels;

namespace FossTech.ViewModels
{
    public class NavViewModel
    {
        public List<Page> More { get; set; }
        public Logo Logo { get; set; }

        public BusinessProfile BusinessProfile { get; set; }
        public Contact Contact { get; set; }

        public List<Category> Categories { get; set; }

        public List<TravelRoute> TravelRoutes { get; set; }

        public List<Menu> Menus { get; set; }
        public AboutUs AboutUs { get; set; }
        public List<Page> Pages { get; set; }
        public List<Service> Services { get;  set; }
        public List<Course> Courses { get;  set; }
        public List<Menu> ShowFooter { get; set; }
        public List<ExternalLink> ExternalLinks { get; set; }
        public List<MultipleAddress> MulAdd { get; set; }
        public List<Place> Places { get; set; }
    }
}

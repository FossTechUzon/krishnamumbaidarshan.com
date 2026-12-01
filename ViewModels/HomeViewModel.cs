using System.Collections.Generic;
using FossTech.Models;
using FossTech.Models.Menu;
using FossTech.Models.ProductModels;

namespace FossTech.ViewModels
{
    public class HomeViewModel
    {
        public List<SliderImage> SliderImages { get; set; }

        public AboutUs AboutUs { get; set; }
      
        public string Banner { get; set; }
        public List<Post> Updates { get; set; }
        public List<Image> Gallery { get; set; }
        public List<Product> _items { get; set; }
        public List<Product> _bestProduct { get; set; }

        public List<Post> Posts { get; set; }

        public BusinessProfile BusinessProfile { get; set; }
        public Product _sitem { get; set; }
        public List<Menu> Menus { get; set; }
        public List<List<Category>> _ChunkCategory { get; set; }
        public List<List<Product>> _ChunkProduct { get; set; }
        public List<List<Product>> _ChunkBest { get; set; }
        public List<Service> Services { get; set; }
        public List<Course> Courses { get; set; }
        public List<Category> _Category { get; set; }
        public List<Team> Team { get;  set; }
        public List<Testimonial> Testimonials { get;  set; }
        public List<Vendor> Vendors { get; set; }
        public Seo Seo { get; set; }
        public List<Counter> Counter { get; set; }
        public WebSetting WebSetting { get; set; }
        public List<Product> PingProduct { get; set; }
        public List<Service> PingService { get; set; }
        public List<Post> PingPost { get; set; }
        public List<FAQ> FAQS { get; set; }
        public List<Feature> Features { get; set; }
        public List<AboutUs> AboutList { get; set; }
        public List<Step> Steps { get; set; }
        public List<TravelRoute> Routes { get; set; }
        public List<Place> Places { get; set; }
        public List<HaltingPoint> HaltingPoints { get; set; }
        public List<MumbaiDarshanTravel> MumbaiDarshanTravels { get; set; }
        public List<TopSellingTour> TopSellingTours { get; set; }
        public List<FeatureSection> FeatureSections { get; set; }
        public List<Video> Videos { get; set; }
    }
}

using System.ComponentModel;
using System;

namespace FossTech.Models
{
    public class WebSetting : ITimeStampedModel
    {
        public int Id { get; set; }
        [DisplayName("Banner Slider")]
        public bool Slider { get; set; } = true;
        [DisplayName("Banner Title")]
        public string BannerTitle { get; set; } = "Discover. Learn. Enjoy";
        [DisplayName("Banner SubTitle")]
        public string BannerSubTitle { get; set; } = "platform for creatives around the world";

        [DisplayName("Counter")]
        public bool Counter { get; set; } = true;


        [DisplayName("Steps")]
        public bool Steps { get; set; } = true;
        [DisplayName("Steps Title")]
        public string StepsTitle { get; set; } = "Steps Title";
        [DisplayName("Steps SubTitle")]
        public string StepsSubTitle { get; set; } = "Steps SubTitle";


        [DisplayName("About Us")]
        public bool AboutUs { get; set; } = true;
        [DisplayName("About Title")]
        public string AboutTitle { get; set; } = "About Us";
        [DisplayName("About SubTitle")]
        public string AboutSubTitle { get; set; } = "About Us";



        [DisplayName("Features")]
        public bool Features { get; set; } = true;
        [DisplayName("Feature Title")]
        public string FeatureTitle { get; set; } = "Feature Title";
        [DisplayName("Feature SubTitle")]
        public string FeatureSubTitle { get; set; } = "Feature SubTitle";



        [DisplayName("Categories")]
        public bool Categories { get; set; } = true;
        [DisplayName("Category Title")]
        public string CategoryTitle { get; set; } = "Our Categories Title";

        [DisplayName("Category SubTitle")]
        public string CategorySubTitle { get; set; } = "Our Categories SubTitle";

        [DisplayName("Products")]
        public bool Products { get; set; } = true;
        [DisplayName("Product Title")]
        public string ProductTitle { get; set; } = "Product Title";
        [DisplayName("Product SubTitle")]
        public string ProductSubTitle { get; set; } = "Product SubTitle";



        [DisplayName("Gallery")]
        public bool Gallery { get; set; } = true;
        [DisplayName("Gallery Title")]
        public string GalleryTitle { get; set; } = "Our Gallery Title";
        [DisplayName("Gallery SubTitle")]
        public string GallerySubTitle { get; set; } = "Our Gallery Title";

        [DisplayName("Gallery Video ID")]
        public string GalleryVideoId { get; set; } = "";
        [DisplayName("Video Section Title")]
        public string VideoSectionTitle { get; set; } = "Experience Mumbai Like Never Before";


        [DisplayName("Place")]
		public bool Place { get; set; } = true;
		[DisplayName("Place Title")]
		public string PlaceTitle { get; set; } = "Our Places";
		[DisplayName("place SubTitle")]
		public string PlaceSubTitle { get; set; } = "Our Place Subtitle";


		[DisplayName("Feature Section")]
		public bool FeatureSection { get; set; } = true;
		[DisplayName("Feature Section Title")]
		public string FeatureSectionTitle { get; set; } = "Our Features";
		[DisplayName("Feature Section SubTitle")]
		public string FeatureSectionSubTitle { get; set; } = "Explore Amazing Features";


		[DisplayName("Services")]
        public bool Service { get; set; } = true;
        [DisplayName("Service Title")]
        public string ServiceTitle { get; set; } = "Our Service";
        [DisplayName("Service SubTitle")]
        public string ServiceSubTitle { get; set; } = "Our Service Subtitle";
        [DisplayName("Service Content")]
        public string ServiceContent { get; set; } = "Our Service Content";

        [DisplayName("Our Team")]
        public bool Team { get; set; } = true;
        [DisplayName("Our Team Title")]
        public string TeamTitle { get; set; } = "Our Team";
        [DisplayName("Our Team SubTitle")]
        public string TeamSubTitle { get; set; } = "Our Team SubTitle";



        [DisplayName("FAQ's")]
        public bool FAQs { get; set; } = true;
        [DisplayName("FAQ's Title")]
        public string FAQsTitle { get; set; } = "FAQ's";
        [DisplayName("FAQ's SubTitle")]
        public string FAQsSubTitle { get; set; } = "FAQ's SubTitle";




        [DisplayName("Latest Blog")]
        public bool Blog { get; set; } = true;
        [DisplayName("Latest Blog Title")]
        public string BlogTitle { get; set; } = "Latest Blog";
        [DisplayName("Latest Blog SubTitle")]
        public string BlogSubTitle { get; set; } = "Latest Blog SubTitle";



        [DisplayName("Our Testimonials")]
        public bool Testimonial { get; set; } = true;
        [DisplayName("Our Testimonials Title")]
        public string TestimonialTitle { get; set; } = "Our Testimonials Title";
        [DisplayName("Our Testimonials SubTitle")]
        public string TestimonialSubTitle { get; set; } = "Our Testimonials SubTitle";



        [DisplayName("Heading Font")]
        public string HeadingFont { get; set; } = "Montserrat";
        [DisplayName("Nav Font")]
        public string NavFont { get; set; } = "Montserrat";
        [DisplayName("Button Font")]
        public string ButtonFont { get; set; } = "Montserrat";
        [DisplayName("Footer Font")]
        public string FooterFont { get; set; } = "Montserrat";
        [DisplayName("Body Font")]
        public string BodyFont { get; set; } = "Montserrat";
        [DisplayName("Custom Font Name")]
        public string CustomFontName { get; set; } = "";

        [DisplayName("Primary Color")]
        public string PrimaryColor { get; set; } = "#f7971e";
        [DisplayName("Header Background Color")]
        public string HeaderBgColor { get; set; } = "#09425A";
        [DisplayName("Header Text Color")]
        public string HeaderTextColor { get; set; } = "#ffffff";
        [DisplayName("Header Hover Color")]
        public string HeaderHoverColor { get; set; } = "#ffbd30";
        [DisplayName("Mobile Nav Color")]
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

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}

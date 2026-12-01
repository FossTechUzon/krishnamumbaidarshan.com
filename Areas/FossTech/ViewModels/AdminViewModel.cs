using System.Collections.Generic;
using FossTech.Models;

namespace FossTech.Areas.FossTech.ViewModels
{
    public class AdminViewModel
    {
        public int Posts { get; set; }
        public int Messages { get; set; }
        public int Products { get; set; }
        public int Categories { get; set; }
        public int UniqueVisitors { get; set; }
        public int? TotalVisitors { get; set; }
        public int Orders { get; set; }
        public int Enquiry { get; set; }
        public int Reviews { get; set; }
        public int Testimonials { get; set; }
        public int Carts { get; set; }
        public int Category { get; set; }
        public int SubCategory { get; set; }
        public int Coupons { get; set; }
        public int Deals { get; set; }
        public int Blog { get; set; }
        public int CustomPages { get; set; }
        public int Tax { get; set; }
        public int Menu { get; set; }
        public int Users { get; set; }
        public int NewUsers { get; set; }
        public List<Order> RecentBookings { get; set; }

        // Today's summary statistics
        public int TodayBookingsCount { get; set; }
        public double TodayTotalAmount { get; set; }
        public int TodaySuccessCount { get; set; }
        public double TodaySuccessAmount { get; set; }
        public int TodayPassengersCount { get; set; }

        // Filtered view summary statistics
        public int FilteredBookingsCount { get; set; }
        public double FilteredTotalAmount { get; set; }
        public int FilteredSuccessCount { get; set; }
        public double FilteredSuccessAmount { get; set; }
        public int FilteredPendingCount { get; set; }
        public int FilteredPassengersCount { get; set; }

        public string CurrentFilter { get; set; } = "7days";
    }
}

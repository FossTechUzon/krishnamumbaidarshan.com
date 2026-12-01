using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using FossTech.Models.ProductModels;

namespace FossTech.Models
{
    public class Cart : ITimeStampedModel
    {
        public int Id { get; set; }

        
        public string Ip { get; set; }

        public int TravelRouteId { get; set; }
        public TravelRoute TravelRoute { get; set; }

        public bool IsAcBus { get; set; } // Indicates whether it's an AC bus or not
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime TravelDate { get; set; } // Date of traveling
        public string PickupPointId { get; set; } // Selected pickup point ID
        public bool IsBreakfastIncluded { get; set; } // Indicates if breakfast is included
        public string SelectedLunchId { get; set; } // Selected lunch preference ID
        public double SinglePrice { get; set; } // Total price for the booking
        public double TotalPrice { get; set; } // Total price for the booking
        public int NumberOfPassengers { get; set; } // Number of passengers

        public List<CartCoupon> CartCoupons { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}
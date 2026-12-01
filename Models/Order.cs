using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FossTech.Models.ProductModels;

namespace FossTech.Models
{
    public class Order : ITimeStampedModel
    {
        public int Id { get; set; }             
        public int? AddressId { get; set; }
        public virtual Address Address { get; set; }

        [Display(Name = "User Ip")]
        public string Ip { get; set; }

        [Display(Name = "Payment Id")]
        public string PaymentId { get; set; }
        [Display(Name = "Transaction Id")]
        public string TransactionId { get; set; }
        [Display(Name = "Payment Status")]
        public string PaymentStatus { get; set; }
        public double Amount { get; set; }
        public DateTime Date { get; set; }

        //public IEnumerable<OrderProduct> OrderProducts { get; set; }

        [NotMapped]
        [Display(Name = "Products")]
        public List<int> Products { get; set; }
        public double Tax { get; set; }
        public string CouponCode { get;  set; }
        public double CouponDiscount { get;  set; }

        public string Status { get; set; }
        public double Cod { get;  set; }
        public bool EmailSent { get; set; } = false;

        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
        public string NoofPickupPoint { get; set; } //travelroute
        public string Name { get; set; } // travelroute name

        public string Area { get; set; } //pickuppoint area
        public string Location { get; set; } //pickuppoint location
        public DateTime Time { get; set; } //pickuppoint time
        public double AcPrice { get; set; } //pickuppoint ac price
        public double NonAcPrice { get; set; } //pickuppoint non ac price
        public string DisplayText
        {
            get { return $"{Time.ToLongTimeString()} - {Area} - {Location}"; }
        }
        public int NumberOfPassengers { get; set; } // Number of passengers for the order   
        public string BusType { get; set; } // Ac /Non-Ac bus type
        public bool BreakfastIncluded { get; set; } // Indicates if breakfast is included in the order
        public DateTime TravelDate { get; set; }
        public string LunchName { get; set; }
        public string BreakfastName { get; set; }
    }
}
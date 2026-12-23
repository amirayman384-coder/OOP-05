using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05
{
    internal class ExpressShipment : Shipment, IInsurable
    {
        // Inherits from the abstract Shipment (which implements ITrackable now)
        // and implements EstimatedCost, PrintShipment() and IInsurable (8%).

        private decimal _extraFee;

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Extra fee cannot be negative.");
                _extraFee = value;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, string city, string street, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, city, street)
        {
            ExtraFee = extraFee;
            TrackingStatus = "Out For Delivery";
        }

        // 60 + 2 * 5 + 30 = 100
        public override decimal EstimatedCost => BaseCost + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }

        // 8% of EstimatedCost
        public decimal CalculateInsurance() => EstimatedCost * 0.08m;
    }
}
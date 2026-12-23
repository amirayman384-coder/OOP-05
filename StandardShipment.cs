using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05
{
    internal class StandardShipment : Shipment, IInsurable
    {
        // Inherits from the abstract Shipment (which implements ITrackable now)
        // and implements EstimatedCost, PrintShipment() and IInsurable (5%).

        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, string city, string street)
            : base(trackingCode, description, weight, deliveryFee, city, street)
        {
            TrackingStatus = "In Transit";
        }

        // 80 + 3 * 5 = 95
        public override decimal EstimatedCost => BaseCost;

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }

        // 5% of EstimatedCost
        public decimal CalculateInsurance() => EstimatedCost * 0.05m;
    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05
{
    internal class InternationalShipment : Shipment, IInsurable
    {
        // Inherits from the abstract Shipment (which implements ITrackable now)
        // and implements EstimatedCost, PrintShipment() and IInsurable (12%).

        private string _destinationCountry;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get => _destinationCountry;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Destination country cannot be empty.");
                _destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customs fee cannot be negative.");
                _customsFee = value;
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, string city, string street,
                                     string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, city, street)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
            TrackingStatus = "Delivered";
        }

        // 120 + 8 * 5 + 100 = 260
        public override decimal EstimatedCost => BaseCost + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost:0.##} EGP");
        }

        // 12% of EstimatedCost
        public decimal CalculateInsurance() => EstimatedCost * 0.12m;
    }
}
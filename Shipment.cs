using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05
{
    internal abstract partial class Shipment : ITrackable
    {
        // 9) Partial Shipment Class
        //    Main members, constructor, cost, printing, existing functionality.
        //    The tracking part is in Shipment.Tracking.cs.
        //
        // 4) Static Field
        //    TotalShipmentsCreated keeps the total number of Shipment objects.
        //    It is shared between all shipment objects.
        //
        // 5) Static Constructor
        //    Runs automatically once, before the first use of the class.
        //    It must not be called manually.

        public static int TotalShipmentsCreated;

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination;

        public string TrackingCode
        {
            get => _trackingCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.");
                _trackingCode = value;
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");
                _description = value;
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than zero.");
                _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination
        {
            get => _destination;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value), "Destination cannot be null.");
                _destination = value;
            }
        }

        protected Shipment(string trackingCode, string description, decimal weight,
                           decimal deliveryFee, string city, string street)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = new DeliveryAddress(city, street);

            TotalShipmentsCreated++;   // every new shipment increments the shared counter
        }

        // Shared part of the cost: delivery fee + weight * 5
        protected decimal BaseCost => DeliveryFee + Weight * 5;

        // Abstract members
        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();

        // 6) Static Method
        //    Called on the class itself: Shipment.GetTotalShipmentsCreated()
        public static int GetTotalShipmentsCreated() => TotalShipmentsCreated;

        // 1) Object Copying
        //    Shipment shipment2 = shipment1;  -> copies only the REFERENCE (same object).
        //    CopyShipment()                   -> creates a NEW object (an actual copy).
        public Shipment CopyShipment() => ShallowCopy();

        // 2) Shallow Copy
        //    MemberwiseClone() creates a new Shipment, but reference-type members
        //    (Destination) still point to the SAME DeliveryAddress object.
        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        // 3) Deep Copy
        //    A new Shipment AND a new DeliveryAddress.
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy._destination = new DeliveryAddress(_destination.City, _destination.Street);
            return copy;
        }

        // 10) Partial Method (implementation)
        //     The declaration is in Shipment.Tracking.cs, the implementation is here.
        //     Both belong to the same Shipment class, in different files.
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05
{
    internal class DeliveryCenter
    {
        private readonly List<Shipment> _shipments = new List<Shipment>();

        public void AddShipment(Shipment shipment)
        {
            if (shipment == null)
                throw new ArgumentNullException(nameof(shipment));
            _shipments.Add(shipment);
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            foreach (Shipment s in _shipments)
            {
                s.PrintShipment();
                Console.WriteLine();
                Console.WriteLine("------------------------------------------");
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (Shipment s in _shipments)
            {
                ITrackable trackable = s;
                Console.WriteLine(trackable.GetTrackingStatus());
            }
        }
    }
}
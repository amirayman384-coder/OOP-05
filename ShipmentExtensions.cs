using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05
{
    internal static class ShipmentExtensions
    {
        // 8) Extension Methods

        public static string GetSummary(this Shipment shipment)
        {
            string type = shipment.GetType().Name.Replace("Shipment", "");
            return $"{shipment.TrackingCode} | {type} | {shipment.Weight:0.##} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.TrackingStatus == "Delivered";
        }
    }
}
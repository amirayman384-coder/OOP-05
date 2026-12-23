using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05
{
    internal abstract partial class Shipment
    {
        // 9) Partial Shipment Class
        //    Tracking status and tracking-related functionality.
        //
        // 10) Partial Method
        //     Declare: partial void OnTrackingStatusChanged(string newStatus);
        //     Call it from UpdateTrackingStatus().

        partial void OnTrackingStatusChanged(string newStatus);

        public string TrackingStatus { get; protected set; } = "Ready";

        public string GetTrackingStatus()
        {
            if (TrackingStatus == "Delivered")
                return $"Shipment {TrackingCode} has been Delivered.";

            return $"Shipment {TrackingCode} is {TrackingStatus}.";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                throw new ArgumentException("Tracking status cannot be empty.");

            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }
    }
}
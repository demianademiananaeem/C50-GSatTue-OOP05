using AssignmentOop3;
using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOop5
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            if (shipment != null && shipment is ITrackable trackable)
                return $"{shipment.TrackingCode} | {shipment.GetType().ToString()} | {shipment.Weight} KG | {trackable.GetTrackingStatus()} ";
            return "Not Allow";
        }
        public static bool IsDelivered(this Shipment shipment) 
        {
            if(shipment != null && shipment is ITrackable trackable)
            {
                return trackable.GetTrackingStatus().Contains("Delivered",StringComparison.OrdinalIgnoreCase) ;
            }
            return false ;
        }
    }
}

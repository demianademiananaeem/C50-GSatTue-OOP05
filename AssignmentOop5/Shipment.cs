using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOop5
{
    internal abstract partial class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;
       
        public static int TotalShipmentsCreated;
        public string TrackingCode
        {
            get { return trackingCode; }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value)) description = value;
                else description = "Unknown";
            }
        }
        public decimal Weight
        {
            get { return weight; }
            set { if (value > 0) weight = value; }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set { if (value >= 0) deliveryFee = value; }
        }
        public DeliveryAddress Destination { get; set; }
        public abstract decimal EstimatedCost { get; }
        static Shipment()
        {
            TotalShipmentsCreated=0;
            Console.WriteLine("Shipment System Initialized");
        }
        public Shipment(string trackingCode)
        {
            this.trackingCode = !string.IsNullOrWhiteSpace(trackingCode) ? trackingCode : "1A";
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Cairo", "Unknown", 0);
            TotalShipmentsCreated++;
        }
      
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber)
        {
            this.trackingCode = !string.IsNullOrWhiteSpace(trackingCode) ? trackingCode : "1A";
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = new DeliveryAddress(city, street, buildingNumber);
            TotalShipmentsCreated++;
        }
        public bool UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
                return true;
            }
            return false;
        }
        public bool UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
                return true;
            }
            return false;
        }
        public bool UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight > 0)
            {
                Weight = newWeight + extraPackingWeight;
                return true;
            }
            return false;
        }
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
        public abstract void PrintShipment();

        public abstract Shipment CopyShipment();

        public abstract Shipment ShallowCopy();

        public abstract Shipment DeepCopy();
     
    }
}

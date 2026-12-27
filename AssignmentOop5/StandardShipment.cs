
using AssignmentOop5;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace AssignmentOop3
{
    internal class StandardShipment : Shipment ,ITrackable ,IInsurable
    {
        public StandardShipment(string trackingCode) : base(trackingCode)
        {
        }
        public StandardShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, string city, string street, int buildingNumber) :
            base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {

        }

        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5); } }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        public override Shipment CopyShipment()
        {
            return new StandardShipment(
                TrackingCode,
                Description,
                Weight,
                DeliveryFee,
                Destination.City,
                Destination.Street,
                Destination.BuildingNumber
                );
        }

        public override Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination=new DeliveryAddress(Destination.City,
                Destination.Street,Destination.BuildingNumber);
            return copy;
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready";
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"------Standard Shipment---------");
            Console.WriteLine($"TrackingCode: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"DeliveryFee: {DeliveryFee}");
            Console.WriteLine($"Address: {Destination.GetFullAddress()}");
            Console.WriteLine($"cost: {EstimatedCost}");
        }

        public override Shipment ShallowCopy()
        {
            return(Shipment)MemberwiseClone();
        }
    }
}

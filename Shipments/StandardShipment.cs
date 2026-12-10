using System;

namespace SmartDeliveryManagementSystem
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress address)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
        }

        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee)
            : base(trackingCode, description, weight, deliveryFee)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintShipment();
        }
    }
}
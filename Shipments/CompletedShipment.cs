using System;

namespace SmartDeliveryManagementSystem
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress address)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            base.PrintShipment();
        }
    }
}
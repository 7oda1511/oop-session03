using System;

namespace SmartDeliveryManagementSystem
{
    internal sealed class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress address, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, address, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"Priority Customs Report [{TrackingCode}] -> Fast-Track to {DestinationCountry}, Fee: {CustomsFee} EGP");
        }
    }
}
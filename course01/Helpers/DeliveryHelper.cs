using System;

namespace SmartDeliveryManagementSystem
{
    internal static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment is null)
                return;

            shipment.PrintShipment();
        }
    }
}
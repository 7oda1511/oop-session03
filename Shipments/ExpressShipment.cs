using System;

namespace SmartDeliveryManagementSystem
{
    internal class ExpressShipment : Shipment
    {
        public decimal ExtraFee { get; set; }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + ExtraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress address, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
            if (extraFee < 0m)
                throw new ArgumentOutOfRangeException(nameof(extraFee), "Extra fee cannot be negative");

            ExtraFee = extraFee;
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee)
        {
            if (extraFee < 0m)
                throw new ArgumentOutOfRangeException(nameof(extraFee), "Extra fee cannot be negative");

            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
using System;

namespace SmartDeliveryManagementSystem
{
    internal class InternationalShipment : Shipment
    {
        public string DestinationCountry { get; set; } = default!;
        public decimal CustomsFee { get; set; }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + CustomsFee;

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress address, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
            if (string.IsNullOrWhiteSpace(destinationCountry))
                throw new ArgumentException("Destination country is required", nameof(destinationCountry));
            if (customsFee < 0m)
                throw new ArgumentOutOfRangeException(nameof(customsFee), "Customs fee cannot be negative");

            DestinationCountry = destinationCountry.Trim();
            CustomsFee = customsFee;
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee)
        {
            if (string.IsNullOrWhiteSpace(destinationCountry))
                throw new ArgumentException("Destination country is required", nameof(destinationCountry));
            if (customsFee < 0m)
                throw new ArgumentOutOfRangeException(nameof(customsFee), "Customs fee cannot be negative");

            DestinationCountry = destinationCountry.Trim();
            CustomsFee = customsFee;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report [{TrackingCode}] -> Country: {DestinationCountry}, Fee: {CustomsFee} EGP");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Description        : {Description}");
            Console.WriteLine($"Weight             : {Weight} KG");
            Console.WriteLine($"Delivery Fee       : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee        : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        }
    }
}
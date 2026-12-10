using System;

namespace SmartDeliveryManagementSystem
{
    internal struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public string BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, string buildingNumber)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City is required", nameof(city));
            if (string.IsNullOrWhiteSpace(street))
                throw new ArgumentException("Street is required", nameof(street));
            if (string.IsNullOrWhiteSpace(buildingNumber))
                throw new ArgumentException("Building number is required", nameof(buildingNumber));

            City = city.Trim();
            Street = street.Trim();
            BuildingNumber = buildingNumber.Trim();
        }

        public override string ToString()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }
}
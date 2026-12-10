using System;

namespace SmartDeliveryManagementSystem
{
    internal class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            if (driverId <= 0)
                throw new ArgumentOutOfRangeException(nameof(driverId), "Driver ID must be positive");
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name is required", nameof(fullName));
            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Phone number is required", nameof(phoneNumber));

            DriverId = driverId;
            FullName = fullName.Trim();
            PhoneNumber = phoneNumber.Trim();
        }

        public override string ToString()
        {
            return $"{FullName} (ID: {DriverId}, Phone: {PhoneNumber})";
        }
    }
}
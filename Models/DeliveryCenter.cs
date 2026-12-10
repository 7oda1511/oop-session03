using System;

namespace SmartDeliveryManagementSystem
{
    internal class DeliveryCenter
    {
        private const int MaxCapacity = 20;
        private readonly Shipment?[] _shipments = new Shipment?[MaxCapacity];
        private int _count;

        public string CenterName { get; set; } = default!;
        public Driver? Driver { get; set; }
        public int Count => _count;

        public DeliveryCenter(string centerName)
        {
            if (string.IsNullOrWhiteSpace(centerName))
                throw new ArgumentException("Center name is required", nameof(centerName));

            CenterName = centerName.Trim();
        }

        public Shipment? this[int index]
        {
            get => (index >= 0 && index < _count) ? _shipments[index] : null;
            set
            {
                if (index >= 0 && index < _count && value is not null)
                    _shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i] is not null &&
                        _shipments[i]!.TrackingCode.Equals(trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        return _shipments[i];
                    }
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment is null || _count >= MaxCapacity)
                return false;

            if (this[shipment.TrackingCode] is not null)
                return false;

            _shipments[_count++] = shipment;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i] is not null &&
                    _shipments[i]!.TrackingCode.Equals(trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < _count - 1; j++)
                        _shipments[j] = _shipments[j + 1];

                    _shipments[--_count] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("Delivery Center");
            if (Driver is not null)
                Console.WriteLine($"Driver: {Driver.FullName}");

            Console.WriteLine();

            for (int i = 0; i < _count; i++)
            {
                _shipments[i]?.PrintShipment();
                Console.WriteLine();
            }
        }
    }
}
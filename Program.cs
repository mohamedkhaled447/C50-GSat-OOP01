namespace C50_GSat_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using System;

namespace SmartDeliveryManagementSystem
    {
        public struct DeliveryAddress
        {
            public string City;
            public string Street;
            public int BuildingNumber;

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                City = city;
                Street = street;
                BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
            {
                return $"{BuildingNumber} {Street}, {City}";
            }
        }

        public struct Shipment
        {
            private string _trackingCode;
            private string _description;
            private double _weight;
            private decimal _deliveryFee;

            public string TrackingCode
            {
                get { return _trackingCode; }
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        _trackingCode = value;
                    }
                }
            }

            public string Description
            {
                get { return _description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        _description = value;
                    }
                }
            }

            public double Weight
            {
                get { return _weight; }
                set
                {
                    if (value > 0)
                    {
                        _weight = value;
                    }
                }
            }

            public decimal DeliveryFee
            {
                get { return _deliveryFee; }
                private set
                {
                    if (value > 0)
                    {
                        _deliveryFee = value;
                    }
                }
            }

            public DeliveryAddress Destination { get; set; }

            public decimal EstimatedCost
            {
                get { return DeliveryFee + ((decimal)Weight * 5m); }
            }

            public Shipment(string trackingCode)
            {
                _trackingCode = !string.IsNullOrWhiteSpace(trackingCode) ? trackingCode : "TRK-DEFAULT";
                _description = "Unknown";
                _weight = 1;
                _deliveryFee = 50m;
                Destination = new DeliveryAddress("Unknown", "Unknown", 0);
            }

            public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
            {
                _trackingCode = !string.IsNullOrWhiteSpace(trackingCode) ? trackingCode : "TRK-DEFAULT";
                _description = !string.IsNullOrWhiteSpace(description) ? description : "Unknown";
                _weight = weight > 0 ? weight : 1;
                _deliveryFee = deliveryFee > 0 ? deliveryFee : 50m;
                Destination = destination;
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                {
                    DeliveryFee = newFee;
                }
            }

            public void PrintShipment()
            {
                Console.WriteLine($"---Tracking Code: {TrackingCode}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight} KG");
                Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
                Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            }
        }

        public struct DeliveryCenter
        {
            private Shipment[] _shipments;
            private int _count;

            private void EnsureInitialized()
            {
                if (_shipments == null)
                {
                    _shipments = new Shipment[10];
                    _count = 0;
                }
            }

            public Shipment this[int index]
            {
                get
                {
                    if (_shipments != null && index >= 0 && index < _count)
                    {
                        return _shipments[index];
                    }
                    return default;
                }
                set
                {
                    if (_shipments != null && index >= 0 && index < _count)
                    {
                        _shipments[index] = value;
                    }
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    if (_shipments != null && !string.IsNullOrWhiteSpace(trackingCode))
                    {
                        for (int i = 0; i < _count; i++)
                        {
                            if (_shipments[i].TrackingCode == trackingCode)
                            {
                                return _shipments[i];
                            }
                        }
                    }
                    return default;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                EnsureInitialized();

                if (_count >= _shipments.Length)
                {
                    return false;
                }

                _shipments[_count] = shipment;
                _count++;
                return true;
            }

            public int Count
            {
                get { return _count; }
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                DeliveryCenter center = new DeliveryCenter();

                for (int i = 1; i <= 3; i++)
                {
                    Console.WriteLine($"Enter Shipment {i} Data");

                    Console.Write("Tracking Code: ");
                    string trackingCode = Console.ReadLine() ?? string.Empty;

                    Console.Write("Description: ");
                    string description = Console.ReadLine() ?? string.Empty;

                    Console.Write("Weight: ");
                    double.TryParse(Console.ReadLine(), out double weight);

                    Console.Write("Delivery Fee: ");
                    decimal.TryParse(Console.ReadLine(), out decimal deliveryFee);

                    Console.Write("City: ");
                    string city = Console.ReadLine() ?? string.Empty;

                    Console.Write("Street: ");
                    string street = Console.ReadLine() ?? string.Empty;

                    Console.Write("Building Number: ");
                    int.TryParse(Console.ReadLine(), out int buildingNumber);

                    DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                    Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, address);

                    if (center.AddShipment(shipment))
                    {
                        Console.WriteLine("Shipment added successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Delivery center is full.");
                    }

                    Console.WriteLine();
                }

                Console.WriteLine("--- All Shipments ---");
                for (int i = 0; i < center.Count; i++)
                {
                    center[i].PrintShipment();
                    Console.WriteLine();
                }

                Console.Write("Enter a tracking code to search: ");
                string searchCode = Console.ReadLine() ?? string.Empty;

                Shipment foundShipment = center[searchCode];
                if (!string.IsNullOrEmpty(foundShipment.TrackingCode))
                {
                    Console.WriteLine($"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}");
                }
                else
                {
                    Console.WriteLine("Shipment not found.");
                }

                Console.WriteLine();

                Console.WriteLine("--- Struct Copy Test ---");
                DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
                DeliveryAddress copiedAddress = originalAddress;

                copiedAddress.Street = "Makram Ebeid Street";
                copiedAddress.BuildingNumber = 20;

                Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}");
                Console.WriteLine($"Copied Address: {copiedAddress.GetFullAddress()}");
            }
        }
    }






















































}
    }
}

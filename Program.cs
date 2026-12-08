using System;

namespace SmartDeliverySystem
{ 
    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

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
     
    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }
     
    public class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get => _trackingCode;
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
                else if (string.IsNullOrWhiteSpace(_trackingCode))
                    _trackingCode = "UNKNOWN-CODE";
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
                else if (string.IsNullOrWhiteSpace(_description))
                    _description = "Unknown";
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value > 0)
                    _weight = value;
                else if (_weight <= 0)
                    _weight = 1m;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
                else if (_deliveryFee <= 0)
                    _deliveryFee = 50m;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5m);

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1m, 50m, new DeliveryAddress("Cairo", "Main Street", 1))
        {
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }
         
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
     
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode) : base(trackingCode) { }

        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintShipment();
        }
    }
     
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + ExtraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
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
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
     
    public class InternationalShipment : Shipment
    {
        private string _destinationCountry;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get => _destinationCountry;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
                else if (string.IsNullOrWhiteSpace(_destinationCountry))
                    _destinationCountry = "Unknown Country";
            }
        }

        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + CustomsFee;

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report -> Tracking: {TrackingCode}, Country: {DestinationCountry}, Customs Fee: {CustomsFee} EGP");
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
            Console.WriteLine($"Destination        : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        }
    }
     
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY SEALED REPORT] Tracking: {TrackingCode}, Country: {DestinationCountry}, Customs Fee: {CustomsFee} EGP");
        }
    }
     
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }
     
    public class DeliveryCenter
    {
        private readonly Shipment[] _shipments = new Shipment[20];

        public string CenterName { get; set; }
        public Driver Driver { get; set; }

        public DeliveryCenter()
        {
            CenterName = "Main Center";
        }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                    return null;
                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] != null &&
                        _shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                    {
                        return _shipments[i];
                    }
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null &&
                    _shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine($"Delivery Center: {CenterName}");
            if (Driver != null)
                Console.WriteLine($"Driver: {Driver.FullName}");
            Console.WriteLine("==========================================");

            foreach (Shipment shipment in _shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine("------------------------------------------");
                }
            }
        }
    }
     
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment != null)
                shipment.PrintShipment();
        }
    }
     
    internal class Program
    {
        static void Main(string[] args)
        { 
            Console.WriteLine("--- StructCopyTest ---");
            DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copiedAddress = originalAddress;
            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}");
            Console.WriteLine($"Copied Address  : {copiedAddress.GetFullAddress()}\n");
             
            Driver driver = new Driver(101, "Ahmed Mohamed", "01012345678");
            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            center.Driver = driver;

            StandardShipment s1 = new StandardShipment("SH001", "Laptop", 3m, 80m, new DeliveryAddress("Cairo", "Tahrir", 15));
            ExpressShipment s2 = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, new DeliveryAddress("Giza", "Dokki", 10), 30m);
            InternationalShipment s3 = new InternationalShipment("SH003", "Television", 8m, 120m, new DeliveryAddress("Berlin", "Main St", 5), "Germany", 100m);

            if (center.AddShipment(s1)) Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(s2)) Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(s3)) Console.WriteLine("Shipment Added Successfully.");
            Console.WriteLine();
             
            center.PrintAllShipments();
             
            Console.WriteLine("\nPrinting Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(s1);
            Console.WriteLine("------------------------------------------");
            DeliveryHelper.PrintShipmentDetails(s2);
            Console.WriteLine("------------------------------------------");
            DeliveryHelper.PrintShipmentDetails(s3);
             
            Console.WriteLine("\nUpdating Weight.");
            Console.WriteLine($"Original Weight: {s1.Weight} KG");
            s1.UpdateWeight(5m);
            Console.WriteLine($"Updated Weight: {s1.Weight} KG");
            s1.UpdateWeight(5m, 0.5m);
            Console.WriteLine($"Updated Weight After Packing: {s1.Weight} KG");
             
            Console.WriteLine("\nPrinting Using Shipment []");
            Shipment[] mixedShipments = { s1, s2, s3 };
            foreach (Shipment item in mixedShipments)
            {
                item.PrintShipment();
                Console.WriteLine("------------------------------------------");
            }
             
            Shipment found = center["SH001"];
            if (found != null)
                Console.WriteLine($"\nSearched & Found: {found.TrackingCode} - {found.Description}");

            if (center.RemoveShipment("SH002"))
                Console.WriteLine("Shipment Removed Successfully.");

            Console.WriteLine("\nRemaining Shipments");
            Console.WriteLine("==========================================");
            for (int i = 0; i < 20; i++)
            {
                if (center[i] != null)
                    Console.WriteLine($"Tracking Code: {center[i].TrackingCode}");
            }

            CompletedShipment completed = new CompletedShipment("SH004", "Books", 1m, 40m, new DeliveryAddress("Alex", "Corniche", 2));
            PriorityInternationalShipment priorityIntl = new PriorityInternationalShipment("SH005", "Medical Device", 4m, 150m, new DeliveryAddress("Paris", "Rue 1", 9), "France", 200m);
            Console.WriteLine();
            priorityIntl.GenerateCustomsReport();
        }
    }
}
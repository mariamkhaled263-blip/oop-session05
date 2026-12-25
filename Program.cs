
/*
 * ASSIGNMENT 05 - THEORETICAL QUESTIONS
 * =========================================================
 *
 * Q1: Object Copying
 *
 * a) Assigning one object variable to another copies the
 *    reference. Both variables point to the same object.
 *
 * b) No, assigning an object does not create a new object.
 *
 * c) Copying a reference means sharing the same object.
 *    Copying an object creates a separate object.
 *
 *
 * Q2: Shallow Copy vs Deep Copy
 *
 * a) Shallow Copy creates a new object but copies the
 *    references of reference-type members.
 *
 * b) Deep Copy creates a new object and independent copies
 *    of its reference-type members.
 *
 * c) In Shallow Copy, reference-type members refer to
 *    the same objects.
 *
 * d) In Deep Copy, reference-type members refer to
 *    separate objects.
 *
 * e) Deep Copy is safer when modifying copied data should
 *    not affect the original object.
 *
 *
 * Q3: Static Members
 *
 * a) A static field belongs to the class and is shared
 *    between all objects. An instance field belongs to
 *    each individual object.
 *
 * b) A static method belongs to the class. It cannot
 *    directly access instance members.
 *
 * c) A static constructor initializes static members.
 *    It executes automatically once before the class
 *    is first used.
 *
 * d) A static class contains only static members.
 *    We cannot create an object from a static class.
 *
 *
 * Q4: Extension Methods
 *
 * a) An Extension Method adds functionality to an
 *    existing type without modifying its original class.
 *
 * b) The keyword "this" is used in its first parameter.
 *
 * c) Extension methods must be declared inside a static class.
 *
 * d) No, extension methods cannot directly access
 *    private members of the extended class.
 *
 *
 * Q5: Partial Classes and Partial Methods
 *
 * a) A Partial Class allows one class to be divided
 *    into multiple files using the partial keyword.
 *
 * b) Developers split classes into multiple files to
 *    organize code and improve readability.
 *
 * c) A Partial Method is declared in one part of a
 *    partial class and implemented in another part.
 *
 * d) If a private void partial method has no implementation,
 *    its declaration and calls are removed by the compiler.
 */


using System;
using System.Globalization;

namespace SmartDelivery
{
   

    public class DeliveryAddress
    {
        public string Country { get; }
        public string City { get; set; }
        public string Street { get; }

        public DeliveryAddress(string country, string city, string street)
        {
            Country = Guard.Text(country, nameof(country));
            City = Guard.Text(city, nameof(city));
            Street = Guard.Text(street, nameof(street));
        }

        public override string ToString()
        {
            return $"{Street}, {City}, {Country}";
        }
    }


    // Shared validation rules

    internal static class Guard
    {
        public static string Text(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    $"{name} cannot be empty.", name);

            return value;
        }

        public static decimal Positive(decimal value, string name)
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(
                    name, $"{name} must be greater than zero.");

            return value;
        }

        public static decimal NotNegative(decimal value, string name)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(
                    name, $"{name} cannot be negative.");

            return value;
        }
    }


    // Interface 1

    public interface ITrackable
    {
        string GetTrackingStatus();
    }


    // Interface 2

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }


    public abstract partial class Shipment
    {
        protected const decimal RatePerKg = 10m;

        private string _description = "";
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination = null!;

        // Assignment 05 - Static field

        public static int TotalShipmentsCreated;


        // Assignment 05 - Static constructor

        static Shipment()
        {
            TotalShipmentsCreated = 0;

            Console.WriteLine("Shipment System Initialized");
        }


        // Existing properties

        public string TrackingCode { get; }

        public string Description
        {
            get => _description;

            set => _description =
                Guard.Text(value, nameof(Description));
        }

        public decimal Weight
        {
            get => _weight;

            set => _weight =
                Guard.Positive(value, nameof(Weight));
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;

            set => _deliveryFee =
                Guard.NotNegative(value, nameof(DeliveryFee));
        }

        public DeliveryAddress Destination
        {
            get => _destination;

            set => _destination =
                value ?? throw new ArgumentNullException(nameof(Destination));
        }


        // Assignment 05 - Tracking status

        private string _trackingStatus = "Pending";


        // Constructor

        protected Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            TrackingCode = Guard.Text(
                trackingCode, nameof(trackingCode));

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;

            // Increment counter whenever a shipment is created

            TotalShipmentsCreated++;
        }


        // Existing abstract members

        public abstract decimal EstimatedCost { get; }

        public abstract void PrintShipment();


        // Assignment 05 - Object Copying

        public Shipment CopyShipment()
        {
            return DeepCopy();
        }


        // Assignment 05 - Shallow Copy

        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }


        // Assignment 05 - Deep Copy

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();

            copy.Destination = new DeliveryAddress(
                Destination.Country,
                Destination.City,
                Destination.Street);

            return copy;
        }


        // Assignment 05 - Static Method

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }


        // Initial tracking status

        protected void SetInitialTrackingStatus(string status)
        {
            _trackingStatus = status;
        }


        // Get current tracking status

        protected string GetCurrentTrackingStatus()
        {
            return _trackingStatus;
        }
    }


    public abstract partial class Shipment
    {
        // Update tracking status

        public void UpdateTrackingStatus(string newStatus)
        {
            _trackingStatus = Guard.Text(
                newStatus, nameof(newStatus));

            OnTrackingStatusChanged(_trackingStatus);
        }


        // Partial method declaration

        partial void OnTrackingStatusChanged(string newStatus);
    }


    public abstract partial class Shipment
    {
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine(
                "Tracking status changed to: " + newStatus);
        }
    }


    // =====================================================
    // STANDARD SHIPMENT
    // =====================================================

    public class StandardShipment :
        Shipment, ITrackable, IInsurable
    {
        public StandardShipment(
            string code,
            string description,
            decimal weight,
            decimal fee,
            DeliveryAddress destination)
            : base(code, description, weight, fee, destination)
        {
            SetInitialTrackingStatus("Ready");
        }


        public override decimal EstimatedCost =>
            DeliveryFee + Weight * RatePerKg;


        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment\n");

            Console.WriteLine($"Tracking Code : {TrackingCode}");

            Console.WriteLine($"Description   : {Description}");

            Console.WriteLine(
                $"Estimated Cost: {EstimatedCost:0.##} EGP");
        }


        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is {GetCurrentTrackingStatus()}.";
        }


        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }


    // =====================================================
    // EXPRESS SHIPMENT
    // =====================================================

    public class ExpressShipment :
        Shipment, ITrackable, IInsurable
    {
        public decimal ExtraFee { get; }


        public ExpressShipment(
            string code,
            string description,
            decimal weight,
            decimal fee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(code, description, weight, fee, destination)
        {
            ExtraFee = Guard.NotNegative(
                extraFee, nameof(extraFee));

            SetInitialTrackingStatus("Out for Delivery");
        }


        public override decimal EstimatedCost =>
            DeliveryFee + Weight * RatePerKg + ExtraFee;


        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment\n");

            Console.WriteLine($"Tracking Code : {TrackingCode}");

            Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");

            Console.WriteLine(
                $"Estimated Cost: {EstimatedCost:0.##} EGP");
        }


        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is {GetCurrentTrackingStatus()}.";
        }


        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }


    // =====================================================
    // INTERNATIONAL SHIPMENT
    // =====================================================

    public class InternationalShipment :
        Shipment, ITrackable, IInsurable
    {
        public decimal CustomsFee { get; }


        public InternationalShipment(
            string code,
            string description,
            decimal weight,
            decimal fee,
            DeliveryAddress destination,
            decimal customsFee)
            : base(code, description, weight, fee, destination)
        {
            CustomsFee = Guard.NotNegative(
                customsFee, nameof(customsFee));

            SetInitialTrackingStatus("Delivered");
        }


        public override decimal EstimatedCost =>
            DeliveryFee + Weight * RatePerKg + CustomsFee;


        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment\n");

            Console.WriteLine($"Tracking Code       : {TrackingCode}");

            Console.WriteLine(
                $"Destination Country : {Destination.Country}");

            Console.WriteLine(
                $"Estimated Cost      : {EstimatedCost:0.##} EGP");
        }


        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is {GetCurrentTrackingStatus()}.";
        }


        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }


    // =====================================================
    // DELIVERY REPORT
    // =====================================================

    public class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }


        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine(
                $"{shipment.CalculateInsurance():F2} EGP");
        }
    }


    // =====================================================
    // DELIVERY CENTER
    // =====================================================

    public class DeliveryCenter
    {
        private readonly Shipment[] _shipments =
            new Shipment[100];


        public int Count { get; private set; }


        public Shipment this[int index] =>
            index >= 0 && index < Count
                ? _shipments[index]
                : throw new ArgumentOutOfRangeException(nameof(index));


        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || Count == _shipments.Length)
                return false;


            // Tracking codes must be unique

            for (int i = 0; i < Count; i++)
            {
                if (_shipments[i].TrackingCode ==
                    shipment.TrackingCode)
                {
                    return false;
                }
            }


            _shipments[Count++] = shipment;

            return true;
        }


        public void PrintAllShipments()
        {
            for (int i = 0; i < Count; i++)
            {
                _shipments[i].PrintShipment();

                if (i < Count - 1)
                {
                    Console.WriteLine(
                        "\n------------------------------------------\n");
                }
            }
        }


        public void PrintTrackingStatuses()
        {
            DeliveryReport report = new DeliveryReport();

            for (int i = 0; i < Count; i++)
            {
                if (_shipments[i] is ITrackable trackable)
                {
                    report.PrintShipment(trackable);

                    Console.WriteLine();
                }
            }
        }
    }


    // =====================================================
    // ASSIGNMENT 05 - STATIC CLASS
    // =====================================================

    public static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine(
                "==========================================");
        }


        public static void PrintSystemTitle()
        {
            PrintSeparator();

            Console.WriteLine("Delivery Center");

            PrintSeparator();
        }
    }


    // =====================================================
    // ASSIGNMENT 05 - EXTENSION METHODS
    // =====================================================

    public static class ShipmentExtensions
    {
        // GetSummary Extension Method

        public static string GetSummary(this Shipment shipment)
        {
            string shipmentType = shipment.GetType().Name
                .Replace("Shipment", "");

            string status = shipment is ITrackable trackable
                ? trackable.GetTrackingStatus()
                : "Unknown";

            return $"{shipment.TrackingCode} | " +
                   $"{shipmentType} | " +
                   $"{shipment.Weight:0.##} KG | " +
                   $"{status}";
        }


        // IsDelivered Extension Method

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment is ITrackable trackable &&
                   trackable.GetTrackingStatus().EndsWith(
                       "Delivered.",
                       StringComparison.Ordinal);
        }
    }


    // =====================================================
    // MAIN PROGRAM
    // =====================================================

    public static class Program
    {
        private const string Line =
            "==========================================";


        public static void Main()
        {
            CultureInfo.CurrentCulture =
                CultureInfo.InvariantCulture;


            // =============================================
            // ASSIGNMENT 04 - CREATING SHIPMENTS
            // =============================================

            var standard = new StandardShipment(
                "SH001",
                "Laptop",
                2.5m,
                70m,
                new DeliveryAddress(
                    "Egypt", "Cairo", "Tahrir Street"));


            var express = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2m,
                50m,
                new DeliveryAddress(
                    "Egypt", "Alexandria", "Corniche Road"),
                30m);


            var international = new InternationalShipment(
                "SH003",
                "Documents",
                5m,
                150m,
                new DeliveryAddress(
                    "Germany", "Berlin", "Main Street"),
                60m);


            // =============================================
            // ASSIGNMENT 04 - DELIVERY CENTER
            // =============================================

            var center = new DeliveryCenter();

            center.AddShipment(standard);

            center.AddShipment(express);

            center.AddShipment(international);


            // =============================================
            // ASSIGNMENT 04 - PRINT ALL SHIPMENTS
            // =============================================

            Console.WriteLine(Line);

            Console.WriteLine("Delivery Center");

            Console.WriteLine(Line + "\n");

            center.PrintAllShipments();


            // =============================================
            // ASSIGNMENT 04 - TRACKING STATUSES
            // =============================================

            Console.WriteLine("\n" + Line + "\n");

            Console.WriteLine("Tracking Status\n");

            center.PrintTrackingStatuses();


            // =============================================
            // ASSIGNMENT 04 - INSURANCE
            // =============================================

            var report = new DeliveryReport();

            Console.WriteLine(Line + "\n");

            Console.WriteLine("Insurance\n");


            Console.Write("Standard Shipment Insurance : ");

            report.PrintInsurance(standard);


            Console.Write("\nExpress Shipment Insurance : ");

            report.PrintInsurance(express);


            Console.Write("\nInternational Shipment Insurance : ");

            report.PrintInsurance(international);


            Console.WriteLine("\n" + Line + "\n");

            Console.WriteLine(
                "Interface Polymorphism Demonstrated Successfully.");


            // =============================================
            // ASSIGNMENT 04 - INTERFACE ARRAYS
            // =============================================

            Console.WriteLine("\n" + Line + "\n");

            Console.WriteLine("ITrackable[] Array\n");

            ITrackable[] trackables =
            {
                standard,
                express,
                international
            };


            foreach (ITrackable item in trackables)
            {
                report.PrintShipment(item);
            }


            Console.WriteLine("\nIInsurable[] Array\n");

            IInsurable[] insurables =
            {
                standard,
                express,
                international
            };


            foreach (IInsurable item in insurables)
            {
                report.PrintInsurance(item);
            }


            // =============================================
            // ASSIGNMENT 05 - STATIC COUNTER
            // =============================================

            Console.WriteLine("\n" + Line + "\n");

            Console.WriteLine(
                "Total Shipments Created : " +
                Shipment.GetTotalShipmentsCreated());


            // =============================================
            // ASSIGNMENT 05 - OBJECT COPYING
            // =============================================

            Console.WriteLine("\n" + Line);

            Console.WriteLine("Object Copying");

            Console.WriteLine(Line);


            // Reference Assignment

            Shipment shipment2 = standard;

            Console.WriteLine(
                "Original Shipment : " + standard.TrackingCode);

            Console.WriteLine(
                "Assigned Shipment : " + shipment2.TrackingCode);


            Console.WriteLine(
                "\nSame Object : " +
                ReferenceEquals(standard, shipment2));


            // Actual Object Copy

            Shipment copiedShipment = standard.CopyShipment();

            Console.WriteLine(
                "Actual Copy Is Same Object : " +
                ReferenceEquals(standard, copiedShipment));


            // =============================================
            // ASSIGNMENT 05 - SHALLOW COPY
            // =============================================

            Console.WriteLine("\n" + Line);

            Console.WriteLine("Shallow Copy");

            Console.WriteLine(Line);


            Shipment shallowCopy = standard.ShallowCopy();


            Console.WriteLine(
                "Original Address : " + standard.Destination.City);

            Console.WriteLine(
                "Copied Address   : " + shallowCopy.Destination.City);


            Console.WriteLine("\nChanging copied shipment address...");


            shallowCopy.Destination.City = "Giza";


            Console.WriteLine(
                "\nOriginal Address : " + standard.Destination.City);

            Console.WriteLine(
                "Copied Address   : " + shallowCopy.Destination.City);


            Console.WriteLine(
                "\nSame DeliveryAddress Object : " +
                ReferenceEquals(
                    standard.Destination,
                    shallowCopy.Destination));


            // =============================================
            // ASSIGNMENT 05 - DEEP COPY
            // =============================================

            Console.WriteLine("\n" + Line);

            Console.WriteLine("Deep Copy");

            Console.WriteLine(Line);


            // Reset original address

            standard.Destination.City = "Cairo";


            Shipment deepCopy = standard.DeepCopy();


            Console.WriteLine(
                "Original Address : " + standard.Destination.City);

            Console.WriteLine(
                "Copied Address   : " + deepCopy.Destination.City);


            Console.WriteLine("\nChanging copied shipment address...");


            deepCopy.Destination.City = "Giza";


            Console.WriteLine(
                "\nOriginal Address : " + standard.Destination.City);

            Console.WriteLine(
                "Copied Address   : " + deepCopy.Destination.City);


            Console.WriteLine(
                "\nSame DeliveryAddress Object : " +
                ReferenceEquals(
                    standard.Destination,
                    deepCopy.Destination));


            // =============================================
            // ASSIGNMENT 05 - EXTENSION METHODS
            // =============================================

            Console.WriteLine("\n" + Line);

            Console.WriteLine("Extension Methods");

            Console.WriteLine(Line);


            Console.WriteLine(standard.GetSummary());

            Console.WriteLine(express.GetSummary());

            Console.WriteLine(international.GetSummary());


            Console.WriteLine();


            Console.WriteLine(
                "SH001 Is Delivered : " +
                standard.IsDelivered());


            Console.WriteLine(
                "SH003 Is Delivered : " +
                international.IsDelivered());


            // =============================================
            // ASSIGNMENT 05 - TRACKING UPDATE
            // =============================================

            Console.WriteLine("\n" + Line);

            Console.WriteLine("Tracking Status");

            Console.WriteLine(Line);


            express.UpdateTrackingStatus("Out For Delivery");


            // =============================================
            // ASSIGNMENT 05 - STATIC UTILITIES
            // =============================================

            Console.WriteLine("\n" + Line);

            Console.WriteLine("Static Utilities");

            Console.WriteLine(Line);


            DeliveryUtilities.PrintSystemTitle();


            // =============================================
            // ASSIGNMENT 05 - STATIC METHOD
            // =============================================

            Console.WriteLine(
                "\nTotal Shipments Created : " +
                Shipment.GetTotalShipmentsCreated());


            // =============================================
            // ASSIGNMENT 05 - PARTIAL METHOD
            // =============================================

            Console.WriteLine("\n" + Line);

            Console.WriteLine("Partial Method");

            Console.WriteLine(Line);


            international.UpdateTrackingStatus("Delivered");


            // =============================================
            // COMPLETED
            // =============================================

            Console.WriteLine("\n" + Line);

            Console.WriteLine("Assignment Completed");

            Console.WriteLine(Line);
        }
    }
}

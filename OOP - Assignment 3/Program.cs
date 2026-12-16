using OOP___Assignment_3;
using System.Xml.Serialization;

namespace OOP___Assignment_3
{
    //Part one - Theory
    /*
    Q1- Overloading,Overriding & Binding

    a) Method Overloading is changing in (type , num ) of parameters and it's also called Static / compile time polymorphism.
       Mehod Overriding is changing in behaviour inherited by a parent , it's also called runtime / dynamic polymorphism.

    b) Static Binding is done by the compiler , method is called by Ref Type.
       Dynamic Binding is done by CLR, method is called by object type (instance).

    Q2- Sealed Classes & Methods

    a) When "sealed" keyword used in a class , it prevents "inheritence".

    b) Sealed Class : Can't inherit another class.
       Sealed Method : can't  be overriden.

    c) no --> Because  this keyword prevents overriding.
    */

    public struct DeliveryAddress
    {
        //fields
        public string City;
        public string Street;
        public int BuildingNumber;

        // Ctor & Methods
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.City = city;
            this.Street = street;
            this.BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{City},{Street},{BuildingNumber}";
        }

    }
    public class Shipment
    {
        //Attributes
        private string _trackingCode = "";
        private string _description = "";
        private decimal _weight = 1;
        private decimal _deliveryFee = 50m;

        //Properties
        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }

        public string Description
        {
            get { return _description; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            private set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }
        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);

        //Constructors
        public Shipment(string trackingCode, string description,
                        decimal weight, decimal deliveryFee,
                        DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        //Methods
        public void UpdateDeliveryFee(decimal deliveryFee)
        {
            DeliveryFee = deliveryFee;
        }

        public void UpdateWeight(decimal _weight)
        {
            Weight = _weight;
        }

        public void UpdateWeight(decimal _weight, decimal packingweight)
        {
            Weight = _weight + packingweight;
        }
        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} ");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} ");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} ");
        }

       

    }

    //StandardShipment with constructor chaining.
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
             DeliveryAddress destination)
           : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
        }
    }

    //ExpressShipment with new property + chaining

    public class ExpressShipment : Shipment
    {
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
            decimal extraFee, DeliveryAddress destination)
           : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        //Attribures
        private decimal _extraFee = 0;

        //Properties
        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }
        //Estimated cost overriding with extra fee
        public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee}");

        }

    }

    //InternationalShipment with new property + chaining
    public class InternationalShipment : Shipment
    {
        //Fields
        private string _destinationCountry = "";
        private decimal _customsFee = 0;

        //Properties
        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }
        // chaining constructors
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
          decimal customsFee, string destinationCountry, DeliveryAddress destination)
         : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;

        }

        //Estimated cost overriding with customs fee
        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

        public override void PrintShipment()
        {
            base.PrintShipment();

            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }

    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode,
            string description, decimal weight,
            decimal deliveryFee, decimal customsFee,
            string destinationCountry, DeliveryAddress destination)

            : base(trackingCode, description, weight, deliveryFee,
                   customsFee, destinationCountry, destination)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            base.GenerateCustomsReport();
            Console.WriteLine("Priority Shipment");
        }
    }


    public class Driver
    {
        public int DriverID { get; set; }
        public string FullName { get; set; }  
        public string PhoneNumber { get; set; }

        //Para Ctor
        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverID = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

   
    public class DeliveryCenter
    {
        // Fields
        private string _centerName = "";
        private Shipment[] _shipments = new Shipment[20];

        // Property
        public string CenterName
        {
            get { return _centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _centerName = value;
            }
        }

        //Constructors
        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }


        //  Add Shipment Method
        public bool AddShipment(Shipment shipment)
        {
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

        // 2. Remove Shipment
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null &&
                    _shipments[i].TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }

            return false;
        }
        public Driver Driver { get; set; }
    }
}
public static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        shipment.PrintShipment();
    }
}
public sealed class CompletedShipment : Shipment
{
    //Constructor Chaining
    public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
                             DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }
}

internal class Program
    {
        static void Main(string[] args)
        {
          
        }
    }


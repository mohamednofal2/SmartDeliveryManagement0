using System;

namespace SmartDeliveryManagement;

// Value object: kept as a struct as requested in the assignment.
public struct DeliveryAddress
{
    public string Street { get; private set; }
    public string City { get; private set; }
    public string Country { get; private set; }

    public DeliveryAddress(string street, string city, string country)
    {
        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Street cannot be empty.", nameof(street));
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be empty.", nameof(city));
        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("Country cannot be empty.", nameof(country));

        Street = street.Trim();
        City = city.Trim();
        Country = country.Trim();
    }

    public override string ToString() => $"{Street}, {City}, {Country}";
}

public class Shipment
{
    private string _trackingCode = string.Empty;
    private string _description = string.Empty;
    private decimal _weight;
    private decimal _deliveryFee;

    public string TrackingCode
    {
        get => _trackingCode;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Tracking code cannot be empty.");
            _trackingCode = value.Trim();
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Description cannot be empty.");
            _description = value.Trim();
        }
    }

    public decimal Weight
    {
        get => _weight;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Weight), "Weight must be greater than 0.");
            _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get => _deliveryFee;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(DeliveryFee), "Delivery fee cannot be negative.");
            _deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    // Constructor overloading
    public Shipment(string trackingCode, string description, decimal weight,
                    decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee)
        : this(trackingCode, description, weight, deliveryFee,
               new DeliveryAddress("Unknown Street", "Unknown City", "Unknown Country"))
    {
    }

    public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5m);

    public void UpdateDeliveryFee(decimal newFee)
    {
        DeliveryFee = newFee;
    }

    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code       : {TrackingCode}");
        Console.WriteLine($"Description         : {Description}");
        Console.WriteLine($"Weight              : {Weight:0.##} KG");
        Console.WriteLine($"Delivery Fee        : {DeliveryFee:0.##} EGP");
        Console.WriteLine($"Destination         : {Destination}");
        Console.WriteLine($"Estimated Cost      : {EstimatedCost:0.##} EGP");
    }
}

public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description, decimal weight,
                            decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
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
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(ExtraFee), "Extra fee cannot be negative.");
            _extraFee = value;
        }
    }

    public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

    public ExpressShipment(string trackingCode, string description, decimal weight,
                           decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

}

public class InternationalShipment : Shipment
{
    private string _destinationCountry = string.Empty;
    private decimal _customsFee;

    public string DestinationCountry
    {
        get => _destinationCountry;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Destination country cannot be empty.");
            _destinationCountry = value.Trim();
        }
    }

    public decimal CustomsFee
    {
        get => _customsFee;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(CustomsFee), "Customs fee cannot be negative.");
            _customsFee = value;
        }
    }

    public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

    public InternationalShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination,
                                 string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

}

public class DeliveryCenter
{
    private const int MaxShipments = 20;
    private readonly Shipment[] _shipments = new Shipment[MaxShipments];
    private int _count;

    public string CenterName { get; set; }
    public int Count => _count;

    public DeliveryCenter(string centerName)
    {
        if (string.IsNullOrWhiteSpace(centerName))
            throw new ArgumentException("Center name cannot be empty.");
        CenterName = centerName.Trim();
    }

    // Indexer by position
    public Shipment? this[int index]
    {
        get
        {
            if (index < 0 || index >= _count) return null;
            return _shipments[index];
        }
    }

    // Indexer by tracking code
    public Shipment? this[string trackingCode]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(trackingCode)) return null;
            for (int i = 0; i < _count; i++)
                if (string.Equals(_shipments[i]!.TrackingCode, trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                    return _shipments[i];
            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment is null || _count >= MaxShipments || this[shipment.TrackingCode] is not null)
            return false;

        _shipments[_count++] = shipment;
        return true;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < _count; i++)
        {
            if (string.Equals(_shipments[i]!.TrackingCode, trackingCode?.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                for (int j = i; j < _count - 1; j++)
                    _shipments[j] = _shipments[j + 1];

                _shipments[--_count] = null!;
                return true;
            }
        }
        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine($"Delivery Center: {CenterName}");
        Console.WriteLine("========================================");

        if (_count == 0)
        {
            Console.WriteLine("No shipments found.");
            return;
        }

        for (int i = 0; i < _count; i++)
        {
            Console.WriteLine($"\nShipment #{i + 1}");
            Console.WriteLine("----------------------------------------");
            _shipments[i]!.PrintShipment();
        }
    }
}

internal class Program
{
    private static void Main()
    {
        Console.Write("Enter Delivery Center Name: ");
        string centerName = ReadNonEmptyString();
        DeliveryCenter center = new DeliveryCenter(centerName);

        Console.WriteLine("\nEnter Standard Shipment Data");
        StandardShipment standard = new StandardShipment(
            ReadNonEmpty("Tracking Code: "), ReadNonEmpty("Description: "),
            ReadPositiveDecimal("Weight (KG): "), ReadNonNegativeDecimal("Delivery Fee: "), ReadAddress());

        Console.WriteLine("\nEnter Express Shipment Data");
        ExpressShipment express = new ExpressShipment(
            ReadNonEmpty("Tracking Code: "), ReadNonEmpty("Description: "),
            ReadPositiveDecimal("Weight (KG): "), ReadNonNegativeDecimal("Delivery Fee: "),
            ReadAddress(), ReadNonNegativeDecimal("Extra Fee: "));

        Console.WriteLine("\nEnter International Shipment Data");
        InternationalShipment international = new InternationalShipment(
            ReadNonEmpty("Tracking Code: "), ReadNonEmpty("Description: "),
            ReadPositiveDecimal("Weight (KG): "), ReadNonNegativeDecimal("Delivery Fee: "),
            ReadAddress(), ReadNonEmpty("Destination Country: "), ReadNonNegativeDecimal("Customs Fee: "));

        AddAndReport(center, standard);
        AddAndReport(center, express);
        AddAndReport(center, international);

        center.PrintAllShipments();

        Console.Write("\nEnter Tracking Code to Search: ");
        string searchCode = ReadNonEmptyString();
        Shipment? found = center[searchCode];
        if (found is null)
            Console.WriteLine("Shipment not found.");
        else
        {
            Console.WriteLine("Shipment found:");
            found.PrintShipment();
        }

        Console.Write("\nEnter Tracking Code to Remove: ");
        string removeCode = ReadNonEmptyString();
        Console.WriteLine(center.RemoveShipment(removeCode)
            ? "Shipment Removed Successfully."
            : "Shipment not found. Nothing was removed.");

        Console.WriteLine("\nRemaining Shipments");
        center.PrintAllShipments();
    }

    private static void AddAndReport(DeliveryCenter center, Shipment shipment)
    {
        Console.WriteLine(center.AddShipment(shipment)
            ? "Shipment Added Successfully."
            : "Could not add shipment (duplicate tracking code or center is full).");
    }

    private static DeliveryAddress ReadAddress()
    {
        Console.WriteLine("Destination Address");
        string street = ReadNonEmpty("Street: ");
        string city = ReadNonEmpty("City: ");
        string country = ReadNonEmpty("Country: ");
        return new DeliveryAddress(street, city, country);
    }

    private static string ReadNonEmpty(string prompt)
    {
        Console.Write(prompt);
        return ReadNonEmptyString();
    }

    private static string ReadNonEmptyString()
    {
        while (true)
        {
            string? value = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(value)) return value.Trim();
            Console.Write("Value cannot be empty. Try again: ");
        }
    }

    private static decimal ReadPositiveDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal value) && value > 0) return value;
            Console.WriteLine("Please enter a number greater than 0.");
        }
    }

    private static decimal ReadNonNegativeDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal value) && value >= 0) return value;
            Console.WriteLine("Please enter a number greater than or equal to 0.");
        }
    }
}

using System.Globalization;

namespace SeleniumCSharp.Lesson01.CarRental;

// Base class Car
public class Car
{
    public string Name { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int PurchaseYear { get; set; }

    // Virtual method to calculate projected rental amount
    public virtual decimal ProjectedRentalAmount()
    {
        return 0;
    }

    // Override ToString method to print relevant class information
    public override string ToString()
    {
        return $"Name: {Name}, Model: {Model}, Purchase Year: {PurchaseYear}";
    }
}

// Interface IUnits
public interface IUnits
{
    int GetNumUnits();
}

// Class MultiUnit, inherits from Car, implements IUnits interface
public class MultiUnit : Car, IUnits
{
    public string ComplexName { get; set; } = string.Empty;
    public int NumUnits { get; set; }
    public decimal RentAmountPerUnit { get; set; }

    // Override method to calculate projected rental amount
    public override decimal ProjectedRentalAmount()
    {
        return RentAmountPerUnit * NumUnits * 12;
    }

    // Implementation of IUnits interface
    public int GetNumUnits()
    {
        return NumUnits;
    }

    // Override ToString method to print relevant class information
    public override string ToString()
    {
        return $"Complex Name: {ComplexName}, Num Units: {NumUnits}, Rent Amount Per Unit: {RentAmountPerUnit:C}, Projected Rental Amount: {ProjectedRentalAmount():C}";
    }
}

// Class SingleFamily, inherits from Car
public class SingleFamily : Car
{
    public decimal RentAmount { get; set; }
    public int Mileage { get; set; }
    public int NumSeats { get; set; }
    public bool HasBluetooth { get; set; }
    public bool HasWifi { get; set; }
    public bool HasAC { get; set; }
    public bool HasMaintenance { get; set; }

    // Override method to calculate projected rental amount
    public override decimal ProjectedRentalAmount()
    {
        return RentAmount * 12;
    }

    // Override ToString method to print relevant class information
    public override string ToString()
    {
        return $"Rent Amount: {RentAmount:C}, Mileage: {Mileage}, Num Seats: {NumSeats}, Bluetooth: {HasBluetooth}, Wifi: {HasWifi}, AC: {HasAC}, Maintenance: {HasMaintenance}, Projected Rental Amount: {ProjectedRentalAmount():C}";
    }
}

public class Program
{
    static void Main(string[] args)
    {
        // Currency formatting ({value:C}) follows the current culture. Fixing it to en-IN
        // gives the same rupee output on every machine (a Linux CI runner would otherwise
        // print the generic currency sign). UTF-8 lets the Windows console show the symbol.
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("en-IN");
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-IN");

        // Single Family Test
        Console.WriteLine("Single Family Test:");
        List<SingleFamily> singleFamilyList = new List<SingleFamily>();
        for (int i = 1; i <= 5; i++)
        {
            SingleFamily singleFamilyCar = new SingleFamily
            {
                Name = $"Car{i}",
                Model = $"Model{i}",
                PurchaseYear = 2020 + i,
                RentAmount = 1000 * i,
                Mileage = 10 + i,
                NumSeats = 4,
                HasBluetooth = true,
                HasWifi = true,
                HasAC = true,
                HasMaintenance = false
            };
            singleFamilyList.Add(singleFamilyCar);
            Console.WriteLine(singleFamilyCar.ToString());
        }

        // Multi Units Test
        Console.WriteLine("\nMulti Units Test:");
        List<MultiUnit> multiUnitList = new List<MultiUnit>();
        for (int i = 1; i <= 5; i++)
        {
            MultiUnit multiUnit = new MultiUnit
            {
                Name = $"Car{i}",
                Model = $"Model{i}",
                PurchaseYear = 2015 + i,
                ComplexName = $"Complex{i}",
                NumUnits = 10 + i,
                RentAmountPerUnit = 1000 + (i * 500),
            };
            multiUnitList.Add(multiUnit);
        }

        //Console.WriteLine("\nMultiUnit Cars:");
        foreach (var car in multiUnitList)
        {
            Console.WriteLine(car.ToString());
        }

        // Create one List<Car> to hold all 10 objects
        List<Car> allCarsOnRent = new List<Car>();
        allCarsOnRent.AddRange(singleFamilyList);
        allCarsOnRent.AddRange(multiUnitList);

        // Loop through each object and print the car name and projected rental amount
        Console.WriteLine("\nCombined Test:");
        foreach (var carOnRent in allCarsOnRent)
        {
            Console.WriteLine($"Car: {carOnRent.Name}, Projected Rental Amount: {carOnRent.ProjectedRentalAmount():C}");
        }
    }
}

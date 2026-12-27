using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SeleniumCSharp.Lesson01.CarRental.Tests;

/// <summary>
/// Unit tests for assignment 1 (inheritance, interfaces and polymorphism).
/// Why added: the console program only printed values, so a wrong formula went unnoticed.
/// These tests need no browser and run in milliseconds.
/// </summary>
[TestClass]
public class CarRentalTest
{
    [TestMethod]
    public void BaseCar_HasNoProjectedRent()
    {
        var car = new Car { Name = "Base", Model = "M", PurchaseYear = 2020 };

        Assert.AreEqual(0m, car.ProjectedRentalAmount());
    }

    [TestMethod]
    public void SingleFamily_ProjectsTwelveMonthsOfRent()
    {
        var car = new SingleFamily { Name = "Car1", RentAmount = 1000m };

        Assert.AreEqual(12_000m, car.ProjectedRentalAmount());
    }

    [TestMethod]
    [DataRow(10, 1500, 180_000)]
    [DataRow(15, 3500, 630_000)]
    [DataRow(0, 1000, 0)]
    public void MultiUnit_ProjectsUnitsTimesRentTimesTwelve(int units, int rentPerUnit, int expected)
    {
        var car = new MultiUnit { NumUnits = units, RentAmountPerUnit = rentPerUnit };

        Assert.AreEqual((decimal)expected, car.ProjectedRentalAmount());
        Assert.AreEqual(units, car.GetNumUnits());
    }

    [TestMethod]
    public void Polymorphism_UsesEachTypesOwnFormula()
    {
        List<Car> cars =
        [
            new SingleFamily { RentAmount = 1000m },
            new MultiUnit { NumUnits = 2, RentAmountPerUnit = 500m },
        ];

        decimal total = cars.Sum(car => car.ProjectedRentalAmount());

        Assert.AreEqual(12_000m + 12_000m, total);
    }

    [TestMethod]
    public void MultiUnit_IsAnIUnits()
    {
        Car car = new MultiUnit { NumUnits = 3 };

        Assert.IsInstanceOfType<IUnits>(car);
        Assert.IsNotInstanceOfType<IUnits>(new SingleFamily());
    }

    [TestMethod]
    public void ToString_IncludesKeyDetails()
    {
        var car = new Car { Name = "Car9", Model = "Model9", PurchaseYear = 2024 };

        string text = car.ToString();

        Assert.Contains("Car9", text);
        Assert.Contains("Model9", text);
        Assert.Contains("2024", text);
    }
}

using NUnit.Framework;
using TravelMate.App.Entity;
using TravelMate.App.Services;

namespace TravelMate.Tests;

[TestFixture]
public class DomainAndReportTests
{
    [Test]
    public void StandardBookingAndPackageBooking_ArePolymorphicWithDistinctTotals()
    {
        var customer = new Customer(1, "A", "B", "a@b.com", "A123456");
        var standard = new StandardBooking(1, customer, DateTime.Today, DateTime.Today.AddDays(10), "Flight", 10, "Confirmed", 10000m);
        var flight = new Flight(10, "F", "A", "B", DateTime.Today, 2, 50000m);
        var hotel = new Hotel(20, "H", "B", 2, 15000m);
        var tour = new Tour(30, "T", "B", 2, 5000m);
        var package = new PackageBooking(2, customer, DateTime.Today, DateTime.Today.AddDays(10), flight, hotel, tour, 2);

        Booking polymorphicStandard = standard;
        Booking polymorphicPackage = package;
        Assert.That(polymorphicStandard.TotalAmount, Is.EqualTo(10000m));
        Assert.That(polymorphicPackage.TotalAmount, Is.EqualTo(76500m));
    }

    [Test]
    public void Money_DefaultCurrencyFormatsAndEqualityWork()
    {
        var first = new Money(1234.5m, "inr");
        var second = new Money(1234.5m, "INR");
        Assert.That(first, Is.EqualTo(second));
        Assert.That(first.ToString(), Is.EqualTo("INR 1,234.50"));
    }

    [Test]
    public void IBookable_ReserveMutatesAllInventoryTypes()
    {
        IBookable flight = new Flight(1, "F", "A", "B", DateTime.Today, 2, 100m);
        IBookable hotel = new Hotel(1, "H", "C", 2, 100m);
        IBookable tour = new Tour(1, "T", "C", 2, 100m);
        flight.Reserve(1); hotel.Reserve(1); tour.Reserve(1);
        Assert.That(((Flight)flight).SeatsAvailable, Is.EqualTo(1));
        Assert.That(((Hotel)hotel).RoomsAvailable, Is.EqualTo(1));
        Assert.That(((Tour)tour).SlotsAvailable, Is.EqualTo(1));
    }

    [Test]
    public void ReportGenerator_MonthlyRevenueExcludesCancelledBookings()
    {
        var customer = new Customer(1, "A", "B", "a@b.com", null);
        var active = new StandardBooking(1, customer, new DateTime(2026, 1, 1), DateTime.Today.AddDays(20), "Hotel", 1, "Confirmed", 500m);
        var cancelled = new StandardBooking(2, customer, new DateTime(2026, 1, 2), DateTime.Today.AddDays(20), "Hotel", 1, "Cancelled", 700m);
        var revenue = new ReportGenerator().GetMonthlyBookingRevenue(new[] { active, cancelled });
        Assert.That(revenue["2026-01"], Is.EqualTo(500m));
    }

    [Test]
    public void ReportGenerator_TopCustomersExcludesCancelledBookings()
    {
        var c1 = new Customer(1, "A", "B", "a@b.com", null);
        var c2 = new Customer(2, "C", "D", "c@d.com", null);
        var bookings = new[]
        {
            new StandardBooking(1, c1, DateTime.Today, DateTime.Today.AddDays(20), "Hotel", 1, "Confirmed", 900m),
            new StandardBooking(2, c2, DateTime.Today, DateTime.Today.AddDays(20), "Tour", 1, "Cancelled", 400m)
        };
        var top = new ReportGenerator().GetTopSpendingCustomers(bookings, 1);
        Assert.That(top.Count, Is.EqualTo(1));
        Assert.That(top[0].CustomerID, Is.EqualTo(1));
        Assert.That(top[0].TotalSpent, Is.EqualTo(900m));
    }

    [Test]
    public void ReportGenerator_PopularDestinationsAndUpcomingItineraryWork()
    {
        var customer = new Customer(1, "A", "B", "a@b.com", null);
        var flight = new Flight(10, "F", "A", "London", DateTime.Today, 5, 100m);
        var bookings = new[]
        {
            new StandardBooking(1, customer, DateTime.Today, DateTime.Today.AddDays(10), "Flight", 10, "Confirmed", 100m),
            new StandardBooking(2, customer, DateTime.Today, DateTime.Today.AddDays(20), "Flight", 10, "Confirmed", 100m)
        };
        var report = new ReportGenerator();
        Assert.That(report.GetMostPopularDestinations(bookings, new[] { flight }, 1)[0].Destination, Is.EqualTo("London"));
        Assert.That(report.GetUpcomingItineraryByCustomer(bookings, customer).Count, Is.EqualTo(2));
    }

    [Test]
    public void ReportGenerator_LowInventoryReturnsOnlyBelowThreshold()
    {
        var report = new ReportGenerator();
        var alerts = report.GetLowInventoryAlerts(
            new[] { new Flight(1, "F", "A", "B", DateTime.Today, 3, 100m) },
            new[] { new Hotel(1, "H", "C", 8, 100m) },
            new[] { new Tour(1, "T", "C", 12, 100m) }, 5);
        Assert.That(alerts.Count, Is.EqualTo(1));
        Assert.That(alerts[0].ItemType, Is.EqualTo("Flight"));
    }
}

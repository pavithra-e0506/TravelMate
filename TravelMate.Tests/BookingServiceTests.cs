using Moq;
using NUnit.Framework;
using TravelMate.App.Dao;
using TravelMate.App.Entity;
using TravelMate.App.Exceptions;
using TravelMate.App.Services;

namespace TravelMate.Tests;

[TestFixture]
public class BookingServiceTests
{
    private Mock<IBookingDao> bookingDao = null!;
    private Mock<ICustomerDao> customerDao = null!;
    private Mock<IFlightDao> flightDao = null!;
    private Mock<IHotelDao> hotelDao = null!;
    private Mock<ITourDao> tourDao = null!;
    private BookingServiceImpl service = null!;

    [SetUp]
    public void SetUp()
    {
        bookingDao = new Mock<IBookingDao>(); customerDao = new Mock<ICustomerDao>(); flightDao = new Mock<IFlightDao>(); hotelDao = new Mock<IHotelDao>(); tourDao = new Mock<ITourDao>();
        service = new BookingServiceImpl(bookingDao.Object, customerDao.Object, flightDao.Object, hotelDao.Object, tourDao.Object);
    }

    [TestCase("Flight")][TestCase("Hotel")][TestCase("Tour")]
    public void AddBooking_ValidType_ReservesInventoryAndDelegatesDao(string type)
    {
        var customer = new Customer(1, "A", "B", "a@b.com", "A123456");
        var booking = new StandardBooking(0, customer, DateTime.Today, DateTime.Today.AddDays(5), type, 10, "Confirmed", 100m);
        customerDao.Setup(d => d.GetById(1)).Returns(customer);
        if (type == "Flight") flightDao.Setup(d => d.GetById(10)).Returns(new Flight(10, "F", "A", "B", DateTime.Today, 2, 100m));
        if (type == "Hotel") hotelDao.Setup(d => d.GetById(10)).Returns(new Hotel(10, "H", "C", 2, 100m));
        if (type == "Tour") tourDao.Setup(d => d.GetById(10)).Returns(new Tour(10, "T", "C", 2, 100m));
        service.AddBooking(booking);
        bookingDao.Verify(d => d.Add(booking), Times.Once);
    }

    [Test]
    public void AddBooking_BookingDateAfterTravelDate_ThrowsInvalidBookingDate()
    {
        var booking = new StandardBooking();
        booking.BookingDate = DateTime.Today.AddDays(10);
        booking.TravelDate = DateTime.Today;
        Assert.Throws<InvalidBookingDateException>(() => service.AddBooking(booking));
    }

    [Test]
    public void AddBooking_NonExistentCustomer_PropagatesKeyNotFound()
    {
        var booking = new StandardBooking(0, new Customer { CustomerID = 99 }, DateTime.Today, DateTime.Today.AddDays(5), "Hotel", 10, "Confirmed", 100m);
        customerDao.Setup(d => d.GetById(99)).Throws(new KeyNotFoundException("missing"));
        Assert.Throws<KeyNotFoundException>(() => service.AddBooking(booking));
    }

    [Test]
    public void AddBooking_ZeroAvailableUnits_ThrowsInventoryUnavailable()
    {
        var customer = new Customer(1, "A", "B", "a@b.com", "A123456");
        var booking = new StandardBooking(0, customer, DateTime.Today, DateTime.Today.AddDays(5), "Flight", 10, "Confirmed", 100m);
        customerDao.Setup(d => d.GetById(1)).Returns(customer);
        flightDao.Setup(d => d.GetById(10)).Returns(new Flight(10, "F", "A", "B", DateTime.Today, 0, 100m));
        Assert.Throws<InventoryUnavailableException>(() => service.AddBooking(booking));
        bookingDao.Verify(d => d.Add(It.IsAny<Booking>()), Times.Never);
    }

    [Test]
    public void AddBooking_InvalidBookingType_ThrowsArgumentException()
    {
        var booking = new StandardBooking(0, new Customer { CustomerID = 1 }, DateTime.Today, DateTime.Today.AddDays(5), "Cruise", 10, "Confirmed", 100m);
        customerDao.Setup(d => d.GetById(1)).Returns(new Customer(1, "A", "B", "a@b.com", "A123456"));
        Assert.Throws<ArgumentException>(() => service.AddBooking(booking));
    }

    [Test]
    public void CancelBooking_ActiveBooking_CancelsAndDelegatesInventoryRestoration()
    {
        var booking = new StandardBooking(5, new Customer { CustomerID = 1 }, DateTime.Today, DateTime.Today.AddDays(5), "Hotel", 10, "Confirmed", 100m);
        bookingDao.Setup(d => d.GetById(5)).Returns(booking);
        service.CancelBooking(5);
        Assert.That(booking.Status, Is.EqualTo("Cancelled"));
        bookingDao.Verify(d => d.Cancel(5), Times.Once);
    }

    [Test]
    public void CancelBooking_AlreadyCancelled_ThrowsCancellationException()
    {
        var booking = new StandardBooking(5, new Customer { CustomerID = 1 }, DateTime.Today, DateTime.Today.AddDays(5), "Hotel", 10, "Cancelled", 100m);
        bookingDao.Setup(d => d.GetById(5)).Returns(booking);
        Assert.Throws<BookingCancellationException>(() => service.CancelBooking(5));
        bookingDao.Verify(d => d.Cancel(It.IsAny<int>()), Times.Never);
    }

    [Test]
    public void CalculateRefund_ZeroPaid_ThrowsRefundCalculationException()
    {
        var booking = new StandardBooking(5, new Customer { CustomerID = 1 }, DateTime.Today, DateTime.Today.AddDays(10), "Hotel", 10, "Cancelled", 1000m);
        bookingDao.Setup(d => d.GetById(5)).Returns(booking); bookingDao.Setup(d => d.GetTotalPaid(5)).Returns(0m);
        Assert.Throws<RefundCalculationException>(() => service.CalculateRefund(5));
    }

    [Test]
    public void CalculateRefund_PaidAtLeastThreeDaysAway_Returns80Percent()
    {
        var booking = new StandardBooking(5, new Customer { CustomerID = 1 }, DateTime.Today, DateTime.Today.AddDays(10), "Hotel", 10, "Cancelled", 1000m);
        bookingDao.Setup(d => d.GetById(5)).Returns(booking); bookingDao.Setup(d => d.GetTotalPaid(5)).Returns(1000m);
        Assert.That(service.CalculateRefund(5), Is.EqualTo(800m));
    }

    [Test]
    public void CalculateRefund_PaidWithinTwoDays_Returns50Percent()
    {
        var booking = new StandardBooking(5, new Customer { CustomerID = 1 }, DateTime.Today, DateTime.Today.AddDays(2), "Hotel", 10, "Cancelled", 1000m);
        bookingDao.Setup(d => d.GetById(5)).Returns(booking); bookingDao.Setup(d => d.GetTotalPaid(5)).Returns(1000m);
        Assert.That(service.CalculateRefund(5), Is.EqualTo(500m));
    }

    [Test]
    public void AddBooking_Flight_UsesFlightDaoPriceAndOverwritesTamperedAmount()
    {
        var customer = new Customer(1, "A", "B", "a@b.com", "A123456");
        var booking = new StandardBooking(0, customer, DateTime.Today, DateTime.Today.AddDays(5), "Flight", 10, "Confirmed", 1m);
        customerDao.Setup(d => d.GetById(1)).Returns(customer);
        flightDao.Setup(d => d.GetById(10)).Returns(new Flight(10, "F", "A", "B", DateTime.Today, 2, 5500m));

        service.AddBooking(booking);

        Assert.That(booking.TotalAmount, Is.EqualTo(5500m));
        bookingDao.Verify(d => d.Add(booking), Times.Once);
    }

    [Test]
    public void AddBooking_Hotel_MultipliesNightlyPriceAndOverwritesTamperedAmount()
    {
        var customer = new Customer(1, "A", "B", "a@b.com", "A123456");
        var booking = new StandardBooking(0, customer, DateTime.Today, DateTime.Today.AddDays(5), "Hotel", 10, "Confirmed", 1m) { Nights = 3 };
        customerDao.Setup(d => d.GetById(1)).Returns(customer);
        hotelDao.Setup(d => d.GetById(10)).Returns(new Hotel(10, "H", "C", 5, 4500m));

        service.AddBooking(booking);

        Assert.That(booking.TotalAmount, Is.EqualTo(13500m));
        Assert.That(booking.Nights, Is.EqualTo(3));
        bookingDao.Verify(d => d.Add(booking), Times.Once);
    }

    [Test]
    public void AddBooking_Tour_UsesTourDaoPriceAndOverwritesTamperedAmount()
    {
        var customer = new Customer(1, "A", "B", "a@b.com", "A123456");
        var booking = new StandardBooking(0, customer, DateTime.Today, DateTime.Today.AddDays(5), "Tour", 10, "Confirmed", 1m);
        customerDao.Setup(d => d.GetById(1)).Returns(customer);
        tourDao.Setup(d => d.GetById(10)).Returns(new Tour(10, "T", "C", 2, 1500m));

        service.AddBooking(booking);

        Assert.That(booking.TotalAmount, Is.EqualTo(1500m));
        bookingDao.Verify(d => d.Add(booking), Times.Once);
    }
}

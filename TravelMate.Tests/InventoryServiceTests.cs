using Moq;
using NUnit.Framework;
using TravelMate.App.Dao;
using TravelMate.App.Entity;
using TravelMate.App.Exceptions;
using TravelMate.App.Services;

namespace TravelMate.Tests;

[TestFixture]
public class InventoryServiceTests
{
    private Mock<IFlightDao> flightDao = null!;
    private Mock<IHotelDao> hotelDao = null!;
    private Mock<ITourDao> tourDao = null!;
    private FlightServiceImpl flightService = null!;
    private HotelServiceImpl hotelService = null!;
    private TourServiceImpl tourService = null!;

    [SetUp]
    public void SetUp()
    {
        flightDao = new Mock<IFlightDao>(); hotelDao = new Mock<IHotelDao>(); tourDao = new Mock<ITourDao>();
        flightService = new FlightServiceImpl(flightDao.Object);
        hotelService = new HotelServiceImpl(hotelDao.Object);
        tourService = new TourServiceImpl(tourDao.Object);
    }

    [Test] public void AddFlight_ValidFlight_CallsDao()
    { var x = new Flight(0, "AI202", "Chennai", "Delhi", DateTime.Today, 10, 5500m); flightService.AddFlight(x); flightDao.Verify(d => d.Add(x), Times.Once); }

    [Test] public void AddHotel_ValidHotel_CallsDao()
    { var x = new Hotel(0, "Grand", "Chennai", 5, 4500m); hotelService.AddHotel(x); hotelDao.Verify(d => d.Add(x), Times.Once); }

    [Test] public void AddTour_ValidTour_CallsDao()
    { var x = new Tour(0, "Heritage", "Chennai", 8, 1500m); tourService.AddTour(x); tourDao.Verify(d => d.Add(x), Times.Once); }

    [Test] public void AddFlight_NegativeSeats_ThrowsInventoryUnavailable()
    { Assert.Throws<InventoryUnavailableException>(() => flightService.AddFlight(new Flight(0, "F", "A", "B", DateTime.Today, -1, 100m))); }

    [Test] public void AddHotel_NegativeRooms_ThrowsInventoryUnavailable()
    { Assert.Throws<InventoryUnavailableException>(() => hotelService.AddHotel(new Hotel(0, "H", "C", -1, 100m))); }

    [Test] public void AddTour_NegativeSlots_ThrowsInventoryUnavailable()
    { Assert.Throws<InventoryUnavailableException>(() => tourService.AddTour(new Tour(0, "T", "C", -1, 100m))); }

    [TestCase(0)][TestCase(-1)]
    public void AddFlight_ZeroOrNegativePrice_ThrowsArgumentException(decimal price)
    { Assert.Throws<ArgumentException>(() => flightService.AddFlight(new Flight(0, "F", "A", "B", DateTime.Today, 1, price))); }

    [TestCase(0)][TestCase(-1)]
    public void AddHotel_ZeroOrNegativePrice_ThrowsArgumentException(decimal price)
    { Assert.Throws<ArgumentException>(() => hotelService.AddHotel(new Hotel(0, "H", "C", 1, price))); }

    [TestCase(0)][TestCase(-1)]
    public void AddTour_ZeroOrNegativePrice_ThrowsArgumentException(decimal price)
    { Assert.Throws<ArgumentException>(() => tourService.AddTour(new Tour(0, "T", "C", 1, price))); }

    [Test] public void UpdateFlight_NegativeInventory_IsRejected()
    { var x = new Flight(1, "F", "A", "B", DateTime.Today, 1, 100m); Assert.Throws<InventoryUnavailableException>(() => { x.SeatsAvailable = -1; flightService.UpdateFlight(x); }); }

    [Test] public void UpdateHotel_NegativeInventory_IsRejected()
    { var x = new Hotel(1, "H", "C", 1, 100m); Assert.Throws<InventoryUnavailableException>(() => { x.RoomsAvailable = -1; hotelService.UpdateHotel(x); }); }

    [Test] public void UpdateTour_NegativeInventory_IsRejected()
    { var x = new Tour(1, "T", "C", 1, 100m); Assert.Throws<InventoryUnavailableException>(() => { x.SlotsAvailable = -1; tourService.UpdateTour(x); }); }

    [Test] public void GetAllFlights_ReturnsMockedList()
    { flightDao.Setup(d => d.GetAll()).Returns(new List<Flight> { new(1, "F", "A", "B", DateTime.Today, 2, 100m) }); Assert.That(flightService.GetAllFlights().Count, Is.EqualTo(1)); }

    [Test] public void GetAllHotels_ReturnsMockedList()
    { hotelDao.Setup(d => d.GetAll()).Returns(new List<Hotel> { new(1, "H", "C", 2, 100m) }); Assert.That(hotelService.GetAllHotels().Count, Is.EqualTo(1)); }

    [Test] public void GetAllTours_ReturnsMockedList()
    { tourDao.Setup(d => d.GetAll()).Returns(new List<Tour> { new(1, "T", "C", 2, 100m) }); Assert.That(tourService.GetAllTours().Count, Is.EqualTo(1)); }
}

using System.Text.RegularExpressions;
using TravelMate.App.Dao;
using TravelMate.App.Entity;
using TravelMate.App.Exceptions;

namespace TravelMate.App.Services
{
    public class BookingServiceImpl : IBookingService
    {
        private readonly IBookingDao _bookingDao;
        private readonly ICustomerDao _customerDao;
        private readonly IFlightDao _flightDao;
        private readonly IHotelDao _hotelDao;
        private readonly ITourDao _tourDao;

        public BookingServiceImpl(IBookingDao bookingDao, ICustomerDao customerDao, IFlightDao flightDao, IHotelDao hotelDao, ITourDao tourDao)
        {
            _bookingDao = bookingDao; _customerDao = customerDao; _flightDao = flightDao; _hotelDao = hotelDao; _tourDao = tourDao;
        }

        public Booking GetBookingById(int id) => _bookingDao.GetById(id);
        public List<Booking> GetAllBookings() => _bookingDao.GetAll();
        public void UpdateBooking(Booking booking) => _bookingDao.Update(booking);
        public void DeleteBooking(int id) => _bookingDao.Delete(id);

        public void AddBooking(Booking booking)
        {
            if (booking == null) throw new ArgumentException("Booking cannot be null.");
            if (booking.BookingDate.Date > booking.TravelDate.Date)
                throw new InvalidBookingDateException("Booking date cannot be after travel date.");

            booking.BookingType = NormalizeType(booking.BookingType);
            var customer = _customerDao.GetById(booking.CustomerID);
            if (booking.BookingType == "Flight") ValidatePassport(customer);

            IBookable item = booking.BookingType switch
            {
                "Flight" => _flightDao.GetById(booking.ReferenceID),
                "Hotel" => _hotelDao.GetById(booking.ReferenceID),
                "Tour" => _tourDao.GetById(booking.ReferenceID),
                _ => throw new ArgumentException("Invalid booking type.")
            };

            item.Reserve(1);
            _bookingDao.Add(booking);
        }

        public void CancelBooking(int id)
        {
            var booking = _bookingDao.GetById(id);
            booking.Cancel();
            _bookingDao.Cancel(id);
        }

        public decimal CalculateRefund(int id)
        {
            var booking = _bookingDao.GetById(id);
            decimal paid = _bookingDao.GetTotalPaid(id);
            if (paid <= 0) throw new RefundCalculationException("No valid payment exists. Refund requires finance review.");
            return booking.CalculateRefund();
        }

        public async Task<PackageBooking> BookPackageAsync(Customer customer, Flight? flight, Hotel? hotel, Tour? tour, int nights = 1)
        {
            if (customer == null) throw new ArgumentException("Customer cannot be null.");
            ValidatePassport(customer);

            var concurrency = new ConcurrencyService();
            var (package, _) = await concurrency.ParallelPackageCheckAndReserveAsync(customer, flight, hotel, tour, nights);
            return await _bookingDao.AddPackageAsync(package);
        }

        private static void ValidatePassport(Customer customer)
        {
            if (customer == null || string.IsNullOrWhiteSpace(customer.PassportNumber) ||
                !Regex.IsMatch(customer.PassportNumber.Trim(), @"^[A-Z0-9]{6,12}$"))
                throw new PassportValidationException("Passport must contain 6–12 uppercase letters or digits.");
        }

        private static string NormalizeType(string type)
        {
            return type?.Trim().ToLowerInvariant() switch
            {
                "flight" => "Flight",
                "hotel" => "Hotel",
                "tour" => "Tour",
                _ => throw new ArgumentException($"Invalid booking type '{type}'. Allowed values: Flight, Hotel, Tour.")
            };
        }
    }
}

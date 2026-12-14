using TravelMate.App.Entity;

namespace TravelMate.App.Services
{
    public interface ICustomerService
    {
        Customer GetCustomerById(int customerId);
        List<Customer> GetAllCustomers();
        void AddCustomer(Customer customer);
        void UpdateCustomer(Customer customer);
        void DeleteCustomer(int customerId);
        void ValidateForInternationalTravel(Customer customer);
    }

    public interface IFlightService
    {
        Flight GetFlightById(int flightId);
        List<Flight> GetAllFlights();
        void AddFlight(Flight flight);
        void UpdateFlight(Flight flight);
        void DeleteFlight(int flightId);
    }

    public interface IHotelService
    {
        Hotel GetHotelById(int hotelId);
        List<Hotel> GetAllHotels();
        void AddHotel(Hotel hotel);
        void UpdateHotel(Hotel hotel);
        void DeleteHotel(int hotelId);
    }

    public interface ITourService
    {
        Tour GetTourById(int tourId);
        List<Tour> GetAllTours();
        void AddTour(Tour tour);
        void UpdateTour(Tour tour);
        void DeleteTour(int tourId);
    }

    public interface IBookingService
    {
        Booking GetBookingById(int bookingId);
        List<Booking> GetAllBookings();
        void AddBooking(Booking booking);
        void UpdateBooking(Booking booking);
        void DeleteBooking(int bookingId);
        void CancelBooking(int bookingId);
        decimal CalculateRefund(int bookingId);
        Task<PackageBooking> BookPackageAsync(Customer customer, Flight? flight, Hotel? hotel, Tour? tour, int nights = 1);
    }

    public interface IPaymentService
    {
        Payment GetPaymentById(int paymentId);
        List<Payment> GetAllPayments();
        void AddPayment(Payment payment);
        void UpdatePayment(Payment payment);
        void DeletePayment(int paymentId);
        void RecordPayment(Payment payment);
    }
}

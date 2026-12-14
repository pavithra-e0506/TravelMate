using System.Threading.Tasks;
using TravelMate.App.Dao;
using TravelMate.App.Main;
using TravelMate.App.Services;

namespace TravelMate.App
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            ICustomerDao customerDao = new CustomerDaoSql();
            IFlightDao flightDao = new FlightDaoSql();
            IHotelDao hotelDao = new HotelDaoSql();
            ITourDao tourDao = new TourDaoSql();
            IBookingDao bookingDao = new BookingDaoSql();
            IPaymentDao paymentDao = new PaymentDaoSql();

            ICustomerService customerService = new CustomerServiceImpl(customerDao);
            IFlightService flightService = new FlightServiceImpl(flightDao);
            IHotelService hotelService = new HotelServiceImpl(hotelDao);
            ITourService tourService = new TourServiceImpl(tourDao);
            IBookingService bookingService = new BookingServiceImpl(
                bookingDao, customerDao, flightDao, hotelDao, tourDao);
            IPaymentService paymentService = new PaymentServiceImpl(paymentDao, bookingDao);

            var app = new MainModule(
                customerService,
                flightService,
                hotelService,
                tourService,
                bookingService,
                paymentService,
                new ReportGenerator(),
                new ConcurrencyService());

            await app.RunAsync();
        }
    }
}
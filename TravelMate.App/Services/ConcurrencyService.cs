using System.Diagnostics;
using TravelMate.App.Entity;
using TravelMate.App.Exceptions;

namespace TravelMate.App.Services
{
    public class ConcurrencyService
    {
        public async Task<(PackageBooking Package, TimeSpan Elapsed)> ParallelPackageCheckAndReserveAsync(Customer customer, Flight? flight, Hotel? hotel, Tour? tour, int nights = 1)
        {
            var stopwatch = Stopwatch.StartNew();
            var reserved = new List<(IBookable Item, int Quantity)>();
            var lockObject = new object();
            var tasks = new List<Task>();

            if (flight != null) tasks.Add(Task.Run(async () => { await Task.Delay(150); lock (lockObject) { flight.Reserve(1); reserved.Add((flight, 1)); } }));
            if (hotel != null) tasks.Add(Task.Run(async () => { await Task.Delay(180); lock (lockObject) { hotel.Reserve(nights); reserved.Add((hotel, nights)); } }));
            if (tour != null) tasks.Add(Task.Run(async () => { await Task.Delay(120); lock (lockObject) { tour.Reserve(1); reserved.Add((tour, 1)); } }));

            try
            {
                await Task.WhenAll(tasks);
                var package = new PackageBooking(0, customer, DateTime.Today, DateTime.Today.AddDays(10), flight, hotel, tour, nights);
                stopwatch.Stop();
                return (package, stopwatch.Elapsed);
            }
            catch (Exception ex)
            {
                foreach (var item in reserved) item.Item.Release(item.Quantity);
                stopwatch.Stop();
                throw new InventoryUnavailableException("Package reservation failed and partial holds were rolled back.", ex);
            }
        }

        public async Task<(int EmailsSent, TimeSpan Elapsed)> SendBulkConfirmationEmailsAsync(IEnumerable<Booking> bookings)
        {
            var stopwatch = Stopwatch.StartNew();
            var targets = bookings.Where(b => b.Status.Equals("Confirmed", StringComparison.OrdinalIgnoreCase)).Take(10);
            var tasks = targets.Select(async b => { await Task.Delay(200); return b; });
            var results = await Task.WhenAll(tasks);
            stopwatch.Stop();
            return (results.Length, stopwatch.Elapsed);
        }

        public async Task<(int ReleasedHolds, TimeSpan Elapsed)> RunNightlyInventoryReconciliationAsync(List<Booking> bookings, List<Flight> flights, List<Hotel> hotels, List<Tour> tours)
        {
            var stopwatch = Stopwatch.StartNew();
            var pending = bookings.Where(b => b.Status.Equals("PendingPayment", StringComparison.OrdinalIgnoreCase)).ToList();

            var flightTask = Task.Run(async () => { await Task.Delay(150); int count = 0; foreach (var b in pending.Where(x => x.BookingType == "Flight")) { flights.FirstOrDefault(x => x.FlightID == b.ReferenceID)?.Release(1); b.Status = "Cancelled"; count++; } return count; });
            var hotelTask = Task.Run(async () => { await Task.Delay(150); int count = 0; foreach (var b in pending.Where(x => x.BookingType == "Hotel")) { hotels.FirstOrDefault(x => x.HotelID == b.ReferenceID)?.Release(1); b.Status = "Cancelled"; count++; } return count; });
            var tourTask = Task.Run(async () => { await Task.Delay(150); int count = 0; foreach (var b in pending.Where(x => x.BookingType == "Tour")) { tours.FirstOrDefault(x => x.TourID == b.ReferenceID)?.Release(1); b.Status = "Cancelled"; count++; } return count; });

            var counts = await Task.WhenAll(flightTask, hotelTask, tourTask);
            stopwatch.Stop();
            return (counts.Sum(), stopwatch.Elapsed);
        }

        public async Task<(int TodaysBookings, int LowStockCount, int PendingPayments, TimeSpan Elapsed)> LoadAgentDashboardAsync(IBookingService bookingService, IFlightService flightService, IHotelService hotelService, ITourService tourService, IPaymentService paymentService)
        {
            var stopwatch = Stopwatch.StartNew();
            var bookingsTask = Task.Run(() => bookingService.GetAllBookings());
            var flightsTask = Task.Run(() => flightService.GetAllFlights());
            var hotelsTask = Task.Run(() => hotelService.GetAllHotels());
            var toursTask = Task.Run(() => tourService.GetAllTours());
            var paymentsTask = Task.Run(() => paymentService.GetAllPayments());
            await Task.WhenAll(bookingsTask, flightsTask, hotelsTask, toursTask, paymentsTask);

            var report = new ReportGenerator();
            var bookings = bookingsTask.Result;
            int today = bookings.Count(b => b.BookingDate.Date == DateTime.Today);
            int lowStock = report.GetLowInventoryAlerts(flightsTask.Result, hotelsTask.Result, toursTask.Result, 10).Count;
            int pending = bookings.Count(b => b.Status.Equals("PendingPayment", StringComparison.OrdinalIgnoreCase));
            stopwatch.Stop();
            return (today, lowStock, pending, stopwatch.Elapsed);
        }
    }
}

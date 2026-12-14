using System;
using System.Collections.Generic;
using System.Linq;
using TravelMate.App.Entity;

namespace TravelMate.App.Services
{
    public class ReportGenerator
    {
        // 1. Group flight bookings by destination, count, and return the topN
        public List<(string Destination, int BookingCount)> GetMostPopularDestinations(
            IEnumerable<Booking>? bookings, IEnumerable<Flight>? flights, int topN)
        {
            if (bookings == null || flights == null || topN <= 0)
                return new List<(string, int)>();

            var flightMap = flights.ToDictionary(f => f.FlightID, f => f.Destination);

            return bookings
                .Where(b => b.BookingType.Equals("Flight", StringComparison.OrdinalIgnoreCase)
                            && flightMap.ContainsKey(b.ReferenceID))
                .GroupBy(b => flightMap[b.ReferenceID])
                .Select(g => (Destination: g.Key, BookingCount: g.Count()))
                .OrderByDescending(x => x.BookingCount)
                .Take(topN)
                .ToList();
        }

        // 2. Filter a customer's bookings to those with a future travel date, sorted ascending
        public List<Booking> GetUpcomingItineraryByCustomer(IEnumerable<Booking>? bookings, Customer? customer)
        {
            if (bookings == null || customer == null)
                return new List<Booking>();

            DateTime today = DateTime.Today;
            return bookings
                .Where(b => b.CustomerID == customer.CustomerID
                            && b.TravelDate.Date > today
                            && !b.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                .OrderBy(b => b.TravelDate)
                .ToList();
        }

        // 3. Group bookings by month and sum totalAmount
        public Dictionary<string, decimal> GetMonthlyBookingRevenue(IEnumerable<Booking>? bookings)
        {
            if (bookings == null)
                return new Dictionary<string, decimal>();

            return bookings
                .Where(b => !b.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                .GroupBy(b => b.BookingDate.ToString("yyyy-MM"))
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.Sum(b => b.TotalAmount));
        }

        // 4. Combine all three inventories and filter items below the availability threshold
        public List<(string ItemType, string Name, int Available)> GetLowInventoryAlerts(
            IEnumerable<Flight>? flights, IEnumerable<Hotel>? hotels, IEnumerable<Tour>? tours, int threshold)
        {
            var alerts = new List<(string ItemType, string Name, int Available)>();

            if (flights != null)
            {
                alerts.AddRange(flights
                    .Where(f => f.SeatsAvailable < threshold)
                    .Select(f => ("Flight", $"{f.FlightNumber} ({f.Origin}->{f.Destination})", f.SeatsAvailable)));
            }

            if (hotels != null)
            {
                alerts.AddRange(hotels
                    .Where(h => h.RoomsAvailable < threshold)
                    .Select(h => ("Hotel", $"{h.HotelName} ({h.City})", h.RoomsAvailable)));
            }

            if (tours != null)
            {
                alerts.AddRange(tours
                    .Where(t => t.SlotsAvailable < threshold)
                    .Select(t => ("Tour", $"{t.TourName} ({t.City})", t.SlotsAvailable)));
            }

            return alerts.OrderBy(a => a.Available).ToList();
        }

        // 5. Group bookings by type and compute the percentage cancelled
        public Dictionary<string, double> GetCancellationRateByType(IEnumerable<Booking>? bookings)
        {
            if (bookings == null || !bookings.Any())
                return new Dictionary<string, double>();

            return bookings
                .GroupBy(b => b.BookingType)
                .ToDictionary(
                    g => g.Key,
                    g => Math.Round((double)g.Count(b => b.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase)) / g.Count() * 100.0, 2)
                );
        }

        // 6. Group bookings by customer, sum totalAmount, and return the topN
        public List<(int CustomerID, decimal TotalSpent)> GetTopSpendingCustomers(
            IEnumerable<Booking>? bookings, int topN)
        {
            if (bookings == null || topN <= 0)
                return new List<(int, decimal)>();

            return bookings
                .Where(b => !b.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                .GroupBy(b => b.CustomerID)
                .Select(g => (CustomerID: g.Key, TotalSpent: g.Sum(b => b.TotalAmount)))
                .OrderByDescending(x => x.TotalSpent)
                .Take(topN)
                .ToList();
        }
    }
}
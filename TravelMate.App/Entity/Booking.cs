using System;
using TravelMate.App.Exceptions;

namespace TravelMate.App.Entity
{
    public abstract class Booking
    {
        private int _bookingId;
        private int _customerId;
        private Customer? _customer;
        private DateTime _bookingDate;
        private DateTime _travelDate;
        private string _bookingType = string.Empty;
        private int _referenceId;
        private string _status = "Confirmed";
        private decimal _totalAmount;

        protected Booking()
        {
            _bookingDate = DateTime.Today;
            _travelDate = DateTime.Today.AddDays(7);
        }

        protected Booking(int bookingId, Customer customer, DateTime bookingDate, DateTime travelDate, string bookingType, int referenceId, string status, decimal totalAmount)
        {
            if (bookingDate.Date > travelDate.Date)
                throw new InvalidBookingDateException($"Booking date ({bookingDate:yyyy-MM-dd}) cannot be after travel date ({travelDate:yyyy-MM-dd}).");

            BookingID = bookingId;
            Customer = customer;
            CustomerID = customer?.CustomerID ?? 0;
            BookingDate = bookingDate;
            TravelDate = travelDate;
            BookingType = bookingType;
            ReferenceID = referenceId;
            Status = string.IsNullOrWhiteSpace(status) ? "Confirmed" : status;
            TotalAmount = totalAmount;
        }

        public int BookingID { get => _bookingId; set => _bookingId = value; }
        public int CustomerID { get => _customerId; set => _customerId = value; }
        public Customer? Customer
        {
            get => _customer;
            set { _customer = value; if (value != null) _customerId = value.CustomerID; }
        }
        public DateTime BookingDate { get => _bookingDate; set => _bookingDate = value; }
        public DateTime TravelDate { get => _travelDate; set => _travelDate = value; }
        public string BookingType { get => _bookingType; set => _bookingType = value; }
        public int ReferenceID { get => _referenceId; set => _referenceId = value; }
        public string Status { get => _status; set => _status = value; }
        public decimal TotalAmount { get => _totalAmount; set => _totalAmount = value; }

        public virtual void Confirm()
        {
            if (_status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                throw new BookingCancellationException("Cannot confirm a booking that is already Cancelled.");
            _status = "Confirmed";
        }

        public virtual void Cancel()
        {
            if (_status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) || _status.Equals("Completed", StringComparison.OrdinalIgnoreCase))
                throw new BookingCancellationException($"Cannot cancel booking #{BookingID} because its status is '{_status}'.");
            _status = "Cancelled";
        }

        public virtual decimal CalculateRefund()
        {
            int daysBeforeTravel = (TravelDate.Date - DateTime.Today).Days;
            decimal refundRate = daysBeforeTravel >= 3 ? 0.80m : 0.50m;
            return Math.Round(TotalAmount * refundRate, 2);
        }

        public override string ToString() => $"[{BookingID}] CustID: {CustomerID} | Type: {BookingType} (Ref: {ReferenceID}) | Date: {BookingDate:yyyy-MM-dd} | Status: {Status} | Total: {new Money(TotalAmount)}";
    }

    public class StandardBooking : Booking
    {
        public StandardBooking() : base() { }
        public StandardBooking(int bookingId, Customer customer, DateTime bookingDate, DateTime travelDate, string bookingType, int referenceId, string status, decimal totalAmount)
            : base(bookingId, customer, bookingDate, travelDate, bookingType, referenceId, status, totalAmount) { }
    }

    public class PackageBooking : Booking
    {
        private Flight? _flight;
        private Hotel? _hotel;
        private Tour? _tour;
        private int _nights = 1;
        public const decimal BundleDiscountRate = 0.10m;

        public PackageBooking() : base() { BookingType = "Package"; }

        public PackageBooking(int bookingId, Customer customer, DateTime bookingDate, DateTime travelDate, Flight? flight, Hotel? hotel, Tour? tour, int nights = 1)
            : base(bookingId, customer, bookingDate, travelDate, "Package", flight?.FlightID ?? hotel?.HotelID ?? tour?.TourID ?? 0, "Confirmed", 0m)
        {
            Flight = flight; Hotel = hotel; Tour = tour; Nights = nights > 0 ? nights : 1; TotalAmount = CalculateTotal();
        }

        public Flight? Flight { get => _flight; set => _flight = value; }
        public Hotel? Hotel { get => _hotel; set => _hotel = value; }
        public Tour? Tour { get => _tour; set => _tour = value; }
        public int Nights { get => _nights; set => _nights = value > 0 ? value : 1; }

        public decimal CalculateTotal()
        {
            int componentCount = 0;
            decimal subtotal = 0m;
            if (Flight != null) { componentCount++; subtotal += Flight.Price; }
            if (Hotel != null) { componentCount++; subtotal += Hotel.PricePerNight * Nights; }
            if (Tour != null) { componentCount++; subtotal += Tour.Price; }
            if (componentCount >= 2) subtotal -= subtotal * BundleDiscountRate;
            TotalAmount = Math.Round(subtotal, 2);
            return TotalAmount;
        }
    }
}
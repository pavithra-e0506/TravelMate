using System;

namespace TravelMate.App.Entity
{
    public readonly struct Money
    {
        public decimal Amount { get; }
        public string Currency { get; }

        public Money(decimal amount, string currency = "INR")
        {
            Amount = amount;
            Currency = string.IsNullOrWhiteSpace(currency) ? "INR" : currency.ToUpperInvariant();
        }

        public override string ToString() => $"{Currency} {Amount:N2}";
    }

    public class Payment
    {
        public int PaymentID { get; set; }
        public int BookingID { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Method { get; set; } = string.Empty;

        public Payment() { }

        public Payment(int paymentId, int bookingId, decimal amountPaid, DateTime paymentDate, string method)
        {
            PaymentID = paymentId;
            BookingID = bookingId;
            AmountPaid = amountPaid;
            PaymentDate = paymentDate;
            Method = method;
        }

        public override string ToString() =>
            $"[Payment #{PaymentID}] Booking #{BookingID} | {new Money(AmountPaid)} | {Method} | {PaymentDate:yyyy-MM-dd}";
    }
}
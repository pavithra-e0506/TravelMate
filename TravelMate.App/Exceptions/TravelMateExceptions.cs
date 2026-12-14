using System;

namespace TravelMate.App.Exceptions
{
    public class InventoryUnavailableException : Exception
    {
        public InventoryUnavailableException(string message) : base(message) { }
        public InventoryUnavailableException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class InvalidBookingDateException : Exception
    {
        public InvalidBookingDateException(string message) : base(message) { }
        public InvalidBookingDateException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class BookingCancellationException : Exception
    {
        public BookingCancellationException(string message) : base(message) { }
        public BookingCancellationException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class RefundCalculationException : Exception
    {
        public RefundCalculationException(string message) : base(message) { }
        public RefundCalculationException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class PassportValidationException : Exception
    {
        public PassportValidationException(string message) : base(message) { }
        public PassportValidationException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class BookingNotFoundException : Exception
    {
        public BookingNotFoundException(string message) : base(message) { }
        public BookingNotFoundException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class PaymentMismatchException : Exception
    {
        public PaymentMismatchException(string message) : base(message) { }
        public PaymentMismatchException(string message, Exception innerException) : base(message, innerException) { }
    }
}
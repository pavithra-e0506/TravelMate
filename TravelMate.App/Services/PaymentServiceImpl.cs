using TravelMate.App.Dao;
using TravelMate.App.Entity;
using TravelMate.App.Exceptions;

namespace TravelMate.App.Services
{
    public class PaymentServiceImpl : IPaymentService
    {
        private readonly IPaymentDao _paymentDao;
        private readonly IBookingDao _bookingDao;

        public PaymentServiceImpl(IPaymentDao paymentDao, IBookingDao bookingDao)
        {
            _paymentDao = paymentDao; _bookingDao = bookingDao;
        }

        public Payment GetPaymentById(int id) => _paymentDao.GetById(id);
        public List<Payment> GetAllPayments() => _paymentDao.GetAll();
        public void AddPayment(Payment payment) => _paymentDao.Add(payment);
        public void UpdatePayment(Payment payment) => _paymentDao.Update(payment);
        public void DeletePayment(int id) => _paymentDao.Delete(id);

        public void RecordPayment(Payment payment)
        {
            if (payment == null) throw new ArgumentException("Payment cannot be null.");
            var booking = _bookingDao.GetById(payment.BookingID);

            if (booking.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                throw new BookingCancellationException("Cannot pay for a cancelled booking.");

            decimal totalPaid = _bookingDao.GetTotalPaid(payment.BookingID);
            if (totalPaid >= booking.TotalAmount)
                throw new PaymentMismatchException("Booking already has a full payment; duplicate payment is not allowed.");

            if (payment.AmountPaid <= 0 || payment.AmountPaid != booking.TotalAmount)
            {
                booking.Status = "PendingPayment";
                _bookingDao.Update(booking);
                throw new PaymentMismatchException(payment.AmountPaid <= 0
                    ? "Payment amount must be greater than zero. Booking held in PendingPayment."
                    : "Payment does not match the full booking total. Booking held in PendingPayment.");
            }

            _paymentDao.RecordVerifiedPayment(payment);
            booking.Status = "Confirmed";
        }
    }
}

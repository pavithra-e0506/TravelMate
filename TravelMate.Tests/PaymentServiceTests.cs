using Moq;
using NUnit.Framework;
using TravelMate.App.Dao;
using TravelMate.App.Entity;
using TravelMate.App.Exceptions;
using TravelMate.App.Services;

namespace TravelMate.Tests;

[TestFixture]
public class PaymentServiceTests
{
    private Mock<IPaymentDao> paymentDao = null!;
    private Mock<IBookingDao> bookingDao = null!;
    private PaymentServiceImpl service = null!;

    [SetUp]
    public void SetUp()
    {
        paymentDao = new Mock<IPaymentDao>(); bookingDao = new Mock<IBookingDao>();
        service = new PaymentServiceImpl(paymentDao.Object, bookingDao.Object);
    }

    [Test]
    public void RecordPayment_ExactAmount_VerifiesPaymentAndConfirmsBooking()
    {
        var booking = new StandardBooking(5, new Customer { CustomerID = 1 }, DateTime.Today, DateTime.Today.AddDays(5), "Hotel", 10, "PendingPayment", 5500m);
        var payment = new Payment(0, 5, 5500m, DateTime.Today, "UPI");
        bookingDao.Setup(d => d.GetById(5)).Returns(booking); bookingDao.Setup(d => d.GetTotalPaid(5)).Returns(0m);
        service.RecordPayment(payment);
        paymentDao.Verify(d => d.RecordVerifiedPayment(payment), Times.Once);
        Assert.That(booking.Status, Is.EqualTo("Confirmed"));
    }

    [Test]
    public void RecordPayment_CancelledBooking_ThrowsCancellationException()
    {
        var booking = new StandardBooking(5, new Customer { CustomerID = 1 }, DateTime.Today, DateTime.Today.AddDays(5), "Hotel", 10, "Cancelled", 5500m);
        bookingDao.Setup(d => d.GetById(5)).Returns(booking);
        Assert.Throws<BookingCancellationException>(() => service.RecordPayment(new Payment(0, 5, 5500m, DateTime.Today, "UPI")));
    }

    [TestCase(0)][TestCase(-100)]
    public void RecordPayment_NonPositiveAmount_ThrowsMismatchAndHoldsPending(decimal amount)
    {
        var booking = new StandardBooking(5, new Customer { CustomerID = 1 }, DateTime.Today, DateTime.Today.AddDays(5), "Hotel", 10, "Confirmed", 5500m);
        bookingDao.Setup(d => d.GetById(5)).Returns(booking); bookingDao.Setup(d => d.GetTotalPaid(5)).Returns(0m);
        Assert.Throws<PaymentMismatchException>(() => service.RecordPayment(new Payment(0, 5, amount, DateTime.Today, "UPI")));
        Assert.That(booking.Status, Is.EqualTo("PendingPayment"));
    }

    [TestCase(1000)][TestCase(6000)]
    public void RecordPayment_UnderOrOverpay_ThrowsMismatchAndHoldsPending(decimal amount)
    {
        var booking = new StandardBooking(5, new Customer { CustomerID = 1 }, DateTime.Today, DateTime.Today.AddDays(5), "Hotel", 10, "Confirmed", 5500m);
        bookingDao.Setup(d => d.GetById(5)).Returns(booking); bookingDao.Setup(d => d.GetTotalPaid(5)).Returns(0m);
        Assert.Throws<PaymentMismatchException>(() => service.RecordPayment(new Payment(0, 5, amount, DateTime.Today, "UPI")));
        Assert.That(booking.Status, Is.EqualTo("PendingPayment"));
        bookingDao.Verify(d => d.Update(booking), Times.Once);
    }

    [Test]
    public void RecordPayment_DuplicateFullPayment_ThrowsMismatch()
    {
        var booking = new StandardBooking(5, new Customer { CustomerID = 1 }, DateTime.Today, DateTime.Today.AddDays(5), "Hotel", 10, "Confirmed", 5500m);
        bookingDao.Setup(d => d.GetById(5)).Returns(booking); bookingDao.Setup(d => d.GetTotalPaid(5)).Returns(5500m);
        Assert.Throws<PaymentMismatchException>(() => service.RecordPayment(new Payment(0, 5, 5500m, DateTime.Today, "UPI")));
        paymentDao.Verify(d => d.RecordVerifiedPayment(It.IsAny<Payment>()), Times.Never);
    }

    [Test]
    public void PaymentCrudMethods_DelegateToPaymentDao()
    {
        var payment = new Payment(3, 5, 100m, DateTime.Today, "Cash");
        service.AddPayment(payment); service.UpdatePayment(payment); service.DeletePayment(3);
        paymentDao.Verify(d => d.Add(payment), Times.Once);
        paymentDao.Verify(d => d.Update(payment), Times.Once);
        paymentDao.Verify(d => d.Delete(3), Times.Once);
    }
}

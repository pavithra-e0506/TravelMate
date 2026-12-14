using TravelMate.App.Entity;

namespace TravelMate.App.Dao
{
    public interface IPaymentDao
    {
        Payment GetById(int paymentId);
        List<Payment> GetAll();
        void Add(Payment payment);
        void Update(Payment payment);
        void Delete(int paymentId);
        void RecordVerifiedPayment(Payment payment);
    }
}

using Microsoft.Data.SqlClient;
using TravelMate.App.Entity;
using TravelMate.App.Util;

namespace TravelMate.App.Dao
{
    public class PaymentDaoSql : IPaymentDao
    {
        public Payment GetById(int paymentId)
        {
            var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("SELECT PaymentID,BookingID,AmountPaid,PaymentDate,Method FROM Payment WHERE PaymentID=@Id", connection);
            command.Parameters.AddWithValue("@Id", paymentId);
            using var reader = command.ExecuteReader();
            return reader.Read() ? Map(reader) : throw new KeyNotFoundException($"Payment {paymentId} was not found.");
        }

        public List<Payment> GetAll()
        {
            var items = new List<Payment>();
            var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("SELECT PaymentID,BookingID,AmountPaid,PaymentDate,Method FROM Payment ORDER BY PaymentID", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read()) items.Add(Map(reader));
            return items;
        }

        public void Add(Payment payment)
        {
            var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("INSERT INTO Payment (BookingID,AmountPaid,PaymentDate,Method) VALUES (@Booking,@Amount,@Date,@Method); SELECT SCOPE_IDENTITY();", connection);
            AddParameters(command, payment);
            payment.PaymentID = Convert.ToInt32(command.ExecuteScalar());
        }

        public void Update(Payment payment)
        {
            var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("UPDATE Payment SET BookingID=@Booking,AmountPaid=@Amount,PaymentDate=@Date,Method=@Method WHERE PaymentID=@Id", connection);
            AddParameters(command, payment); command.Parameters.AddWithValue("@Id", payment.PaymentID);
            if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException($"Payment {payment.PaymentID} was not found.");
        }

        public void Delete(int paymentId)
        {
            var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("DELETE FROM Payment WHERE PaymentID=@Id", connection);
            command.Parameters.AddWithValue("@Id", paymentId);
            if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException($"Payment {paymentId} was not found.");
        }

        public void RecordVerifiedPayment(Payment payment)
        {
            var connection = DBConnection.GetConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                using var insert = new SqlCommand("INSERT INTO Payment (BookingID,AmountPaid,PaymentDate,Method) VALUES (@Booking,@Amount,@Date,@Method); SELECT SCOPE_IDENTITY();", connection, transaction);
                AddParameters(insert, payment);
                payment.PaymentID = Convert.ToInt32(insert.ExecuteScalar());

                using var confirm = new SqlCommand("UPDATE Booking SET Status='Confirmed' WHERE BookingID=@Booking", connection, transaction);
                confirm.Parameters.AddWithValue("@Booking", payment.BookingID);
                if (confirm.ExecuteNonQuery() == 0) throw new KeyNotFoundException($"Booking {payment.BookingID} was not found.");
                transaction.Commit();
            }
            catch { transaction.Rollback(); throw; }
        }

        private static void AddParameters(SqlCommand command, Payment payment)
        {
            command.Parameters.AddWithValue("@Booking", payment.BookingID);
            command.Parameters.AddWithValue("@Amount", payment.AmountPaid);
            command.Parameters.AddWithValue("@Date", payment.PaymentDate.Date);
            command.Parameters.AddWithValue("@Method", payment.Method);
        }

        private static Payment Map(SqlDataReader reader) => new(reader.GetInt32(0), reader.GetInt32(1), reader.GetDecimal(2), reader.GetDateTime(3), reader.GetString(4));
    }
}

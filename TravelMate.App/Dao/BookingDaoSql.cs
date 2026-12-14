using Microsoft.Data.SqlClient;
using TravelMate.App.Entity;
using TravelMate.App.Util;

namespace TravelMate.App.Dao
{
    public class BookingDaoSql : IBookingDao
    {
        public Booking GetById(int bookingId)
        {
            var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("SELECT BookingID,CustomerID,BookingDate,BookingType,ReferenceID,Status,TotalAmount FROM Booking WHERE BookingID=@Id", connection);
            command.Parameters.AddWithValue("@Id", bookingId);
            using var reader = command.ExecuteReader();
            return reader.Read() ? Map(reader) : throw new KeyNotFoundException($"Booking {bookingId} was not found.");
        }

        public List<Booking> GetAll()
        {
            var items = new List<Booking>();
            var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("SELECT BookingID,CustomerID,BookingDate,BookingType,ReferenceID,Status,TotalAmount FROM Booking ORDER BY BookingID", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read()) items.Add(Map(reader));
            return items;
        }

        public void Add(Booking booking)
        {
            var connection = DBConnection.GetConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                DecrementInventory(booking.BookingType, booking.ReferenceID, connection, transaction);
                using var command = new SqlCommand("INSERT INTO Booking (CustomerID,BookingDate,BookingType,ReferenceID,Status,TotalAmount) VALUES (@Customer,@BookingDate,@Type,@Reference,@Status,@Total); SELECT SCOPE_IDENTITY();", connection, transaction);
                command.Parameters.AddWithValue("@Customer", booking.CustomerID);
                command.Parameters.AddWithValue("@BookingDate", booking.BookingDate.Date);
                command.Parameters.AddWithValue("@Type", booking.BookingType);
                command.Parameters.AddWithValue("@Reference", booking.ReferenceID);
                command.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(booking.Status) ? "Confirmed" : booking.Status);
                command.Parameters.AddWithValue("@Total", booking.TotalAmount);
                booking.BookingID = Convert.ToInt32(command.ExecuteScalar());
                transaction.Commit();
            }
            catch { transaction.Rollback(); throw; }
        }

        public void Update(Booking booking)
        {
            var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("UPDATE Booking SET CustomerID=@Customer,BookingDate=@BookingDate,BookingType=@Type,ReferenceID=@Reference,Status=@Status,TotalAmount=@Total WHERE BookingID=@Id", connection);
            command.Parameters.AddWithValue("@Id", booking.BookingID);
            command.Parameters.AddWithValue("@Customer", booking.CustomerID);
            command.Parameters.AddWithValue("@BookingDate", booking.BookingDate.Date);
            command.Parameters.AddWithValue("@Type", booking.BookingType);
            command.Parameters.AddWithValue("@Reference", booking.ReferenceID);
            command.Parameters.AddWithValue("@Status", booking.Status);
            command.Parameters.AddWithValue("@Total", booking.TotalAmount);
            if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException($"Booking {booking.BookingID} was not found.");
        }

        public void Delete(int bookingId)
        {
            var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("DELETE FROM Booking WHERE BookingID=@Id", connection);
            command.Parameters.AddWithValue("@Id", bookingId);
            if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException($"Booking {bookingId} was not found.");
        }

        public void Cancel(int bookingId)
        {
            var booking = GetById(bookingId);
            var connection = DBConnection.GetConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                using var command = new SqlCommand("UPDATE Booking SET Status='Cancelled' WHERE BookingID=@Id", connection, transaction);
                command.Parameters.AddWithValue("@Id", bookingId);
                if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException($"Booking {bookingId} was not found.");
                IncrementInventory(booking.BookingType, booking.ReferenceID, connection, transaction);
                transaction.Commit();
            }
            catch { transaction.Rollback(); throw; }
        }

        public decimal GetTotalPaid(int bookingId)
        {
            var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("SELECT ISNULL(SUM(AmountPaid),0) FROM Payment WHERE BookingID=@Id", connection);
            command.Parameters.AddWithValue("@Id", bookingId);
            return Convert.ToDecimal(command.ExecuteScalar());
        }

        public async Task<PackageBooking> AddPackageAsync(PackageBooking package)
        {
            await Task.Yield();
            var connection = DBConnection.GetConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                if (package.Flight != null) DecrementInventory("Flight", package.Flight.FlightID, connection, transaction);
                if (package.Hotel != null) DecrementInventory("Hotel", package.Hotel.HotelID, connection, transaction, package.Nights);
                if (package.Tour != null) DecrementInventory("Tour", package.Tour.TourID, connection, transaction);
                using var command = new SqlCommand("INSERT INTO Booking (CustomerID,BookingDate,BookingType,ReferenceID,Status,TotalAmount) VALUES (@Customer,@BookingDate,'Package',@Reference,'Confirmed',@Total); SELECT SCOPE_IDENTITY();", connection, transaction);
                command.Parameters.AddWithValue("@Customer", package.CustomerID);
                command.Parameters.AddWithValue("@BookingDate", package.BookingDate.Date);
                command.Parameters.AddWithValue("@Reference", package.ReferenceID);
                command.Parameters.AddWithValue("@Total", package.TotalAmount);
                package.BookingID = Convert.ToInt32(command.ExecuteScalar());
                transaction.Commit();
                return package;
            }
            catch { transaction.Rollback(); throw; }
        }

        private static void DecrementInventory(string type, int id, SqlConnection connection, SqlTransaction transaction, int quantity = 1)
        {
            var sql = type.ToLowerInvariant() switch
            {
                "flight" => "UPDATE Flight SET SeatsAvailable=SeatsAvailable-@Quantity WHERE FlightID=@Id AND SeatsAvailable>=@Quantity",
                "hotel" => "UPDATE Hotel SET RoomsAvailable=RoomsAvailable-@Quantity WHERE HotelID=@Id AND RoomsAvailable>=@Quantity",
                "tour" => "UPDATE Tour SET SlotsAvailable=SlotsAvailable-@Quantity WHERE TourID=@Id AND SlotsAvailable>=@Quantity",
                _ => throw new ArgumentException("Invalid booking type.")
            };
            using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.AddWithValue("@Id", id); command.Parameters.AddWithValue("@Quantity", quantity);
            if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException($"Inventory unavailable for {type} #{id}.");
        }

        private static void IncrementInventory(string type, int id, SqlConnection connection, SqlTransaction transaction)
        {
            var sql = type.ToLowerInvariant() switch
            {
                "flight" => "UPDATE Flight SET SeatsAvailable=SeatsAvailable+1 WHERE FlightID=@Id",
                "hotel" => "UPDATE Hotel SET RoomsAvailable=RoomsAvailable+1 WHERE HotelID=@Id",
                "tour" => "UPDATE Tour SET SlotsAvailable=SlotsAvailable+1 WHERE TourID=@Id",
                _ => throw new ArgumentException("Invalid booking type.")
            };
            using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.AddWithValue("@Id", id);
            command.ExecuteNonQuery();
        }

        private static Booking Map(SqlDataReader reader)
        {
            var bookingDate = reader.GetDateTime(2);
            return new StandardBooking(reader.GetInt32(0), new Customer { CustomerID = reader.GetInt32(1) }, bookingDate,
                bookingDate.AddDays(14), reader.GetString(3), reader.GetInt32(4), reader.GetString(5), reader.GetDecimal(6));
        }
    }
}

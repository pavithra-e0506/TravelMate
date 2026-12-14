using Microsoft.Data.SqlClient;
using TravelMate.App.Entity;
using TravelMate.App.Util;

namespace TravelMate.App.Dao
{
    public class TourDaoSql : ITourDao
    {
        public Tour GetById(int tourId)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("SELECT TourID,TourName,City,SlotsAvailable,Price FROM Tour WHERE TourID=@Id", connection);
            command.Parameters.AddWithValue("@Id", tourId);
            using var reader = command.ExecuteReader();
            return reader.Read() ? Map(reader) : throw new KeyNotFoundException($"Tour {tourId} was not found.");
        }

        public List<Tour> GetAll()
        {
            var items = new List<Tour>();
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("SELECT TourID,TourName,City,SlotsAvailable,Price FROM Tour ORDER BY TourID", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read()) items.Add(Map(reader));
            return items;
        }

        public void Add(Tour tour)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("INSERT INTO Tour (TourName,City,SlotsAvailable,Price) VALUES (@Name,@City,@Slots,@Price); SELECT SCOPE_IDENTITY();", connection);
            AddParameters(command, tour);
            tour.TourID = Convert.ToInt32(command.ExecuteScalar());
        }

        public void Update(Tour tour)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("UPDATE Tour SET TourName=@Name,City=@City,SlotsAvailable=@Slots,Price=@Price WHERE TourID=@Id", connection);
            AddParameters(command, tour); command.Parameters.AddWithValue("@Id", tour.TourID);
            if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException($"Tour {tour.TourID} was not found.");
        }

        public void Delete(int tourId)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("DELETE FROM Tour WHERE TourID=@Id", connection);
            command.Parameters.AddWithValue("@Id", tourId);
            if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException($"Tour {tourId} was not found.");
        }

        private static void AddParameters(SqlCommand command, Tour tour)
        {
            command.Parameters.AddWithValue("@Name", tour.TourName);
            command.Parameters.AddWithValue("@City", tour.City);
            command.Parameters.AddWithValue("@Slots", tour.SlotsAvailable);
            command.Parameters.AddWithValue("@Price", tour.Price);
        }

        private static Tour Map(SqlDataReader reader) => new(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3), reader.GetDecimal(4));
    }
}

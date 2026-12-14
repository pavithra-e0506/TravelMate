using Microsoft.Data.SqlClient;
using TravelMate.App.Entity;
using TravelMate.App.Util;

namespace TravelMate.App.Dao
{
    public class HotelDaoSql : IHotelDao
    {
        public Hotel GetById(int hotelId)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("SELECT HotelID,HotelName,City,RoomsAvailable,PricePerNight FROM Hotel WHERE HotelID=@Id", connection);
            command.Parameters.AddWithValue("@Id", hotelId);
            using var reader = command.ExecuteReader();
            return reader.Read() ? Map(reader) : throw new KeyNotFoundException($"Hotel {hotelId} was not found.");
        }

        public List<Hotel> GetAll()
        {
            var items = new List<Hotel>();
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("SELECT HotelID,HotelName,City,RoomsAvailable,PricePerNight FROM Hotel ORDER BY HotelID", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read()) items.Add(Map(reader));
            return items;
        }

        public void Add(Hotel hotel)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("INSERT INTO Hotel (HotelName,City,RoomsAvailable,PricePerNight) VALUES (@Name,@City,@Rooms,@Price); SELECT SCOPE_IDENTITY();", connection);
            AddParameters(command, hotel);
            hotel.HotelID = Convert.ToInt32(command.ExecuteScalar());
        }

        public void Update(Hotel hotel)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("UPDATE Hotel SET HotelName=@Name,City=@City,RoomsAvailable=@Rooms,PricePerNight=@Price WHERE HotelID=@Id", connection);
            AddParameters(command, hotel); command.Parameters.AddWithValue("@Id", hotel.HotelID);
            if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException($"Hotel {hotel.HotelID} was not found.");
        }

        public void Delete(int hotelId)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("DELETE FROM Hotel WHERE HotelID=@Id", connection);
            command.Parameters.AddWithValue("@Id", hotelId);
            if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException($"Hotel {hotelId} was not found.");
        }

        private static void AddParameters(SqlCommand command, Hotel hotel)
        {
            command.Parameters.AddWithValue("@Name", hotel.HotelName);
            command.Parameters.AddWithValue("@City", hotel.City);
            command.Parameters.AddWithValue("@Rooms", hotel.RoomsAvailable);
            command.Parameters.AddWithValue("@Price", hotel.PricePerNight);
        }

        private static Hotel Map(SqlDataReader reader) => new(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3), reader.GetDecimal(4));
    }
}

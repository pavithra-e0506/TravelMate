using Microsoft.Data.SqlClient;
using TravelMate.App.Entity;
using TravelMate.App.Util;

namespace TravelMate.App.Dao
{
    public class FlightDaoSql : IFlightDao
    {
        public Flight GetById(int flightId)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("SELECT FlightID,FlightNumber,Origin,Destination,DepartureTime,SeatsAvailable,Price FROM Flight WHERE FlightID=@Id", connection);
            command.Parameters.AddWithValue("@Id", flightId);
            using var reader = command.ExecuteReader();
            return reader.Read() ? Map(reader) : throw new KeyNotFoundException($"Flight {flightId} was not found.");
        }

        public List<Flight> GetAll()
        {
            var items = new List<Flight>();
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("SELECT FlightID,FlightNumber,Origin,Destination,DepartureTime,SeatsAvailable,Price FROM Flight ORDER BY FlightID", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read()) items.Add(Map(reader));
            return items;
        }

        public void Add(Flight flight)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("INSERT INTO Flight (FlightNumber,Origin,Destination,DepartureTime,SeatsAvailable,Price) VALUES (@Number,@Origin,@Destination,@Departure,@Seats,@Price); SELECT SCOPE_IDENTITY();", connection);
            AddParameters(command, flight); command.Parameters.AddWithValue("@Departure", flight.DepartureTime);
            flight.FlightID = Convert.ToInt32(command.ExecuteScalar());
        }

        public void Update(Flight flight)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("UPDATE Flight SET FlightNumber=@Number,Origin=@Origin,Destination=@Destination,DepartureTime=@Departure,SeatsAvailable=@Seats,Price=@Price WHERE FlightID=@Id", connection);
            AddParameters(command, flight); command.Parameters.AddWithValue("@Id", flight.FlightID); command.Parameters.AddWithValue("@Departure", flight.DepartureTime);
            if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException($"Flight {flight.FlightID} was not found.");
        }

        public void Delete(int flightId)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("DELETE FROM Flight WHERE FlightID=@Id", connection);
            command.Parameters.AddWithValue("@Id", flightId);
            if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException($"Flight {flightId} was not found.");
        }

        private static void AddParameters(SqlCommand command, Flight flight)
        {
            command.Parameters.AddWithValue("@Number", flight.FlightNumber);
            command.Parameters.AddWithValue("@Origin", flight.Origin);
            command.Parameters.AddWithValue("@Destination", flight.Destination);
            command.Parameters.AddWithValue("@Seats", flight.SeatsAvailable);
            command.Parameters.AddWithValue("@Price", flight.Price);
        }

        private static Flight Map(SqlDataReader reader) => new(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetDateTime(4), reader.GetInt32(5), reader.GetDecimal(6));
    }
}

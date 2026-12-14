using Microsoft.Data.SqlClient;
using TravelMate.App.Entity;
using TravelMate.App.Util;

namespace TravelMate.App.Dao
{
    public class CustomerDaoSql : ICustomerDao
    {
        public Customer GetById(int customerId)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("SELECT CustomerID, FirstName, LastName, Email, PassportNumber FROM Customer WHERE CustomerID=@Id", connection);
            command.Parameters.AddWithValue("@Id", customerId);
            using var reader = command.ExecuteReader();
            return reader.Read() ? Map(reader) : throw new KeyNotFoundException($"Customer {customerId} was not found.");
        }

        public List<Customer> GetAll()
        {
            var items = new List<Customer>();
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("SELECT CustomerID, FirstName, LastName, Email, PassportNumber FROM Customer ORDER BY CustomerID", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read()) items.Add(Map(reader));
            return items;
        }

        public void Add(Customer customer)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("INSERT INTO Customer (FirstName,LastName,Email,PassportNumber) VALUES (@FirstName,@LastName,@Email,@Passport); SELECT SCOPE_IDENTITY();", connection);
            command.Parameters.AddWithValue("@FirstName", customer.FirstName.Trim());
            command.Parameters.AddWithValue("@LastName", customer.LastName.Trim());
            command.Parameters.AddWithValue("@Email", customer.Email.Trim());
            command.Parameters.AddWithValue("@Passport", (object?)customer.PassportNumber ?? DBNull.Value);
            customer.CustomerID = Convert.ToInt32(command.ExecuteScalar());
        }

        public void Update(Customer customer)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("UPDATE Customer SET FirstName=@FirstName,LastName=@LastName,Email=@Email,PassportNumber=@Passport WHERE CustomerID=@Id", connection);
            command.Parameters.AddWithValue("@Id", customer.CustomerID);
            command.Parameters.AddWithValue("@FirstName", customer.FirstName.Trim());
            command.Parameters.AddWithValue("@LastName", customer.LastName.Trim());
            command.Parameters.AddWithValue("@Email", customer.Email.Trim());
            command.Parameters.AddWithValue("@Passport", (object?)customer.PassportNumber ?? DBNull.Value);
            if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException($"Customer {customer.CustomerID} was not found.");
        }

        public void Delete(int customerId)
        {
            using var connection = DBConnection.GetConnection();
            using var command = new SqlCommand("DELETE FROM Customer WHERE CustomerID=@Id", connection);
            command.Parameters.AddWithValue("@Id", customerId);
            if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException($"Customer {customerId} was not found.");
        }

        private static Customer Map(SqlDataReader reader) => new(
            reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
            reader.IsDBNull(4) ? null : reader.GetString(4));
    }
}

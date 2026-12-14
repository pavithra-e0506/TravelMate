using System.Data;
using Microsoft.Data.SqlClient;

namespace TravelMate.App.Util
{
    public static class DBConnection
    {
        private static SqlConnection? _connection;

        public static SqlConnection GetConnection()
        {
            string connStr = PropertyUtil.GetPropertyString();

            if (_connection == null)
            {
                _connection = new SqlConnection(connStr);
            }
            else if (string.IsNullOrWhiteSpace(_connection.ConnectionString))
            {
                _connection.ConnectionString = connStr;
            }

            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }

            return _connection;
        }
    }
}
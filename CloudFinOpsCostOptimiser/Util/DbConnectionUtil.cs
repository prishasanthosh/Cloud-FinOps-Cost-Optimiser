using System.Data;
using Microsoft.Data.SqlClient;

namespace CloudFinOpsCostOptimiser.Util
{
    public static class DbConnectionUtil
    {
        private static SqlConnection? _connection;

        public static SqlConnection GetConnection()
        {
            string connectionString = PropertyReader.GetConnectionString();

            if (_connection == null || _connection.State == ConnectionState.Closed || _connection.State == ConnectionState.Broken)
            {
                _connection = new SqlConnection(connectionString);
                _connection.Open();
            }

            return _connection;
        }

        public static void CloseConnection()
        {
            if (_connection != null && _connection.State != ConnectionState.Closed)
            {
                _connection.Close();
                _connection.Dispose();
                _connection = null;
            }
        }
    }
}
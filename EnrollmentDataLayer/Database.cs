using Microsoft.Data.SqlClient;

namespace EnrollmentDataLayer
{
    // The one place that knows how to reach the database.
    internal static class Database
    {
        // Change Server= to match the SQL Server on your computer.
        private const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=EnrollmentDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection Open()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }
    }
}

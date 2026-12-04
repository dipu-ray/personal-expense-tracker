using Microsoft.Data.SqlClient;

namespace PersonalExpenseTracker.Data
{
    public static class DatabaseHelper
    {
        private const string ConnectionString =
            "Server=(localdb)\\MSSQLLocalDB;Database=PersonalExpenseTracker;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Database connection failed: " + ex.Message);
                return false;
            }
        }
    }
}
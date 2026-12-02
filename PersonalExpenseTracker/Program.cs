using Microsoft.Data.SqlClient;

Console.WriteLine("===== Personal Expense Tracker =====");

var connectionString =
    "Server=(localdb)\\MSSQLLocalDB;Database=PersonalExpenseTracker;Trusted_Connection=True;TrustServerCertificate=True;";

try
{
    using var connection = new SqlConnection(connectionString);
    connection.Open();
    Console.WriteLine("SQL Server connection works!");
}
catch (Exception ex)
{
    Console.WriteLine("Connection failed: " + ex.Message);
}

Console.WriteLine("Press any key to exit...");
Console.ReadKey();
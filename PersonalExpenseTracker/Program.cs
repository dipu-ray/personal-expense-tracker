using PersonalExpenseTracker.Data;

Console.WriteLine("===== Personal Expense Tracker =====");

if (DatabaseHelper.TestConnection())
{
    Console.WriteLine("Database connected successfully!");

    using var connection = DatabaseHelper.GetConnection();
    connection.Open();

    using var command = new Microsoft.Data.SqlClient.SqlCommand(
        "SELECT Id, Name FROM Categories ORDER BY Id ASC", connection);
    using var reader = command.ExecuteReader();

    Console.WriteLine("\nCategories:");
    while (reader.Read())
    {
        Console.WriteLine($"{reader["Id"]}. {reader["Name"]}");
    }
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
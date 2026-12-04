using PersonalExpenseTracker.Models;

Console.WriteLine("===== Models Test =====\n");

Transaction expense = new Expense
{
    Id = 1,
    Amount = 250.50m,
    Date = DateTime.Today,
    Description = "Lunch",
    CategoryId = 1,
    CategoryName = "Food",
    PaymentMethod = PaymentMethod.BKash
};

Transaction income = new Income
{
    Id = 1,
    Amount = 30000m,
    Date = DateTime.Today,
    Source = "Salary"
};

// Polymorphism: Same method, different output
List<Transaction> transactions = new() { expense, income };
foreach (var t in transactions)
{
    Console.WriteLine(t.GetSummary());
}

// Encapsulation test: Prevents negative amounts
try
{
    expense.Amount = -100;
}
catch (ArgumentException ex)
{
    Console.WriteLine("\nError caught: " + ex.Message);
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
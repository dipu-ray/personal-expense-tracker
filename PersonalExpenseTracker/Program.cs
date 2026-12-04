using PersonalExpenseTracker.Data;
using PersonalExpenseTracker.Services;
using PersonalExpenseTracker.UI;
using PersonalExpenseTracker.Utilities;

if (!DatabaseHelper.TestConnection())
{
    Console.WriteLine("Cannot start: database connection failed.");
    Console.ReadKey();
    return;
}

// Create and wire up dependencies
var categoryRepository = new CategoryRepository();
var categoryService = new CategoryService(categoryRepository);
var categoryMenu = new CategoryMenu(categoryService);

while (true)
{
    Console.Clear();
    Console.WriteLine("===== Personal Expense & Budget Tracker =====");
    Console.WriteLine("1. Manage Categories");
    Console.WriteLine("0. Exit");

    int choice = ConsoleHelper.ReadInt("\nChoose an option: ");

    switch (choice)
    {
        case 1:
            categoryMenu.Show();
            break;
        case 0:
            Console.WriteLine("Goodbye!");
            return;
        default:
            ConsoleHelper.ShowMessage(false, "Invalid option.");
            ConsoleHelper.Pause();
            break;
    }
}
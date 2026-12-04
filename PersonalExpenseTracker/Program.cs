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

// Repositories
var categoryRepository = new CategoryRepository();
var expenseRepository = new ExpenseRepository();

// Services
var categoryService = new CategoryService(categoryRepository);
var expenseService = new ExpenseService(expenseRepository, categoryRepository);

// Menus
var categoryMenu = new CategoryMenu(categoryService);
var expenseMenu = new ExpenseMenu(expenseService, categoryService);

while (true)
{
    Console.Clear();
    Console.WriteLine("===== Personal Expense & Budget Tracker =====");
    Console.WriteLine("1. Manage Expenses");
    Console.WriteLine("2. Manage Categories");
    Console.WriteLine("0. Exit");

    int choice = ConsoleHelper.ReadInt("\nChoose an option: ");

    switch (choice)
    {
        case 1:
            expenseMenu.Show();
            break;
        case 2:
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
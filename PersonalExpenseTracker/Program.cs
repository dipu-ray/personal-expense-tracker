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
var incomeRepository = new IncomeRepository();
var budgetRepository = new BudgetRepository();
var reportRepository = new ReportRepository();

// Services
var categoryService = new CategoryService(categoryRepository);
var expenseService = new ExpenseService(expenseRepository, categoryRepository);
var incomeService = new IncomeService(incomeRepository);
var budgetService = new BudgetService(budgetRepository, categoryRepository);
var reportService = new ReportService(reportRepository);

// Menus
var categoryMenu = new CategoryMenu(categoryService);
var expenseMenu = new ExpenseMenu(expenseService, categoryService, budgetService);
var incomeMenu = new IncomeMenu(incomeService);
var budgetMenu = new BudgetMenu(budgetService, categoryService);
var reportMenu = new ReportMenu(reportService);
var searchMenu = new SearchMenu(expenseService, categoryService);

while (true)
{
    Console.WriteLine("1. Manage Expenses");
    Console.WriteLine("2. Manage Incomes");
    Console.WriteLine("3. Manage Budgets");
    Console.WriteLine("4. Reports");
    Console.WriteLine("5. Search, Filter & Export");
    Console.WriteLine("6. Manage Categories");
    Console.WriteLine("0. Exit");

    int choice = ConsoleHelper.ReadInt("\nChoose an option: ");

    switch (choice)
    {
        case 1:
            expenseMenu.Show();
            break;
        case 2:
            incomeMenu.Show();
            break;
        case 3:
            budgetMenu.Show();
            break;
        case 4:
            reportMenu.Show();
            break;
        case 5:
            searchMenu.Show();
            break;
        case 6:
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
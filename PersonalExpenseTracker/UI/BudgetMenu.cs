using PersonalExpenseTracker.Models;
using PersonalExpenseTracker.Services;
using PersonalExpenseTracker.Utilities;

namespace PersonalExpenseTracker.UI
{
    public class BudgetMenu
    {
        private readonly BudgetService _budgetService;
        private readonly CategoryService _categoryService;

        public BudgetMenu(BudgetService budgetService, CategoryService categoryService)
        {
            _budgetService = budgetService;
            _categoryService = categoryService;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== Budget Management =====");
                Console.WriteLine("1. Set / Update Budget");
                Console.WriteLine("2. View Budget vs Spending");
                Console.WriteLine("3. View All Budgets");
                Console.WriteLine("4. Delete Budget");
                Console.WriteLine("0. Back");

                int choice = ConsoleHelper.ReadInt("\nChoose an option: ");

                switch (choice)
                {
                    case 1: SetBudget(); break;
                    case 2: ViewStatus(); break;
                    case 3: ViewAllBudgets(); Pause(); break;
                    case 4: DeleteBudget(); break;
                    case 0: return;
                    default:
                        ConsoleHelper.ShowMessage(false, "Invalid option.");
                        Pause();
                        break;
                }
            }
        }

        private static void Pause() => ConsoleHelper.Pause();

        private void SetBudget()
        {
            Console.WriteLine("\n--- Set Budget ---");

            Console.WriteLine("Categories:");
            foreach (var c in _categoryService.GetAllCategories())
                Console.WriteLine($"  {c}");

            int categoryId = ConsoleHelper.ReadInt("Category ID: ");
            int month = ConsoleHelper.ReadInt("Month (1-12): ");
            int year = ConsoleHelper.ReadInt("Year (e.g., 2026): ");
            decimal limit = ConsoleHelper.ReadDecimal("Budget limit (BDT): ");

            var (success, message) = _budgetService.SetBudget(categoryId, month, year, limit);
            ConsoleHelper.ShowMessage(success, message);
            Pause();
        }

        private void ViewStatus()
        {
            Console.WriteLine("\n--- Budget vs Spending ---");
            int month = ConsoleHelper.ReadInt("Month (1-12): ");
            int year = ConsoleHelper.ReadInt("Year (e.g., 2026): ");

            var statuses = _budgetService.GetBudgetStatus(month, year);

            if (statuses.Count == 0)
            {
                Console.WriteLine("No budgets set for this month.");
                Pause();
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"Category",-15} {"Budget",12} {"Spent",12} {"Left",12} {"Used",7}  Status");
            Console.WriteLine(new string('-', 70));

            foreach (var s in statuses)
            {
                Console.ForegroundColor = s.State switch
                {
                    "EXCEEDED" => ConsoleColor.Red,
                    "WARNING" => ConsoleColor.Yellow,
                    _ => ConsoleColor.Green
                };

                Console.WriteLine(
                    $"{s.CategoryName,-15} {s.LimitAmount,12:N2} {s.SpentAmount,12:N2} " +
                    $"{s.RemainingAmount,12:N2} {s.PercentUsed,6}%  {s.State}");
            }

            Console.ResetColor();
            Console.WriteLine(new string('-', 70));
            Console.WriteLine($"{"TOTAL",-15} {statuses.Sum(s => s.LimitAmount),12:N2} " +
                              $"{statuses.Sum(s => s.SpentAmount),12:N2}");
            Pause();
        }

        private void ViewAllBudgets()
        {
            Console.WriteLine("\n--- All Budgets ---");
            var budgets = _budgetService.GetAllBudgets();

            if (budgets.Count == 0)
            {
                Console.WriteLine("No budgets found.");
                return;
            }

            foreach (var b in budgets)
                Console.WriteLine(
                    $"[{b.Id,3}] {b.Month:00}/{b.Year} | {b.CategoryName,-15} | {b.LimitAmount,10:N2} BDT");
        }

        private void DeleteBudget()
        {
            Console.WriteLine("\n--- Delete Budget ---");
            ViewAllBudgets();

            int id = ConsoleHelper.ReadInt("\nEnter budget ID to delete: ");
            string confirm = ConsoleHelper.ReadString("Are you sure? (y/n): ");

            if (!confirm.Trim().Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Cancelled.");
                Pause();
                return;
            }

            var (success, message) = _budgetService.DeleteBudget(id);
            ConsoleHelper.ShowMessage(success, message);
            Pause();
        }
    }
}
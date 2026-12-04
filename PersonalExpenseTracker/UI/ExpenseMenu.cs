using PersonalExpenseTracker.Models;
using PersonalExpenseTracker.Services;
using PersonalExpenseTracker.Utilities;

namespace PersonalExpenseTracker.UI
{
    public class ExpenseMenu
    {
        private readonly ExpenseService _expenseService;
        private readonly CategoryService _categoryService;
        private readonly BudgetService _budgetService;

        public ExpenseMenu(
            ExpenseService expenseService,
            CategoryService categoryService,
            BudgetService budgetService)
        {
            _expenseService = expenseService;
            _categoryService = categoryService;
            _budgetService = budgetService;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== Expense Management =====");
                Console.WriteLine("1. View Expenses");
                Console.WriteLine("2. Add Expense");
                Console.WriteLine("3. Edit Expense");
                Console.WriteLine("4. Delete Expense");
                Console.WriteLine("0. Back");

                int choice = ConsoleHelper.ReadInt("\nChoose an option: ");

                switch (choice)
                {
                    case 1: ViewExpenses(); break;
                    case 2: AddExpense(); break;
                    case 3: EditExpense(); break;
                    case 4: DeleteExpense(); break;
                    case 0: return;
                    default:
                        ConsoleHelper.ShowMessage(false, "Invalid option.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        private void ViewExpenses()
        {
            Console.WriteLine("\n--- All Expenses ---");
            PrintExpenseList();
            ConsoleHelper.Pause();
        }

        private void PrintExpenseList()
        {
            var expenses = _expenseService.GetAllExpenses();

            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses found.");
                return;
            }

            foreach (var e in expenses)
                Console.WriteLine($"[{e.Id,3}] {e.GetSummary()}  {e.Description}");

            Console.WriteLine($"\nTotal: {expenses.Sum(e => e.Amount):N2} BDT");
        }

        private void AddExpense()
        {
            Console.WriteLine("\n--- Add Expense ---");

            var expense = ReadExpenseDetails(new Expense());
            if (expense == null) return;

            var (success, message) = _expenseService.AddExpense(expense);
            ConsoleHelper.ShowMessage(success, message);

            // Check budget and display an alert if the expense is added successfully
            if (success)
            {
                string? warning = _budgetService.CheckBudgetWarning(expense.CategoryId, expense.Date);
                if (warning != null)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n" + warning);
                    Console.ResetColor();
                }
            }

            ConsoleHelper.Pause();
        }

        private void EditExpense()
        {
            Console.WriteLine("\n--- Edit Expense ---");
            PrintExpenseList();

            int id = ConsoleHelper.ReadInt("\nEnter expense ID to edit: ");
            var existing = _expenseService.GetExpense(id);

            if (existing == null)
            {
                ConsoleHelper.ShowMessage(false, "Expense not found.");
                ConsoleHelper.Pause();
                return;
            }

            Console.WriteLine("\nEnter new details:");
            var updated = ReadExpenseDetails(new Expense { Id = existing.Id });
            if (updated == null) return;

            var (success, message) = _expenseService.UpdateExpense(updated);
            ConsoleHelper.ShowMessage(success, message);

            // Check budget after editing as well
            if (success)
            {
                string? warning = _budgetService.CheckBudgetWarning(updated.CategoryId, updated.Date);
                if (warning != null)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n" + warning);
                    Console.ResetColor();
                }
            }

            ConsoleHelper.Pause();
        }

        private void DeleteExpense()
        {
            Console.WriteLine("\n--- Delete Expense ---");
            PrintExpenseList();

            int id = ConsoleHelper.ReadInt("\nEnter expense ID to delete: ");
            string confirm = ConsoleHelper.ReadString("Are you sure? (y/n): ");

            if (!confirm.Trim().Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Cancelled.");
                ConsoleHelper.Pause();
                return;
            }

            var (success, message) = _expenseService.DeleteExpense(id);
            ConsoleHelper.ShowMessage(success, message);
            ConsoleHelper.Pause();
        }

        // Same input code is used for both adding and editing
        private Expense? ReadExpenseDetails(Expense expense)
        {
            var categories = _categoryService.GetAllCategories();
            if (categories.Count == 0)
            {
                ConsoleHelper.ShowMessage(false, "No categories available. Add one first.");
                ConsoleHelper.Pause();
                return null;
            }

            decimal amount = ConsoleHelper.ReadDecimal("Amount (BDT): ");
            if (amount <= 0)
            {
                ConsoleHelper.ShowMessage(false, "Amount must be greater than zero.");
                ConsoleHelper.Pause();
                return null;
            }
            expense.Amount = amount;

            Console.WriteLine("\nCategories:");
            foreach (var c in categories)
                Console.WriteLine($"  {c}");

            expense.CategoryId = ConsoleHelper.ReadInt("Category ID: ");
            expense.Date = ConsoleHelper.ReadDate("Date");
            expense.PaymentMethod = ConsoleHelper.ReadEnum<PaymentMethod>("\nPayment method:");

            string description = ConsoleHelper.ReadString("Description (optional): ").Trim();
            expense.Description = string.IsNullOrEmpty(description) ? null : description;

            return expense;
        }
    }
}
using PersonalExpenseTracker.Models;
using PersonalExpenseTracker.Services;
using PersonalExpenseTracker.Utilities;

namespace PersonalExpenseTracker.UI
{
    public class IncomeMenu
    {
        private readonly IncomeService _service;

        public IncomeMenu(IncomeService service)
        {
            _service = service;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== Income Management =====");
                Console.WriteLine("1. View Incomes");
                Console.WriteLine("2. Add Income");
                Console.WriteLine("3. Edit Income");
                Console.WriteLine("4. Delete Income");
                Console.WriteLine("0. Back");

                int choice = ConsoleHelper.ReadInt("\nChoose an option: ");

                switch (choice)
                {
                    case 1: ViewIncomes(); break;
                    case 2: AddIncome(); break;
                    case 3: EditIncome(); break;
                    case 4: DeleteIncome(); break;
                    case 0: return;
                    default:
                        ConsoleHelper.ShowMessage(false, "Invalid option.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        private void ViewIncomes()
        {
            Console.WriteLine("\n--- All Incomes ---");
            PrintIncomeList();
            ConsoleHelper.Pause();
        }

        private void PrintIncomeList()
        {
            var incomes = _service.GetAllIncomes();

            if (incomes.Count == 0)
            {
                Console.WriteLine("No incomes found.");
                return;
            }

            foreach (var i in incomes)
                Console.WriteLine($"[{i.Id,3}] {i.GetSummary()}  {i.Description}");

            Console.WriteLine($"\nTotal: {incomes.Sum(i => i.Amount):N2} BDT");
        }

        private void AddIncome()
        {
            Console.WriteLine("\n--- Add Income ---");

            var income = ReadIncomeDetails(new Income());
            if (income == null) return;

            var (success, message) = _service.AddIncome(income);
            ConsoleHelper.ShowMessage(success, message);
            ConsoleHelper.Pause();
        }

        private void EditIncome()
        {
            Console.WriteLine("\n--- Edit Income ---");
            PrintIncomeList();

            int id = ConsoleHelper.ReadInt("\nEnter income ID to edit: ");
            var existing = _service.GetIncome(id);

            if (existing == null)
            {
                ConsoleHelper.ShowMessage(false, "Income not found.");
                ConsoleHelper.Pause();
                return;
            }

            Console.WriteLine("\nEnter new details:");
            var updated = ReadIncomeDetails(new Income { Id = existing.Id });
            if (updated == null) return;

            var (success, message) = _service.UpdateIncome(updated);
            ConsoleHelper.ShowMessage(success, message);
            ConsoleHelper.Pause();
        }

        private void DeleteIncome()
        {
            Console.WriteLine("\n--- Delete Income ---");
            PrintIncomeList();

            int id = ConsoleHelper.ReadInt("\nEnter income ID to delete: ");
            string confirm = ConsoleHelper.ReadString("Are you sure? (y/n): ");

            if (!confirm.Trim().Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Cancelled.");
                ConsoleHelper.Pause();
                return;
            }

            var (success, message) = _service.DeleteIncome(id);
            ConsoleHelper.ShowMessage(success, message);
            ConsoleHelper.Pause();
        }

        private Income? ReadIncomeDetails(Income income)
        {
            decimal amount = ConsoleHelper.ReadDecimal("Amount (BDT): ");
            if (amount <= 0)
            {
                ConsoleHelper.ShowMessage(false, "Amount must be greater than zero.");
                ConsoleHelper.Pause();
                return null;
            }
            income.Amount = amount;

            income.Source = ConsoleHelper.ReadString("Source (e.g., Salary, Freelance, Gift): ").Trim();
            income.Date = ConsoleHelper.ReadDate("Date");

            string description = ConsoleHelper.ReadString("Description (optional): ").Trim();
            income.Description = string.IsNullOrEmpty(description) ? null : description;

            return income;
        }
    }
}
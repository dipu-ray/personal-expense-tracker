using PersonalExpenseTracker.Services;
using PersonalExpenseTracker.Utilities;

namespace PersonalExpenseTracker.UI
{
    public class ReportMenu
    {
        private readonly ReportService _service;

        public ReportMenu(ReportService service)
        {
            _service = service;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== Reports =====");
                Console.WriteLine("1. Monthly Summary");
                Console.WriteLine("2. Category-wise Expense Breakdown");
                Console.WriteLine("3. Top 5 Expenses");
                Console.WriteLine("4. Custom Date Range Report");
                Console.WriteLine("0. Back");

                int choice = ConsoleHelper.ReadInt("\nChoose an option: ");

                switch (choice)
                {
                    case 1: MonthlySummary(); break;
                    case 2: CategoryBreakdown(); break;
                    case 3: TopExpenses(); break;
                    case 4: DateRangeReport(); break;
                    case 0: return;
                    default:
                        ConsoleHelper.ShowMessage(false, "Invalid option.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        private bool ReadMonth(out DateTime from, out DateTime to)
        {
            from = to = DateTime.Today;

            int month = ConsoleHelper.ReadInt("Month (1-12): ");
            int year = ConsoleHelper.ReadInt("Year (e.g., 2026): ");

            string? error = _service.ValidateMonth(month, year);
            if (error != null)
            {
                ConsoleHelper.ShowMessage(false, error);
                ConsoleHelper.Pause();
                return false;
            }

            (from, to) = _service.GetMonthRange(month, year);
            return true;
        }

        private bool ReadRange(out DateTime from, out DateTime to)
        {
            from = to = DateTime.Today;

            from = ConsoleHelper.ReadDate("From date");
            to = ConsoleHelper.ReadDate("To date");

            string? error = _service.ValidateRange(from, to);
            if (error != null)
            {
                ConsoleHelper.ShowMessage(false, error);
                ConsoleHelper.Pause();
                return false;
            }

            return true;
        }

        private void MonthlySummary()
        {
            Console.WriteLine("\n--- Monthly Summary ---");
            if (!ReadMonth(out var from, out var to)) return;

            PrintSummary(from, to);
            ConsoleHelper.Pause();
        }

        private void PrintSummary(DateTime from, DateTime to)
        {
            var summary = _service.GetSummary(from, to);

            Console.WriteLine($"\nPeriod: {from:dd-MMM-yyyy} to {to:dd-MMM-yyyy}");
            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"Total Income  : {summary.TotalIncome,15:N2} BDT");
            Console.WriteLine($"Total Expense : {summary.TotalExpense,15:N2} BDT");
            Console.WriteLine(new string('-', 40));

            Console.ForegroundColor = summary.Savings >= 0 ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"Savings       : {summary.Savings,15:N2} BDT ({summary.SavingsRate}%)");
            Console.ResetColor();
        }

        private void CategoryBreakdown()
        {
            Console.WriteLine("\n--- Category-wise Breakdown ---");
            if (!ReadMonth(out var from, out var to)) return;

            PrintBreakdown(from, to);
            ConsoleHelper.Pause();
        }

        private void PrintBreakdown(DateTime from, DateTime to)
        {
            var items = _service.GetCategoryBreakdown(from, to);

            if (items.Count == 0)
            {
                Console.WriteLine("\nNo expenses found for this period.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"Category",-15} {"Total",12} {"Count",6} {"Average",12} {"Share",7}");
            Console.WriteLine(new string('-', 57));

            foreach (var i in items)
            {
                Console.WriteLine(
                    $"{i.CategoryName,-15} {i.Total,12:N2} {i.Count,6} {i.Average,12:N2} {i.Percentage,6}%");
            }

            Console.WriteLine(new string('-', 57));
            Console.WriteLine($"{"TOTAL",-15} {items.Sum(x => x.Total),12:N2} {items.Sum(x => x.Count),6}");
        }

        private void TopExpenses()
        {
            Console.WriteLine("\n--- Top 5 Expenses ---");
            if (!ReadMonth(out var from, out var to)) return;

            PrintTopExpenses(from, to);
            ConsoleHelper.Pause();
        }

        private void PrintTopExpenses(DateTime from, DateTime to)
        {
            var top = _service.GetTopExpenses(from, to, 5);

            if (top.Count == 0)
            {
                Console.WriteLine("\nNo expenses found for this period.");
                return;
            }

            Console.WriteLine();
            int rank = 1;
            foreach (var e in top)
            {
                Console.WriteLine($"#{rank++} {e.GetSummary()}  {e.Description}");
            }
        }

        private void DateRangeReport()
        {
            Console.WriteLine("\n--- Custom Date Range Report ---");
            if (!ReadRange(out var from, out var to)) return;

            PrintSummary(from, to);

            Console.WriteLine("\n[ Category Breakdown ]");
            PrintBreakdown(from, to);

            Console.WriteLine("\n[ Top 5 Expenses ]");
            PrintTopExpenses(from, to);

            ConsoleHelper.Pause();
        }
    }
}
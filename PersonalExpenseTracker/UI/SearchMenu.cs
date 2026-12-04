using PersonalExpenseTracker.Models;
using PersonalExpenseTracker.Services;
using PersonalExpenseTracker.Utilities;

namespace PersonalExpenseTracker.UI
{
    public class SearchMenu
    {
        private readonly ExpenseService _expenseService;
        private readonly CategoryService _categoryService;

        public SearchMenu(ExpenseService expenseService, CategoryService categoryService)
        {
            _expenseService = expenseService;
            _categoryService = categoryService;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== Search, Filter & Export =====");
                Console.WriteLine("1. Search by Keyword");
                Console.WriteLine("2. Filter by Category");
                Console.WriteLine("3. Filter by Date Range");
                Console.WriteLine("4. Advanced Filter (combine all)");
                Console.WriteLine("5. Export All Expenses to CSV");
                Console.WriteLine("0. Back");

                int choice = ConsoleHelper.ReadInt("\nChoose an option: ");

                switch (choice)
                {
                    case 1: SearchByKeyword(); break;
                    case 2: FilterByCategory(); break;
                    case 3: FilterByDate(); break;
                    case 4: AdvancedFilter(); break;
                    case 5: ExportAll(); break;
                    case 0: return;
                    default:
                        ConsoleHelper.ShowMessage(false, "Invalid option.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        private void SearchByKeyword()
        {
            string keyword = ConsoleHelper.ReadString("\nEnter keyword: ").Trim();
            if (keyword.Length == 0)
            {
                ConsoleHelper.ShowMessage(false, "Keyword cannot be empty.");
                ConsoleHelper.Pause();
                return;
            }

            ShowResults(new ExpenseFilter { Keyword = keyword });
        }

        private void FilterByCategory()
        {
            PrintCategories();
            int id = ConsoleHelper.ReadInt("Category ID: ");
            ShowResults(new ExpenseFilter { CategoryId = id });
        }

        private void FilterByDate()
        {
            var from = ConsoleHelper.ReadDate("\nFrom date");
            var to = ConsoleHelper.ReadDate("To date");

            if (from > to)
            {
                ConsoleHelper.ShowMessage(false, "Start date cannot be after end date.");
                ConsoleHelper.Pause();
                return;
            }

            ShowResults(new ExpenseFilter { From = from, To = to });
        }

        private void AdvancedFilter()
        {
            Console.WriteLine("\nLeave a field empty to skip it.\n");
            var filter = new ExpenseFilter();

            string keyword = ConsoleHelper.ReadString("Keyword: ").Trim();
            if (keyword.Length > 0) filter.Keyword = keyword;

            PrintCategories();
            string cat = ConsoleHelper.ReadString("Category ID: ").Trim();
            if (int.TryParse(cat, out int catId)) filter.CategoryId = catId;

            string from = ConsoleHelper.ReadString("From date (dd-MM-yyyy): ").Trim();
            if (TryParseDate(from, out var fromDate)) filter.From = fromDate;

            string to = ConsoleHelper.ReadString("To date (dd-MM-yyyy): ").Trim();
            if (TryParseDate(to, out var toDate)) filter.To = toDate;

            string min = ConsoleHelper.ReadString("Min amount: ").Trim();
            if (decimal.TryParse(min, out decimal minAmount)) filter.MinAmount = minAmount;

            string max = ConsoleHelper.ReadString("Max amount: ").Trim();
            if (decimal.TryParse(max, out decimal maxAmount)) filter.MaxAmount = maxAmount;

            ShowResults(filter);
        }

        private void ExportAll()
        {
            var expenses = _expenseService.GetAllExpenses();

            if (expenses.Count == 0)
            {
                ConsoleHelper.ShowMessage(false, "No expenses to export.");
                ConsoleHelper.Pause();
                return;
            }

            try
            {
                string path = CsvExporter.ExportExpenses(expenses);
                ConsoleHelper.ShowMessage(true, $"Exported {expenses.Count} expenses to:\n{path}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                ConsoleHelper.ShowMessage(false, "Export failed: " + ex.Message);
            }

            ConsoleHelper.Pause();
        }

        // Display results and optional export
        private void ShowResults(ExpenseFilter filter)
        {
            var results = _expenseService.Search(filter);

            Console.WriteLine();
            if (results.Count == 0)
            {
                Console.WriteLine("No matching expenses found.");
                ConsoleHelper.Pause();
                return;
            }

            foreach (var e in results)
                Console.WriteLine($"[{e.Id,3}] {e.GetSummary()}  {e.Description}");

            Console.WriteLine($"\nFound {results.Count} expense(s). Total: {results.Sum(e => e.Amount):N2} BDT");

            string export = ConsoleHelper.ReadString("\nExport these results to CSV? (y/n): ");
            if (export.Trim().Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    string path = CsvExporter.ExportExpenses(results);
                    ConsoleHelper.ShowMessage(true, "Exported to:\n" + path);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    ConsoleHelper.ShowMessage(false, "Export failed: " + ex.Message);
                }
            }

            ConsoleHelper.Pause();
        }

        private void PrintCategories()
        {
            Console.WriteLine("\nCategories:");
            foreach (var c in _categoryService.GetAllCategories())
                Console.WriteLine($"  {c}");
        }

        private static bool TryParseDate(string input, out DateTime date)
        {
            return DateTime.TryParseExact(input, "dd-MM-yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out date);
        }
    }
}
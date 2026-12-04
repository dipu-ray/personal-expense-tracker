using System.Text;
using PersonalExpenseTracker.Models;

namespace PersonalExpenseTracker.Utilities
{
    public static class CsvExporter
    {
        public static string ExportExpenses(List<Expense> expenses, string? folder = null)
        {
            folder ??= Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "PersonalExpenseTracker");
            Directory.CreateDirectory(folder);

            string fileName = $"expenses_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            string path = Path.Combine(folder, fileName);

            // UTF-8 BOM: Ensures Bangla and special characters display properly in Excel
            using var writer = new StreamWriter(path, false, new UTF8Encoding(true));

            writer.WriteLine("Id,Date,Category,Amount,PaymentMethod,Description");

            foreach (var e in expenses)
            {
                writer.WriteLine(string.Join(",",
                    e.Id,
                    e.Date.ToString("yyyy-MM-dd"),
                    Escape(e.CategoryName),
                    e.Amount.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    e.PaymentMethod,
                    Escape(e.Description)));
            }

            return path;
        }

        // Wrap field in quotes if it contains commas, quotes, or newlines
        private static string Escape(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            // CSV injection prevention: Prevent formula execution in Excel
            if (value[0] is '=' or '+' or '-' or '@')
                value = "'" + value;

            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
                return "\"" + value.Replace("\"", "\"\"") + "\"";

            return value;
        }
    }
}
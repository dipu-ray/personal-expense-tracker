using Microsoft.Data.SqlClient;
using PersonalExpenseTracker.Models;

namespace PersonalExpenseTracker.Data
{
    public class ReportRepository
    {
        // Summary of income and expenses within a specific date range
        public MonthlySummary GetSummary(DateTime from, DateTime to)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = @"
                SELECT
                    (SELECT ISNULL(SUM(Amount), 0) FROM Incomes
                     WHERE IncomeDate BETWEEN @From AND @To) AS TotalIncome,
                    (SELECT ISNULL(SUM(Amount), 0) FROM Expenses
                     WHERE ExpenseDate BETWEEN @From AND @To) AS TotalExpense";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@From", from.Date);
            command.Parameters.AddWithValue("@To", to.Date);
            using var reader = command.ExecuteReader();

            reader.Read();
            return new MonthlySummary
            {
                TotalIncome = reader.GetDecimal(0),
                TotalExpense = reader.GetDecimal(1)
            };
        }

        // Category-wise expense breakdown (GROUP BY)
        public List<CategoryExpenseTotal> GetCategoryBreakdown(DateTime from, DateTime to)
        {
            var list = new List<CategoryExpenseTotal>();

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = @"
                SELECT c.Name,
                       SUM(e.Amount) AS Total,
                       COUNT(*)      AS Cnt,
                       AVG(e.Amount) AS Average
                FROM Expenses e
                INNER JOIN Categories c ON e.CategoryId = c.Id
                WHERE e.ExpenseDate BETWEEN @From AND @To
                GROUP BY c.Name
                ORDER BY Total DESC";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@From", from.Date);
            command.Parameters.AddWithValue("@To", to.Date);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new CategoryExpenseTotal
                {
                    CategoryName = reader.GetString(0),
                    Total = reader.GetDecimal(1),
                    Count = reader.GetInt32(2),
                    Average = reader.GetDecimal(3)
                });
            }

            return list;
        }

        // Top N highest expenses (TOP)
        public List<Expense> GetTopExpenses(DateTime from, DateTime to, int count)
        {
            var list = new List<Expense>();

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = @"
                SELECT TOP (@Count)
                       e.Id, e.Amount, e.CategoryId, c.Name,
                       e.ExpenseDate, e.Description, e.PaymentMethod
                FROM Expenses e
                INNER JOIN Categories c ON e.CategoryId = c.Id
                WHERE e.ExpenseDate BETWEEN @From AND @To
                ORDER BY e.Amount DESC";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Count", count);
            command.Parameters.AddWithValue("@From", from.Date);
            command.Parameters.AddWithValue("@To", to.Date);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Expense
                {
                    Id = reader.GetInt32(0),
                    Amount = reader.GetDecimal(1),
                    CategoryId = reader.GetInt32(2),
                    CategoryName = reader.GetString(3),
                    Date = reader.GetDateTime(4),
                    Description = reader.IsDBNull(5) ? null : reader.GetString(5),
                    PaymentMethod = Enum.Parse<PaymentMethod>(reader.GetString(6))
                });
            }

            return list;
        }
    }
}
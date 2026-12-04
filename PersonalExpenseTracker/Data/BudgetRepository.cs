using Microsoft.Data.SqlClient;
using PersonalExpenseTracker.Models;

namespace PersonalExpenseTracker.Data
{
    public class BudgetRepository : IRepository<Budget>
    {
        private const string SelectWithCategory = @"
            SELECT b.Id, b.CategoryId, c.Name AS CategoryName,
                   b.[Month], b.[Year], b.LimitAmount
            FROM Budgets b
            INNER JOIN Categories c ON b.CategoryId = c.Id";

        public List<Budget> GetAll()
        {
            var budgets = new List<Budget>();

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string sql = SelectWithCategory + " ORDER BY b.[Year] DESC, b.[Month] DESC, c.Name";
            using var command = new SqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
                budgets.Add(MapBudget(reader));

            return budgets;
        }

        public Budget? GetById(int id)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string sql = SelectWithCategory + " WHERE b.Id = @Id";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            using var reader = command.ExecuteReader();

            return reader.Read() ? MapBudget(reader) : null;
        }

        public Budget? GetByCategoryAndMonth(int categoryId, int month, int year)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string sql = SelectWithCategory +
                " WHERE b.CategoryId = @CategoryId AND b.[Month] = @Month AND b.[Year] = @Year";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@CategoryId", categoryId);
            command.Parameters.AddWithValue("@Month", month);
            command.Parameters.AddWithValue("@Year", year);
            using var reader = command.ExecuteReader();

            return reader.Read() ? MapBudget(reader) : null;
        }

        public int Add(Budget budget)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = @"
                INSERT INTO Budgets (CategoryId, [Month], [Year], LimitAmount)
                OUTPUT INSERTED.Id
                VALUES (@CategoryId, @Month, @Year, @LimitAmount)";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@CategoryId", budget.CategoryId);
            command.Parameters.AddWithValue("@Month", budget.Month);
            command.Parameters.AddWithValue("@Year", budget.Year);
            command.Parameters.AddWithValue("@LimitAmount", budget.LimitAmount);

            return (int)command.ExecuteScalar()!;
        }

        public bool Update(Budget budget)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = "UPDATE Budgets SET LimitAmount = @LimitAmount WHERE Id = @Id";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@LimitAmount", budget.LimitAmount);
            command.Parameters.AddWithValue("@Id", budget.Id);

            return command.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = "DELETE FROM Budgets WHERE Id = @Id";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            return command.ExecuteNonQuery() > 0;
        }

        // বাজেট বনাম প্রকৃত খরচ (LEFT JOIN + SUM)
        public List<BudgetStatus> GetBudgetStatus(int month, int year)
        {
            var list = new List<BudgetStatus>();

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = @"
                SELECT b.CategoryId, c.Name, b.LimitAmount,
                       ISNULL(SUM(e.Amount), 0) AS Spent
                FROM Budgets b
                INNER JOIN Categories c ON b.CategoryId = c.Id
                LEFT JOIN Expenses e
                    ON e.CategoryId = b.CategoryId
                   AND MONTH(e.ExpenseDate) = b.[Month]
                   AND YEAR(e.ExpenseDate) = b.[Year]
                WHERE b.[Month] = @Month AND b.[Year] = @Year
                GROUP BY b.CategoryId, c.Name, b.LimitAmount
                ORDER BY c.Name";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Month", month);
            command.Parameters.AddWithValue("@Year", year);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new BudgetStatus
                {
                    CategoryId = reader.GetInt32(0),
                    CategoryName = reader.GetString(1),
                    LimitAmount = reader.GetDecimal(2),
                    SpentAmount = reader.GetDecimal(3)
                });
            }

            return list;
        }

        // নির্দিষ্ট ক্যাটাগরির ওই মাসের মোট খরচ
        public decimal GetSpentAmount(int categoryId, int month, int year)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = @"
                SELECT ISNULL(SUM(Amount), 0) FROM Expenses
                WHERE CategoryId = @CategoryId
                  AND MONTH(ExpenseDate) = @Month AND YEAR(ExpenseDate) = @Year";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@CategoryId", categoryId);
            command.Parameters.AddWithValue("@Month", month);
            command.Parameters.AddWithValue("@Year", year);

            return (decimal)command.ExecuteScalar()!;
        }

        private static Budget MapBudget(SqlDataReader reader)
        {
            return new Budget
            {
                Id = reader.GetInt32(0),
                CategoryId = reader.GetInt32(1),
                CategoryName = reader.GetString(2),
                Month = reader.GetInt32(3),
                Year = reader.GetInt32(4),
                LimitAmount = reader.GetDecimal(5)
            };
        }
    }
}
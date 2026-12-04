using Microsoft.Data.SqlClient;
using PersonalExpenseTracker.Models;

namespace PersonalExpenseTracker.Data
{
    public class ExpenseRepository : IRepository<Expense>
    {
        private const string SelectWithCategory = @"
            SELECT e.Id, e.Amount, e.CategoryId, c.Name AS CategoryName,
                   e.ExpenseDate, e.Description, e.PaymentMethod
            FROM Expenses e
            INNER JOIN Categories c ON e.CategoryId = c.Id";

        public List<Expense> GetAll()
        {
            var expenses = new List<Expense>();

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string sql = SelectWithCategory + " ORDER BY e.ExpenseDate DESC, e.Id DESC";
            using var command = new SqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
                expenses.Add(MapExpense(reader));

            return expenses;
        }

        public Expense? GetById(int id)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string sql = SelectWithCategory + " WHERE e.Id = @Id";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            using var reader = command.ExecuteReader();

            return reader.Read() ? MapExpense(reader) : null;
        }

        public int Add(Expense expense)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = @"
                INSERT INTO Expenses (Amount, CategoryId, ExpenseDate, Description, PaymentMethod)
                OUTPUT INSERTED.Id
                VALUES (@Amount, @CategoryId, @Date, @Description, @PaymentMethod)";

            using var command = new SqlCommand(sql, connection);
            AddParameters(command, expense);

            return (int)command.ExecuteScalar()!;
        }

        public bool Update(Expense expense)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = @"
                UPDATE Expenses
                SET Amount = @Amount, CategoryId = @CategoryId, ExpenseDate = @Date,
                    Description = @Description, PaymentMethod = @PaymentMethod
                WHERE Id = @Id";

            using var command = new SqlCommand(sql, connection);
            AddParameters(command, expense);
            command.Parameters.AddWithValue("@Id", expense.Id);

            return command.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = "DELETE FROM Expenses WHERE Id = @Id";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            return command.ExecuteNonQuery() > 0;
        }

        public List<Expense> Search(ExpenseFilter filter)
        {
            var expenses = new List<Expense>();
            var conditions = new List<string>();

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            using var command = new SqlCommand();
            command.Connection = connection;

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                conditions.Add("e.Description LIKE @Keyword");
                command.Parameters.AddWithValue("@Keyword", "%" + filter.Keyword.Trim() + "%");
            }
            if (filter.CategoryId.HasValue)
            {
                conditions.Add("e.CategoryId = @CategoryId");
                command.Parameters.AddWithValue("@CategoryId", filter.CategoryId.Value);
            }
            if (filter.From.HasValue)
            {
                conditions.Add("e.ExpenseDate >= @From");
                command.Parameters.AddWithValue("@From", filter.From.Value.Date);
            }
            if (filter.To.HasValue)
            {
                conditions.Add("e.ExpenseDate <= @To");
                command.Parameters.AddWithValue("@To", filter.To.Value.Date);
            }
            if (filter.MinAmount.HasValue)
            {
                conditions.Add("e.Amount >= @Min");
                command.Parameters.AddWithValue("@Min", filter.MinAmount.Value);
            }
            if (filter.MaxAmount.HasValue)
            {
                conditions.Add("e.Amount <= @Max");
                command.Parameters.AddWithValue("@Max", filter.MaxAmount.Value);
            }
            if (filter.PaymentMethod.HasValue)
            {
                conditions.Add("e.PaymentMethod = @Method");
                command.Parameters.AddWithValue("@Method", filter.PaymentMethod.Value.ToString());
            }

            string sql = SelectWithCategory;
            if (conditions.Count > 0)
                sql += " WHERE " + string.Join(" AND ", conditions);
            sql += " ORDER BY e.ExpenseDate DESC, e.Id DESC";

            command.CommandText = sql;
            using var reader = command.ExecuteReader();

            while (reader.Read())
                expenses.Add(MapExpense(reader));

            return expenses;
        }

        private static void AddParameters(SqlCommand command, Expense expense)
        {
            command.Parameters.AddWithValue("@Amount", expense.Amount);
            command.Parameters.AddWithValue("@CategoryId", expense.CategoryId);
            command.Parameters.AddWithValue("@Date", expense.Date.Date);
            command.Parameters.AddWithValue("@Description",
                (object?)expense.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@PaymentMethod", expense.PaymentMethod.ToString());
        }

        private static Expense MapExpense(SqlDataReader reader)
        {
            return new Expense
            {
                Id = reader.GetInt32(0),
                Amount = reader.GetDecimal(1),
                CategoryId = reader.GetInt32(2),
                CategoryName = reader.GetString(3),
                Date = reader.GetDateTime(4),
                Description = reader.IsDBNull(5) ? null : reader.GetString(5),
                PaymentMethod = Enum.Parse<PaymentMethod>(reader.GetString(6))
            };
        }
    }
}
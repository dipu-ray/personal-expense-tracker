using Microsoft.Data.SqlClient;
using PersonalExpenseTracker.Models;

namespace PersonalExpenseTracker.Data
{
    public class IncomeRepository : IRepository<Income>
    {
        private const string SelectAll =
            "SELECT Id, Amount, Source, IncomeDate, Description FROM Incomes";

        public List<Income> GetAll()
        {
            var incomes = new List<Income>();

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string sql = SelectAll + " ORDER BY IncomeDate DESC, Id DESC";
            using var command = new SqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
                incomes.Add(MapIncome(reader));

            return incomes;
        }

        public Income? GetById(int id)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string sql = SelectAll + " WHERE Id = @Id";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            using var reader = command.ExecuteReader();

            return reader.Read() ? MapIncome(reader) : null;
        }

        public int Add(Income income)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = @"
                INSERT INTO Incomes (Amount, Source, IncomeDate, Description)
                OUTPUT INSERTED.Id
                VALUES (@Amount, @Source, @Date, @Description)";

            using var command = new SqlCommand(sql, connection);
            AddParameters(command, income);

            return (int)command.ExecuteScalar()!;
        }

        public bool Update(Income income)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = @"
                UPDATE Incomes
                SET Amount = @Amount, Source = @Source,
                    IncomeDate = @Date, Description = @Description
                WHERE Id = @Id";

            using var command = new SqlCommand(sql, connection);
            AddParameters(command, income);
            command.Parameters.AddWithValue("@Id", income.Id);

            return command.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = "DELETE FROM Incomes WHERE Id = @Id";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            return command.ExecuteNonQuery() > 0;
        }

        private static void AddParameters(SqlCommand command, Income income)
        {
            command.Parameters.AddWithValue("@Amount", income.Amount);
            command.Parameters.AddWithValue("@Source", income.Source);
            command.Parameters.AddWithValue("@Date", income.Date.Date);
            command.Parameters.AddWithValue("@Description",
                (object?)income.Description ?? DBNull.Value);
        }

        private static Income MapIncome(SqlDataReader reader)
        {
            return new Income
            {
                Id = reader.GetInt32(0),
                Amount = reader.GetDecimal(1),
                Source = reader.GetString(2),
                Date = reader.GetDateTime(3),
                Description = reader.IsDBNull(4) ? null : reader.GetString(4)
            };
        }
    }
}
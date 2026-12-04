using Microsoft.Data.SqlClient;
using PersonalExpenseTracker.Models;

namespace PersonalExpenseTracker.Data
{
    public class CategoryRepository : IRepository<Category>
    {
        public List<Category> GetAll()
        {
            var categories = new List<Category>();

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = "SELECT Id, Name FROM Categories ORDER BY Name";
            using var command = new SqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                categories.Add(new Category
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1)
                });
            }

            return categories;
        }

        public Category? GetById(int id)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = "SELECT Id, Name FROM Categories WHERE Id = @Id";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Category
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1)
                };
            }

            return null;
        }

        public int Add(Category category)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql =
                "INSERT INTO Categories (Name) OUTPUT INSERTED.Id VALUES (@Name)";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Name", category.Name);

            return (int)command.ExecuteScalar()!;
        }

        public bool Update(Category category)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = "UPDATE Categories SET Name = @Name WHERE Id = @Id";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Name", category.Name);
            command.Parameters.AddWithValue("@Id", category.Id);

            return command.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = "DELETE FROM Categories WHERE Id = @Id";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            return command.ExecuteNonQuery() > 0;
        }
    }
}
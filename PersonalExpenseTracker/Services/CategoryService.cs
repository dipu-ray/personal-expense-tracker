using Microsoft.Data.SqlClient;
using PersonalExpenseTracker.Data;
using PersonalExpenseTracker.Models;

namespace PersonalExpenseTracker.Services
{
    public class CategoryService
    {
        private readonly IRepository<Category> _repository;

        public CategoryService(IRepository<Category> repository)
        {
            _repository = repository;
        }

        public List<Category> GetAllCategories() => _repository.GetAll();

        public (bool Success, string Message) AddCategory(string name)
        {
            name = name.Trim();

            if (string.IsNullOrWhiteSpace(name))
                return (false, "Category name cannot be empty.");

            if (name.Length > 50)
                return (false, "Category name cannot exceed 50 characters.");

            try
            {
                _repository.Add(new Category { Name = name });
                return (true, "Category added successfully!");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return (false, "A category with this name already exists.");
            }
        }

        public (bool Success, string Message) UpdateCategory(int id, string newName)
        {
            newName = newName.Trim();

            if (string.IsNullOrWhiteSpace(newName))
                return (false, "Category name cannot be empty.");

            try
            {
                bool updated = _repository.Update(new Category { Id = id, Name = newName });
                return updated
                    ? (true, "Category updated successfully!")
                    : (false, "Category not found.");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return (false, "A category with this name already exists.");
            }
        }

        public (bool Success, string Message) DeleteCategory(int id)
        {
            try
            {
                bool deleted = _repository.Delete(id);
                return deleted
                    ? (true, "Category deleted successfully!")
                    : (false, "Category not found.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return (false, "Cannot delete: this category is used by expenses or budgets.");
            }
        }
    }
}
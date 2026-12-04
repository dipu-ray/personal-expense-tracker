using PersonalExpenseTracker.Data;
using PersonalExpenseTracker.Models;

namespace PersonalExpenseTracker.Services
{
    public class ExpenseService
    {
        private readonly ExpenseRepository _expenseRepository;
        private readonly IRepository<Category> _categoryRepository;

        public ExpenseService(
            ExpenseRepository expenseRepository,
            IRepository<Category> categoryRepository)
        {
            _expenseRepository = expenseRepository;
            _categoryRepository = categoryRepository;
        }

        public List<Expense> GetAllExpenses() => _expenseRepository.GetAll();

        public Expense? GetExpense(int id) => _expenseRepository.GetById(id);

        public List<Expense> Search(ExpenseFilter filter)
        {
            if (filter.From.HasValue && filter.To.HasValue && filter.From > filter.To)
                return new List<Expense>();

            if (filter.MinAmount.HasValue && filter.MaxAmount.HasValue
                && filter.MinAmount > filter.MaxAmount)
                return new List<Expense>();

            return _expenseRepository.Search(filter);
        }

        public (bool Success, string Message) AddExpense(Expense expense)
        {
            var error = Validate(expense);
            if (error != null)
                return (false, error);

            _expenseRepository.Add(expense);
            return (true, "Expense added successfully!");
        }

        public (bool Success, string Message) UpdateExpense(Expense expense)
        {
            var error = Validate(expense);
            if (error != null)
                return (false, error);

            return _expenseRepository.Update(expense)
                ? (true, "Expense updated successfully!")
                : (false, "Expense not found.");
        }

        public (bool Success, string Message) DeleteExpense(int id)
        {
            return _expenseRepository.Delete(id)
                ? (true, "Expense deleted successfully!")
                : (false, "Expense not found.");
        }

        private string? Validate(Expense expense)
        {
            if (expense.Amount <= 0)
                return "Amount must be greater than zero.";

            if (expense.Amount > 10_000_000)
                return "Amount is unrealistically large.";

            if (expense.Date > DateTime.Today)
                return "Expense date cannot be in the future.";

            if (_categoryRepository.GetById(expense.CategoryId) == null)
                return "Selected category does not exist.";

            if (expense.Description?.Length > 200)
                return "Description cannot exceed 200 characters.";

            return null;
        }
    }
}
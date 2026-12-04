using PersonalExpenseTracker.Data;
using PersonalExpenseTracker.Models;

namespace PersonalExpenseTracker.Services
{
    public class BudgetService
    {
        private readonly BudgetRepository _budgetRepository;
        private readonly IRepository<Category> _categoryRepository;

        public BudgetService(
            BudgetRepository budgetRepository,
            IRepository<Category> categoryRepository)
        {
            _budgetRepository = budgetRepository;
            _categoryRepository = categoryRepository;
        }

        public List<Budget> GetAllBudgets() => _budgetRepository.GetAll();

        public List<BudgetStatus> GetBudgetStatus(int month, int year)
            => _budgetRepository.GetBudgetStatus(month, year);

        // Update budget if it exists, otherwise insert new (UPSERT)
        public (bool Success, string Message) SetBudget(
            int categoryId, int month, int year, decimal limit)
        {
            if (limit <= 0)
                return (false, "Budget limit must be greater than zero.");

            if (limit > 100_000_000)
                return (false, "Budget limit is unrealistically large.");

            if (month < 1 || month > 12)
                return (false, "Month must be between 1 and 12.");

            if (year < 2000 || year > 2100)
                return (false, "Year must be between 2000 and 2100.");

            if (_categoryRepository.GetById(categoryId) == null)
                return (false, "Selected category does not exist.");

            var existing = _budgetRepository.GetByCategoryAndMonth(categoryId, month, year);

            if (existing != null)
            {
                existing.LimitAmount = limit;
                _budgetRepository.Update(existing);
                return (true, "Existing budget updated successfully!");
            }

            _budgetRepository.Add(new Budget
            {
                CategoryId = categoryId,
                Month = month,
                Year = year,
                LimitAmount = limit
            });
            return (true, "Budget set successfully!");
        }

        public (bool Success, string Message) DeleteBudget(int id)
        {
            return _budgetRepository.Delete(id)
                ? (true, "Budget deleted successfully!")
                : (false, "Budget not found.");
        }

        // To display a warning/alert after adding an expense
        public string? CheckBudgetWarning(int categoryId, DateTime date)
        {
            var budget = _budgetRepository.GetByCategoryAndMonth(categoryId, date.Month, date.Year);
            if (budget == null)
                return null;

            decimal spent = _budgetRepository.GetSpentAmount(categoryId, date.Month, date.Year);
            var status = new BudgetStatus
            {
                CategoryName = budget.CategoryName,
                LimitAmount = budget.LimitAmount,
                SpentAmount = spent
            };

            return status.State switch
            {
                "EXCEEDED" => $"⚠ BUDGET EXCEEDED for {status.CategoryName}! " +
                              $"Spent {status.SpentAmount:N2} of {status.LimitAmount:N2} BDT ({status.PercentUsed}%).",
                "WARNING" => $"⚠ Warning: {status.CategoryName} budget is {status.PercentUsed}% used " +
                             $"({status.RemainingAmount:N2} BDT left).",
                _ => null
            };
        }
    }
}
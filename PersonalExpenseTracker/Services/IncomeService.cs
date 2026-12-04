using PersonalExpenseTracker.Data;
using PersonalExpenseTracker.Models;

namespace PersonalExpenseTracker.Services
{
    public class IncomeService
    {
        private readonly IRepository<Income> _repository;

        public IncomeService(IRepository<Income> repository)
        {
            _repository = repository;
        }

        public List<Income> GetAllIncomes() => _repository.GetAll();

        public Income? GetIncome(int id) => _repository.GetById(id);

        public (bool Success, string Message) AddIncome(Income income)
        {
            var error = Validate(income);
            if (error != null)
                return (false, error);

            _repository.Add(income);
            return (true, "Income added successfully!");
        }

        public (bool Success, string Message) UpdateIncome(Income income)
        {
            var error = Validate(income);
            if (error != null)
                return (false, error);

            return _repository.Update(income)
                ? (true, "Income updated successfully!")
                : (false, "Income not found.");
        }

        public (bool Success, string Message) DeleteIncome(int id)
        {
            return _repository.Delete(id)
                ? (true, "Income deleted successfully!")
                : (false, "Income not found.");
        }

        private static string? Validate(Income income)
        {
            if (income.Amount <= 0)
                return "Amount must be greater than zero.";

            if (income.Amount > 100_000_000)
                return "Amount is unrealistically large.";

            if (string.IsNullOrWhiteSpace(income.Source))
                return "Source cannot be empty.";

            if (income.Source.Length > 50)
                return "Source cannot exceed 50 characters.";

            if (income.Date > DateTime.Today)
                return "Income date cannot be in the future.";

            if (income.Description?.Length > 200)
                return "Description cannot exceed 200 characters.";

            return null;
        }
    }
}
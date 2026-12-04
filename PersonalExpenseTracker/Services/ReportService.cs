using PersonalExpenseTracker.Data;
using PersonalExpenseTracker.Models;

namespace PersonalExpenseTracker.Services
{
    public class ReportService
    {
        private readonly ReportRepository _repository;

        public ReportService(ReportRepository repository)
        {
            _repository = repository;
        }

        public (DateTime From, DateTime To) GetMonthRange(int month, int year)
        {
            var from = new DateTime(year, month, 1);
            var to = from.AddMonths(1).AddDays(-1);
            return (from, to);
        }

        public MonthlySummary GetSummary(DateTime from, DateTime to)
            => _repository.GetSummary(from, to);

        public List<CategoryExpenseTotal> GetCategoryBreakdown(DateTime from, DateTime to)
        {
            var list = _repository.GetCategoryBreakdown(from, to);
            decimal grandTotal = list.Sum(x => x.Total);

            foreach (var item in list)
            {
                item.Percentage = grandTotal == 0
                    ? 0
                    : Math.Round(item.Total / grandTotal * 100, 1);
            }

            return list;
        }

        public List<Expense> GetTopExpenses(DateTime from, DateTime to, int count = 5)
            => _repository.GetTopExpenses(from, to, count);

        public string? ValidateRange(DateTime from, DateTime to)
        {
            if (from > to)
                return "Start date cannot be after end date.";
            return null;
        }

        public string? ValidateMonth(int month, int year)
        {
            if (month < 1 || month > 12)
                return "Month must be between 1 and 12.";
            if (year < 2000 || year > 2100)
                return "Year must be between 2000 and 2100.";
            return null;
        }
    }
}
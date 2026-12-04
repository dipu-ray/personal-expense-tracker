namespace PersonalExpenseTracker.Models
{
    public class MonthlySummary
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }

        public decimal Savings => TotalIncome - TotalExpense;

        public decimal SavingsRate =>
            TotalIncome == 0 ? 0 : Math.Round(Savings / TotalIncome * 100, 1);
    }
}
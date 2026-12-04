namespace PersonalExpenseTracker.Models
{
    public class BudgetStatus
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal LimitAmount { get; set; }
        public decimal SpentAmount { get; set; }

        public decimal RemainingAmount => LimitAmount - SpentAmount;

        public decimal PercentUsed =>
            LimitAmount == 0 ? 0 : Math.Round(SpentAmount / LimitAmount * 100, 1);

        public string State
        {
            get
            {
                if (PercentUsed >= 100) return "EXCEEDED";
                if (PercentUsed >= 80) return "WARNING";
                return "OK";
            }
        }
    }
}
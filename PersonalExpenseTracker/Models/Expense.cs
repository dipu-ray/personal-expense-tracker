namespace PersonalExpenseTracker.Models
{
    public class Expense : Transaction
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public PaymentMethod PaymentMethod { get; set; }

        public override string GetSummary()
        {
            return $"{Date:dd-MMM-yyyy} | {CategoryName,-15} | {Amount,10:N2} BDT | {PaymentMethod}";
        }
    }
}
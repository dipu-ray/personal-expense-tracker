namespace PersonalExpenseTracker.Models
{
    public class ExpenseFilter
    {
        public string? Keyword { get; set; }
        public int? CategoryId { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
    }
}
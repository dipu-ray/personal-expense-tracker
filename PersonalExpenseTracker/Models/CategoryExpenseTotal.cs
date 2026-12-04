namespace PersonalExpenseTracker.Models
{
    public class CategoryExpenseTotal
    {
        public string CategoryName { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public int Count { get; set; }
        public decimal Average { get; set; }
        public decimal Percentage { get; set; }
    }
}
namespace PersonalExpenseTracker.Models
{
    public class Income : Transaction
    {
        public string Source { get; set; } = string.Empty;

        public override string GetSummary()
        {
            return $"{Date:dd-MMM-yyyy} | {Source,-15} | {Amount,10:N2} BDT";
        }
    }
}
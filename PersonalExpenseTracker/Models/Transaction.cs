namespace PersonalExpenseTracker.Models
{
    public abstract class Transaction
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string? Description { get; set; }

        private decimal _amount;
        public decimal Amount
        {
            get => _amount;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Amount must be greater than zero.");
                _amount = value;
            }
        }

        public abstract string GetSummary();
    }
}
namespace Azfinancer.Models
{
    public class Transaction
    {
        public Guid Id { get; set; }
        public TransactionType Type { get; set; }
        public Category Category { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        public Transaction()
        {
            Id = Guid.NewGuid();
            Date = DateTime.Now;
        }

        public Transaction(TransactionType type, Category category, decimal amount, string description)
        {
            Id = Guid.NewGuid();
            Type = type;
            Category = category;
            Amount = amount;
            Description = description;
            Date = DateTime.Now;
        }

        public override string ToString()
        {
            string sign = Type == TransactionType.Income ? "+" : "-";
            return $"[{Date:yyyy-MM-dd}] {sign}${Amount:F2} | {Category,-15} | {Description}";
        }
    }
}

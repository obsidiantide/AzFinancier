namespace Azfinancer.Models
{
    public class Transaction
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public TransactionType Type { get; set; }
        public Category Category { get; set; }
        public decimal Amount { get; set; }
        public Currency Currency { get; set; } = Currency.AZN;
        public string Description { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Now;

        public Transaction() { }

        public Transaction(TransactionType type, Category category, decimal amount, Currency currency, string description)
        {
            Type = type;
            Category = category;
            Amount = amount;
            Currency = currency;
            Description = description;
        }

        public string CurrencySymbol
        {
            get
            {
                if (Currency == Currency.USD) return "$";
                if (Currency == Currency.EUR) return "€";
                return "₼";
            }
        }

        public override string ToString()
        {
            string sign = Type == TransactionType.Income ? "+" : "-";
            return $"[{Date:yyyy-MM-dd}] {sign}{Amount:F2}{CurrencySymbol} | {Category} | {Description}";
        }
    }
}

namespace Azfinancer.Models
{
    public class Transaction
    {
        public Guid Id { get; set; }
        public TransactionType Type { get; set; }
        public Category Category { get; set; }
        public decimal Amount { get; set; }
        public Currency Currency { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        public Transaction()
        {
            Id = Guid.NewGuid();
            Currency = Currency.AZN;
            Date = DateTime.Now;
        }

        public Transaction(TransactionType type, Category category, decimal amount, Currency currency, string description)
        {
            Id = Guid.NewGuid();
            Type = type;
            Category = category;
            Amount = amount;
            Currency = currency;
            Description = description;
            Date = DateTime.Now;
        }

        public string CurrencySymbol => Currency switch
        {
            Currency.AZN => "₼",
            Currency.USD => "$",
            Currency.EUR => "€",
            _ => "₼"
        };

        public override string ToString()
        {
            string sign = Type == TransactionType.Income ? "+" : "-";
            return $"[{Date:yyyy-MM-dd}] {sign}{Amount:F2}{CurrencySymbol} | {Category,-15} | {Description}";
        }
    }
}

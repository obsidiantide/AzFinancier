namespace Azfinancer.Models
{
    public class BudgetLimit
    {
        public Category Category { get; set; }
        public decimal Limit { get; set; }

        public BudgetLimit() { }

        public BudgetLimit(Category category, decimal limit)
        {
            Category = category;
            Limit = limit;
        }
    }
}

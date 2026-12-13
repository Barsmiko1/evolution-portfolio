namespace ExpenseTracker.Api.Models
{
    // One line of the "totals per category" report. This is not a table,
    // the repository fills it with a GroupBy query.
    public class CategoryTotal
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public int Count { get; set; }
        public decimal Total { get; set; }
    }
}

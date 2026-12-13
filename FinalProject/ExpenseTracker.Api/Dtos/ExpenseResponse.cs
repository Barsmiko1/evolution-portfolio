namespace ExpenseTracker.Api.Dtos
{
    // What the API sends back for one expense.
    public class ExpenseResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string? Note { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}

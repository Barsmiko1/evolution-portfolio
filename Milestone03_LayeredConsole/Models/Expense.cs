namespace Milestone03_LayeredConsole.Models
{
    // One expense. UserId tells which user owns it.
    // The rules (for example "amount must be bigger than 0") are now checked in ExpenseService,
    // because some rules need other data, like "does this category exist?".
    public class Expense
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = "";
        public decimal Amount { get; set; }
        public int CategoryId { get; set; }
        public DateTime Date { get; set; }
    }
}

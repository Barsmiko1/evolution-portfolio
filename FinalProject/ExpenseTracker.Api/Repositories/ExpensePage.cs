using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Repositories
{
    // One page of expenses and the number of all expenses that match the filter.
    public class ExpensePage
    {
        public List<Expense> Items { get; set; } = new List<Expense>();
        public int TotalCount { get; set; }
    }
}

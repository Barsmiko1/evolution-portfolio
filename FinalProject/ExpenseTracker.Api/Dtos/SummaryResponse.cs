using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Dtos
{
    // Answer of GET /api/expenses/summary: totals per category and all together.
    public class SummaryResponse
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int ExpenseCount { get; set; }
        public decimal TotalAmount { get; set; }
        public List<CategoryTotal> Categories { get; set; } = new List<CategoryTotal>();
    }
}

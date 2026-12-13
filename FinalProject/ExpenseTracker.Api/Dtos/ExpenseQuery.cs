using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Api.Dtos
{
    // Query string of GET /api/expenses, for example:
    // /api/expenses?search=coffee&categoryId=1&from=2026-12-01&to=2026-12-31&sortBy=amount&sortDirection=desc&page=1&pageSize=10
    public class ExpenseQuery
    {
        [StringLength(100)]
        public string? Search { get; set; }

        public int? CategoryId { get; set; }

        public DateTime? From { get; set; }

        public DateTime? To { get; set; }

        // date, amount or title
        public string SortBy { get; set; } = "date";

        // asc or desc
        public string SortDirection { get; set; } = "desc";

        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        [Range(1, 50)]
        public int PageSize { get; set; } = 10;
    }
}

namespace ExpenseTracker.Api.Dtos
{
    // One page of expenses plus the numbers the client needs to show "page 1 of 3".
    public class PagedExpensesResponse
    {
        public List<ExpenseResponse> Items { get; set; } = new List<ExpenseResponse>();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
    }
}

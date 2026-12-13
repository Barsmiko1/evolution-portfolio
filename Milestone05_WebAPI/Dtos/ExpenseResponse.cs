namespace Milestone05_WebAPI.Dtos
{
    // What the API sends back for one expense. It also has the category name,
    // so the client does not need a second request.
    public class ExpenseResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public decimal Amount { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public DateTime Date { get; set; }
    }
}

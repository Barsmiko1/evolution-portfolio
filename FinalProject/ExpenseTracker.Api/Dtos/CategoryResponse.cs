namespace ExpenseTracker.Api.Dtos
{
    // What the API sends back about a category.
    public class CategoryResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }
}

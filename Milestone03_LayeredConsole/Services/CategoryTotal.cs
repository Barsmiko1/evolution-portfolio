namespace Milestone03_LayeredConsole.Services
{
    // One line of the "totals per category" report.
    public class CategoryTotal
    {
        public string CategoryName { get; set; } = "";
        public int Count { get; set; }
        public decimal Total { get; set; }
    }
}

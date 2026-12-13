namespace Milestone01_BasicConsole
{
    // One expense. In this milestone it only holds data, it has no logic.
    public class Expense
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public decimal Amount { get; set; }
        public string Category { get; set; } = "";
        public DateTime Date { get; set; }
    }
}

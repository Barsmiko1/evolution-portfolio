namespace ExpenseTracker.Api.Models
{
    // A category like "Food" (table Categories). All users share the categories.
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        // One category has many expenses.
        public List<Expense> Expenses { get; set; } = new List<Expense>();
    }
}

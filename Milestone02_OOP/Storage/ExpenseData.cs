using Milestone02_OOP.Models;

namespace Milestone02_OOP.Storage
{
    // Everything that is saved in the JSON file.
    public class ExpenseData
    {
        public List<Category> Categories { get; set; } = new List<Category>();
        public List<Expense> Expenses { get; set; } = new List<Expense>();
        public int NextExpenseId { get; set; } = 1;
    }
}

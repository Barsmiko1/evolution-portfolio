using System.Globalization;

namespace Milestone02_OOP.Models
{
    // One expense. The properties have private setters, so the data can only
    // be changed through the methods of this class (encapsulation).
    public class Expense
    {
        public int Id { get; private set; }
        public string Title { get; private set; } = "";
        public decimal Amount { get; private set; }
        public int CategoryId { get; private set; }
        public DateTime Date { get; private set; }

        // Creates an expense and checks that the data is correct.
        // System.Text.Json also uses this constructor when it reads the file,
        // because it is the only public constructor and the parameter names match the properties.
        public Expense(int id, string title, decimal amount, int categoryId, DateTime date)
        {
            Id = id;
            Update(title, amount, categoryId, date);
        }
    }
}

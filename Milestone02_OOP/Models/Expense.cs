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

        // Changes the expense. Wrong values are not accepted.
        public void Update(string title, decimal amount, int categoryId, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title can not be empty.");
            }
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be bigger than 0.");
            }

            Title = title.Trim();
            Amount = amount;
            CategoryId = categoryId;
            Date = date;
        }

        // Shows the expense on one line (without the category name).
        public override string ToString()
        {
            return Id + ". " + Date.ToString("yyyy-MM-dd") + "  " + Title + "  " + Amount.ToString("0.00", CultureInfo.InvariantCulture) + " EUR";
        }
    }
}

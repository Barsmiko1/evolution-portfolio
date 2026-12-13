namespace Milestone02_OOP.Models
{
    // A category groups expenses, for example "Food" or "Transport".
    public class Category
    {
        public int Id { get; private set; }
        public string Name { get; private set; }

        // Creates a category. The name can not be empty.
        public Category(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Category name can not be empty.");
            }

            Id = id;
            Name = name.Trim();
        }

        // Shows the category like "1. Food".
        public override string ToString()
        {
            return Id + ". " + Name;
        }
    }
}

namespace Milestone04_Database.Models
{
    // A category like "Food". All users share the same categories.
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }
}

namespace ExpenseTracker.Api.Models
{
    // A user of the API (table Users).
    // The real password is never saved, only the PBKDF2 hash and the salt.
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string PasswordSalt { get; set; } = "";
        public DateTime CreatedAt { get; set; }

        // One user has many expenses.
        public List<Expense> Expenses { get; set; } = new List<Expense>();
    }
}

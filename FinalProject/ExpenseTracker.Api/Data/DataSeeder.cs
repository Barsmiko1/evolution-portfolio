using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Security;

namespace ExpenseTracker.Api.Data
{
    // Adds realistic sample data when the database is empty.
    // It is called by UseSeeding (EF Core 9+), which runs after the migrations.
    // The EF Core docs say to use UseSeeding (not HasData) when passwords must be hashed.
    public static class DataSeeder
    {
        // the password of both sample users
        public const string SamplePassword = "Demo1234";

        public static void Seed(AppDbContext db)
        {
            if (db.Users.Any())
            {
                return;
            }

            User anna = CreateUser("anna");
            User bob = CreateUser("bob");
            db.Users.Add(anna);
            db.Users.Add(bob);
            db.SaveChanges();

            AddSampleExpenses(db, anna, bob);
        }

        // Makes a user with a hashed sample password.
        private static User CreateUser(string username)
        {
            User user = new User();
            user.Username = username;
            user.PasswordSalt = PasswordHasher.CreateSalt();
            user.PasswordHash = PasswordHasher.HashPassword(SamplePassword, user.PasswordSalt);
            user.CreatedAt = new DateTime(2026, 11, 1, 9, 0, 0, DateTimeKind.Utc);
            return user;
        }

        // Makes one expense. Category ids: 1 Food, 2 Transport, 3 Bills, 4 Fun, 5 Health, 6 Other.
        private static Expense NewExpense(User user, string title, decimal amount, int categoryId, int month, int day, string? note)
        {
            Expense expense = new Expense();
            expense.UserId = user.Id;
            expense.Title = title;
            expense.Amount = amount;
            expense.CategoryId = categoryId;
            expense.Date = new DateTime(2026, month, day);
            expense.Note = note;
            expense.CreatedAt = new DateTime(2026, month, day, 18, 0, 0, DateTimeKind.Utc);
            return expense;
        }
    }
}

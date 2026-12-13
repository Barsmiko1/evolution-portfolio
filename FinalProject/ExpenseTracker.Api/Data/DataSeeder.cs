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

        // A few weeks of expenses for both users.
        private static void AddSampleExpenses(AppDbContext db, User anna, User bob)
        {
            db.Expenses.Add(NewExpense(anna, "Groceries at Maxima", 42.17m, 1, 11, 3, "Weekly shopping"));
            db.Expenses.Add(NewExpense(anna, "Monthly bus ticket", 29.00m, 2, 11, 1, null));
            db.Expenses.Add(NewExpense(anna, "Electricity bill", 56.80m, 3, 11, 10, "October usage"));
            db.Expenses.Add(NewExpense(anna, "Cinema with friends", 9.50m, 4, 11, 14, null));
            db.Expenses.Add(NewExpense(anna, "Coffee", 3.20m, 1, 11, 18, null));
            db.Expenses.Add(NewExpense(anna, "Pharmacy", 12.40m, 5, 11, 21, "Vitamins"));
            db.Expenses.Add(NewExpense(anna, "Groceries at Iki", 38.65m, 1, 11, 24, null));
            db.Expenses.Add(NewExpense(anna, "Internet", 19.99m, 3, 12, 1, "December"));
            db.Expenses.Add(NewExpense(anna, "Monthly bus ticket", 29.00m, 2, 12, 1, null));
            db.Expenses.Add(NewExpense(anna, "Pizza", 14.90m, 1, 12, 5, "Friday dinner"));
            db.Expenses.Add(NewExpense(anna, "Concert ticket", 35.00m, 4, 12, 8, null));
            db.Expenses.Add(NewExpense(anna, "Coffee", 3.40m, 1, 12, 10, null));
            db.Expenses.Add(NewExpense(anna, "Birthday present", 25.00m, 6, 12, 11, "For Bob"));

            db.Expenses.Add(NewExpense(bob, "Taxi to the airport", 23.50m, 2, 11, 7, null));
            db.Expenses.Add(NewExpense(bob, "Groceries", 51.30m, 1, 11, 9, null));
            db.Expenses.Add(NewExpense(bob, "Gym membership", 35.00m, 5, 11, 15, null));
            db.Expenses.Add(NewExpense(bob, "Phone bill", 12.99m, 3, 11, 20, null));
            db.Expenses.Add(NewExpense(bob, "Video game", 59.99m, 4, 12, 2, null));
            db.Expenses.Add(NewExpense(bob, "Groceries", 47.85m, 1, 12, 6, null));
            db.SaveChanges();
        }
    }
}

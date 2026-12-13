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
    }
}

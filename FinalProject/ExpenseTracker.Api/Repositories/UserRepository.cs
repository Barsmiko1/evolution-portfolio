using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Repositories
{
    // Reads and saves users with Entity Framework Core.
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext db;

        public UserRepository(AppDbContext db)
        {
            this.db = db;
        }

        // Finds a user by id, or null.
        public User? GetById(int id)
        {
            return db.Users.FirstOrDefault(u => u.Id == id);
        }

        // Finds a user by username, or null.
        // SQL Server compares text without caring about big and small letters (default collation).
        public User? GetByUsername(string username)
        {
            return db.Users.FirstOrDefault(u => u.Username == username);
        }
    }
}

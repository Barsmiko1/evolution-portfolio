using Dapper;
using Microsoft.Data.Sqlite;
using Milestone04_Database.Database;
using Milestone04_Database.Models;

namespace Milestone04_Database.Repositories
{
    // Saves users in the Users table. Dapper turns the rows into User objects
    // (the column names are the same as the property names).
    public class SqliteUserRepository : IUserRepository
    {
        private readonly DbConnectionFactory factory;

        public SqliteUserRepository(DbConnectionFactory factory)
        {
            this.factory = factory;
        }

        // Finds a user by id.
        public User? FindById(int id)
        {
            using SqliteConnection connection = factory.CreateConnection();
            return connection.QuerySingleOrDefault<User>(
                "SELECT Id, Username, PasswordHash, PasswordSalt FROM Users WHERE Id = @Id",
                new { Id = id });
        }

        // Finds a user by username. The column has COLLATE NOCASE, so big and small letters do not matter.
        public User? FindByUsername(string username)
        {
            using SqliteConnection connection = factory.CreateConnection();
            return connection.QuerySingleOrDefault<User>(
                "SELECT Id, Username, PasswordHash, PasswordSalt FROM Users WHERE Username = @Username",
                new { Username = username });
        }

        // Inserts a new user. RETURNING Id gives back the id that SQLite created.
        public User Add(User user)
        {
            using SqliteConnection connection = factory.CreateConnection();
            user.Id = connection.QuerySingle<int>(
                "INSERT INTO Users (Username, PasswordHash, PasswordSalt) VALUES (@Username, @PasswordHash, @PasswordSalt) RETURNING Id",
                user);
            return user;
        }
    }
}

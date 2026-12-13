using Dapper;
using Microsoft.Data.Sqlite;
using Milestone04_Database.Database;
using Milestone04_Database.Models;

namespace Milestone04_Database.Repositories
{
    // Saves expenses in the Expenses table.
    public class SqliteExpenseRepository : IExpenseRepository
    {
        private readonly DbConnectionFactory factory;

        // The columns we read. Written once so every query uses the same list.
        private const string Columns = "Id, UserId, CategoryId, Title, Amount, Date";

        public SqliteExpenseRepository(DbConnectionFactory factory)
        {
            this.factory = factory;
        }

        // Returns the expenses of one user, newest first.
        public List<Expense> GetByUser(int userId)
        {
            using SqliteConnection connection = factory.CreateConnection();
            return connection.Query<Expense>(
                "SELECT " + Columns + " FROM Expenses WHERE UserId = @UserId ORDER BY Date DESC, Id DESC",
                new { UserId = userId }).ToList();
        }

        // Finds the expenses of one user whose title contains the text.
        public List<Expense> Search(int userId, string text)
        {
            using SqliteConnection connection = factory.CreateConnection();
            return connection.Query<Expense>(
                "SELECT " + Columns + " FROM Expenses WHERE UserId = @UserId AND Title LIKE @Pattern ORDER BY Date DESC, Id DESC",
                new { UserId = userId, Pattern = "%" + text + "%" }).ToList();
        }
    }
}

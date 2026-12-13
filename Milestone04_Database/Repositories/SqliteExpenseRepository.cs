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

        // Totals per category for one user. The database does the counting and adding.
        // LEFT JOIN keeps categories that have no expenses (they get 0).
        public List<CategoryTotal> GetTotalsByCategory(int userId)
        {
            using SqliteConnection connection = factory.CreateConnection();
            string sql = @"
                SELECT c.Name AS CategoryName,
                       COUNT(e.Id) AS Count,
                       ROUND(IFNULL(SUM(CAST(e.Amount AS REAL)), 0), 2) AS Total
                FROM Categories c
                LEFT JOIN Expenses e ON e.CategoryId = c.Id AND e.UserId = @UserId
                GROUP BY c.Id, c.Name
                ORDER BY c.Id";
            return connection.Query<CategoryTotal>(sql, new { UserId = userId }).ToList();
        }

        // Finds an expense by id.
        public Expense? FindById(int id)
        {
            using SqliteConnection connection = factory.CreateConnection();
            return connection.QuerySingleOrDefault<Expense>(
                "SELECT " + Columns + " FROM Expenses WHERE Id = @Id",
                new { Id = id });
        }

        // Inserts a new expense and reads back its new id.
        public Expense Add(Expense expense)
        {
            using SqliteConnection connection = factory.CreateConnection();
            expense.Id = connection.QuerySingle<int>(
                @"INSERT INTO Expenses (UserId, CategoryId, Title, Amount, Date)
                  VALUES (@UserId, @CategoryId, @Title, @Amount, @Date)
                  RETURNING Id",
                expense);
            return expense;
        }

        // Changes an expense. Execute returns how many rows were changed.
        public bool Update(Expense expense)
        {
            using SqliteConnection connection = factory.CreateConnection();
            int rows = connection.Execute(
                @"UPDATE Expenses
                  SET CategoryId = @CategoryId, Title = @Title, Amount = @Amount, Date = @Date
                  WHERE Id = @Id",
                expense);
            return rows == 1;
        }

        // Deletes an expense.
        public bool Delete(int id)
        {
            using SqliteConnection connection = factory.CreateConnection();
            int rows = connection.Execute("DELETE FROM Expenses WHERE Id = @Id", new { Id = id });
            return rows == 1;
        }
    }
}

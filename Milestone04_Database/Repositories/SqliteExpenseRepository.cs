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
    }
}

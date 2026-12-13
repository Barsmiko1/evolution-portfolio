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
    }
}

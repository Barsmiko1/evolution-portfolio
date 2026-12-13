using Dapper;
using Microsoft.Data.Sqlite;
using Milestone04_Database.Database;
using Milestone04_Database.Models;

namespace Milestone04_Database.Repositories
{
    // Reads categories from the Categories table.
    public class SqliteCategoryRepository : ICategoryRepository
    {
        private readonly DbConnectionFactory factory;

        public SqliteCategoryRepository(DbConnectionFactory factory)
        {
            this.factory = factory;
        }
    }
}

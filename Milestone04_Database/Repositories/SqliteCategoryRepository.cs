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

        // Returns all categories.
        public List<Category> GetAll()
        {
            using SqliteConnection connection = factory.CreateConnection();
            return connection.Query<Category>("SELECT Id, Name FROM Categories ORDER BY Id").ToList();
        }

        // Finds a category by id.
        public Category? FindById(int id)
        {
            using SqliteConnection connection = factory.CreateConnection();
            return connection.QuerySingleOrDefault<Category>(
                "SELECT Id, Name FROM Categories WHERE Id = @Id",
                new { Id = id });
        }
    }
}

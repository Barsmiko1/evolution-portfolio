using Dapper;
using Microsoft.Data.Sqlite;

namespace Milestone04_Database.Database
{
    // Creates the tables when the program starts (if they do not exist yet).
    public static class DatabaseInitializer
    {
        public static void Initialize(DbConnectionFactory factory)
        {
            string schemaFile = Path.Combine(AppContext.BaseDirectory, "Database", "schema.sql");
            string sql = File.ReadAllText(schemaFile);

            using SqliteConnection connection = factory.CreateConnection();
            connection.Execute(sql);
        }
    }
}

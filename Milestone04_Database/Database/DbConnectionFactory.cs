using Microsoft.Data.Sqlite;

namespace Milestone04_Database.Database
{
    // Creates connections to the SQLite database file.
    // "Foreign Keys=True" turns on foreign key checks. SQLite has them turned off by default,
    // so they must be turned on for every connection (SQLite and Microsoft.Data.Sqlite docs).
    public class DbConnectionFactory
    {
        private readonly string connectionString;

        public DbConnectionFactory(string databaseFile)
        {
            connectionString = "Data Source=" + databaseFile + ";Foreign Keys=True";
        }

        // Creates and opens a new connection. The caller must dispose it (with "using").
        public SqliteConnection CreateConnection()
        {
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();
            return connection;
        }
    }
}

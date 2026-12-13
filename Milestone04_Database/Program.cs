using Milestone04_Database.Database;
using Milestone04_Database.Presentation;
using Milestone04_Database.Repositories;
using Milestone04_Database.Services;

namespace Milestone04_Database
{
    // The program starts here. It creates the objects of every layer and connects them:
    // repositories (data) -> services (rules) -> menus (presentation).
    class Program
    {
        static void Main(string[] args)
        {
            // database: create the tables if they are not there yet
            DbConnectionFactory factory = new DbConnectionFactory("expenses.db");
            DatabaseInitializer.Initialize(factory);

            // data access layer (now SQLite + Dapper instead of JSON files)
            IUserRepository userRepository = new SqliteUserRepository(factory);
            ICategoryRepository categoryRepository = new SqliteCategoryRepository(factory);
            IExpenseRepository expenseRepository = new SqliteExpenseRepository(factory);

            // service layer
            UserService userService = new UserService(userRepository);
            ExpenseService expenseService = new ExpenseService(expenseRepository, categoryRepository, userService);

            // presentation layer
            AuthMenu authMenu = new AuthMenu(userService);
            ExpenseMenu expenseMenu = new ExpenseMenu(userService, expenseService);

            bool running = true;
            while (running)
            {
                if (userService.CurrentUser == null)
                {
                    running = authMenu.Show();
                }
                else
                {
                    expenseMenu.Show();
                }
            }

            Console.WriteLine("Bye!");
        }
    }
}

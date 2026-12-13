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
            // data access layer
            IUserRepository userRepository = new JsonUserRepository("users.json");
            ICategoryRepository categoryRepository = new JsonCategoryRepository("categories.json");
            IExpenseRepository expenseRepository = new JsonExpenseRepository("expenses.json");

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

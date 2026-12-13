using System.Globalization;
using Milestone03_LayeredConsole.Models;
using Milestone03_LayeredConsole.Services;

namespace Milestone03_LayeredConsole.Presentation
{
    // The menu that is shown when a user is logged in.
    // It only talks to the services, never to the repositories.
    public class ExpenseMenu
    {
        private readonly UserService userService;
        private readonly ExpenseService expenseService;

        public ExpenseMenu(UserService userService, ExpenseService expenseService)
        {
            this.userService = userService;
            this.expenseService = expenseService;
        }
    }
}

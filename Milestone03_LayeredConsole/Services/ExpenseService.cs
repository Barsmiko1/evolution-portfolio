using Milestone03_LayeredConsole.Models;
using Milestone03_LayeredConsole.Repositories;

namespace Milestone03_LayeredConsole.Services
{
    // All work with expenses goes through this class.
    // It checks the rules and makes sure a user only sees and changes their own expenses.
    public class ExpenseService
    {
        private readonly IExpenseRepository expenseRepository;
        private readonly ICategoryRepository categoryRepository;
        private readonly UserService userService;

        public ExpenseService(IExpenseRepository expenseRepository, ICategoryRepository categoryRepository, UserService userService)
        {
            this.expenseRepository = expenseRepository;
            this.categoryRepository = categoryRepository;
            this.userService = userService;
        }

        // Returns the id of the logged in user. Nobody can work with expenses without logging in.
        private int GetCurrentUserId()
        {
            if (userService.CurrentUser == null)
            {
                throw new ValidationException("Please log in first.");
            }
            return userService.CurrentUser.Id;
        }
    }
}

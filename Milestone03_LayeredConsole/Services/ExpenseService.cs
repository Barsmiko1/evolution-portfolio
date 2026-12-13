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

        // Checks the rules for an expense. Throws ValidationException if a rule is broken.
        private void Validate(string title, decimal amount, int categoryId, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ValidationException("Title can not be empty.");
            }
            if (title.Trim().Length > 100)
            {
                throw new ValidationException("Title can have at most 100 characters.");
            }
            if (amount <= 0 || amount > 1000000)
            {
                throw new ValidationException("Amount must be bigger than 0 and not bigger than 1 000 000.");
            }
            if (date > DateTime.Today)
            {
                throw new ValidationException("Date can not be in the future.");
            }
            if (categoryRepository.FindById(categoryId) == null)
            {
                throw new ValidationException("Category " + categoryId + " does not exist.");
            }
        }

        // Returns all categories.
        public List<Category> GetCategories()
        {
            return categoryRepository.GetAll();
        }

        // Returns the name of a category, or "?" if it does not exist.
        public string GetCategoryName(int categoryId)
        {
            Category? category = categoryRepository.FindById(categoryId);
            if (category == null)
            {
                return "?";
            }
            return category.Name;
        }

        // Returns the expenses of the current user.
        public List<Expense> GetMyExpenses()
        {
            return expenseRepository.GetByUser(GetCurrentUserId());
        }

        // Finds the current user's expenses whose title contains the text.
        public List<Expense> FindMyExpenses(string text)
        {
            List<Expense> result = new List<Expense>();
            foreach (Expense expense in GetMyExpenses())
            {
                if (expense.Title.ToLower().Contains(text.Trim().ToLower()))
                {
                    result.Add(expense);
                }
            }
            return result;
        }

        // Returns one expense of the current user. Expenses of other users are treated as "not found".
        public Expense? GetMyExpense(int id)
        {
            Expense? expense = expenseRepository.FindById(id);
            if (expense == null || expense.UserId != GetCurrentUserId())
            {
                return null;
            }
            return expense;
        }

        // Adds a new expense for the current user.
        public Expense AddExpense(string title, decimal amount, int categoryId, DateTime date)
        {
            int userId = GetCurrentUserId();
            Validate(title, amount, categoryId, date);

            Expense expense = new Expense();
            expense.UserId = userId;
            expense.Title = title.Trim();
            expense.Amount = amount;
            expense.CategoryId = categoryId;
            expense.Date = date;
            return expenseRepository.Add(expense);
        }

        // Changes an expense of the current user. Returns false if it is not found.
        public bool UpdateExpense(int id, string title, decimal amount, int categoryId, DateTime date)
        {
            Expense? expense = GetMyExpense(id);
            if (expense == null)
            {
                return false;
            }
            Validate(title, amount, categoryId, date);

            expense.Title = title.Trim();
            expense.Amount = amount;
            expense.CategoryId = categoryId;
            expense.Date = date;
            return expenseRepository.Update(expense);
        }

        // Deletes an expense of the current user. Returns false if it is not found.
        public bool DeleteExpense(int id)
        {
            if (GetMyExpense(id) == null)
            {
                return false;
            }
            return expenseRepository.Delete(id);
        }

        // Makes the "totals per category" report for the current user.
        public List<CategoryTotal> GetMyTotals()
        {
            List<Expense> myExpenses = GetMyExpenses();
            List<CategoryTotal> totals = new List<CategoryTotal>();

            foreach (Category category in categoryRepository.GetAll())
            {
                CategoryTotal line = new CategoryTotal();
                line.CategoryName = category.Name;
                foreach (Expense expense in myExpenses)
                {
                    if (expense.CategoryId == category.Id)
                    {
                        line.Count++;
                        line.Total = line.Total + expense.Amount;
                    }
                }
                totals.Add(line);
            }
            return totals;
        }
    }
}

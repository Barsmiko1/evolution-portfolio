using Milestone05_WebAPI.Models;
using Milestone05_WebAPI.Repositories;

namespace Milestone05_WebAPI.Services
{
    // All work with expenses. Every method gets the userId of the owner,
    // so a user can only see and change their own expenses.
    public class ExpenseService
    {
        private readonly IExpenseRepository expenseRepository;
        private readonly ICategoryRepository categoryRepository;

        public ExpenseService(IExpenseRepository expenseRepository, ICategoryRepository categoryRepository)
        {
            this.expenseRepository = expenseRepository;
            this.categoryRepository = categoryRepository;
        }

        // Checks the rules that the DTO attributes can not check. Throws ValidationException.
        private void Validate(string title, decimal amount, int categoryId, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ValidationException("Title can not be empty.");
            }
            if (amount <= 0 || amount > 1000000)
            {
                throw new ValidationException("Amount must be bigger than 0 and not bigger than 1 000 000.");
            }
            if (date.Date > DateTime.Today)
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

        // Returns the expenses of a user. If search is given, only titles that contain it.
        public List<Expense> GetExpenses(int userId, string? search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return expenseRepository.GetByUser(userId);
            }
            return expenseRepository.Search(userId, search.Trim());
        }

        // Returns one expense of the user, or null if it does not exist or belongs to somebody else.
        public Expense? GetExpense(int userId, int id)
        {
            Expense? expense = expenseRepository.FindById(id);
            if (expense == null || expense.UserId != userId)
            {
                return null;
            }
            return expense;
        }

        // Adds a new expense for the user.
        public Expense AddExpense(int userId, string title, decimal amount, int categoryId, DateTime date)
        {
            Validate(title, amount, categoryId, date);

            Expense expense = new Expense();
            expense.UserId = userId;
            expense.Title = title.Trim();
            expense.Amount = amount;
            expense.CategoryId = categoryId;
            expense.Date = date.Date;
            return expenseRepository.Add(expense);
        }

        // Changes an expense of the user. Returns null if it is not found.
        public Expense? UpdateExpense(int userId, int id, string title, decimal amount, int categoryId, DateTime date)
        {
            Expense? expense = GetExpense(userId, id);
            if (expense == null)
            {
                return null;
            }
            Validate(title, amount, categoryId, date);

            expense.Title = title.Trim();
            expense.Amount = amount;
            expense.CategoryId = categoryId;
            expense.Date = date.Date;
            expenseRepository.Update(expense);
            return expense;
        }

        // Deletes an expense of the user. Returns false if it is not found.
        public bool DeleteExpense(int userId, int id)
        {
            if (GetExpense(userId, id) == null)
            {
                return false;
            }
            return expenseRepository.Delete(id);
        }

        // Totals per category for the user (the SQL GROUP BY query from Milestone 04).
        public List<CategoryTotal> GetTotals(int userId)
        {
            return expenseRepository.GetTotalsByCategory(userId);
        }
    }
}

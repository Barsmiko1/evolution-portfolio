using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Repositories
{
    // Database work for expenses.
    public interface IExpenseRepository
    {
        Expense? GetById(int id);
        ExpensePage GetPage(int userId, string? search, int? categoryId, DateTime? from, DateTime? to,
            string sortBy, bool descending, int page, int pageSize);
        List<CategoryTotal> GetCategoryTotals(int userId, DateTime? from, DateTime? to);
        void Add(Expense expense);
        void Update(Expense expense);
        void Delete(Expense expense);
    }
}

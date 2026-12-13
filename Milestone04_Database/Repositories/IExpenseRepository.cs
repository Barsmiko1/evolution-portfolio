using Milestone04_Database.Models;

namespace Milestone04_Database.Repositories
{
    // What the program needs to do with saved expenses.
    // New in Milestone 04: Search and GetTotalsByCategory, because SQL can do this work for us.
    public interface IExpenseRepository
    {
        List<Expense> GetByUser(int userId);
        List<Expense> Search(int userId, string text);
        List<CategoryTotal> GetTotalsByCategory(int userId);
        Expense? FindById(int id);
        Expense Add(Expense expense);
        bool Update(Expense expense);
        bool Delete(int id);
    }
}

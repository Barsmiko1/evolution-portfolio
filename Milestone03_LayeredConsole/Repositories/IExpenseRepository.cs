using Milestone03_LayeredConsole.Models;

namespace Milestone03_LayeredConsole.Repositories
{
    // What the program needs to do with saved expenses.
    public interface IExpenseRepository
    {
        List<Expense> GetByUser(int userId);
        Expense? FindById(int id);
        Expense Add(Expense expense);
        bool Update(Expense expense);
        bool Delete(int id);
    }
}

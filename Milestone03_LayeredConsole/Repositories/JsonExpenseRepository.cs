using Milestone03_LayeredConsole.Models;

namespace Milestone03_LayeredConsole.Repositories
{
    // Saves the expenses of all users in one JSON file.
    public class JsonExpenseRepository : IExpenseRepository
    {
        private readonly string fileName;

        public JsonExpenseRepository(string fileName)
        {
            this.fileName = fileName;
        }

        // Returns only the expenses of one user.
        public List<Expense> GetByUser(int userId)
        {
            List<Expense> result = new List<Expense>();
            foreach (Expense expense in JsonFileHelper.LoadList<Expense>(fileName))
            {
                if (expense.UserId == userId)
                {
                    result.Add(expense);
                }
            }
            return result;
        }

        // Finds an expense by id.
        public Expense? FindById(int id)
        {
            foreach (Expense expense in JsonFileHelper.LoadList<Expense>(fileName))
            {
                if (expense.Id == id)
                {
                    return expense;
                }
            }
            return null;
        }
    }
}

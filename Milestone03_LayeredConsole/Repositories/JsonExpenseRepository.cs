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

        // Saves a new expense and gives it the next free id.
        public Expense Add(Expense expense)
        {
            List<Expense> expenses = JsonFileHelper.LoadList<Expense>(fileName);

            int nextId = 1;
            foreach (Expense existing in expenses)
            {
                if (existing.Id >= nextId)
                {
                    nextId = existing.Id + 1;
                }
            }

            expense.Id = nextId;
            expenses.Add(expense);
            JsonFileHelper.SaveList(fileName, expenses);
            return expense;
        }

        // Replaces the saved expense that has the same id.
        public bool Update(Expense expense)
        {
            List<Expense> expenses = JsonFileHelper.LoadList<Expense>(fileName);
            for (int i = 0; i < expenses.Count; i++)
            {
                if (expenses[i].Id == expense.Id)
                {
                    expenses[i] = expense;
                    JsonFileHelper.SaveList(fileName, expenses);
                    return true;
                }
            }
            return false;
        }

        // Deletes the expense with this id.
        public bool Delete(int id)
        {
            List<Expense> expenses = JsonFileHelper.LoadList<Expense>(fileName);
            for (int i = 0; i < expenses.Count; i++)
            {
                if (expenses[i].Id == id)
                {
                    expenses.RemoveAt(i);
                    JsonFileHelper.SaveList(fileName, expenses);
                    return true;
                }
            }
            return false;
        }
    }
}

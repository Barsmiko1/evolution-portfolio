using Milestone02_OOP.Models;
using Milestone02_OOP.Storage;

namespace Milestone02_OOP
{
    // ExpenseBook keeps all expenses and categories.
    // The lists are private, so other classes must use the methods below.
    public class ExpenseBook
    {
        private readonly JsonFileStorage storage;
        private readonly List<Expense> expenses;
        private readonly List<Category> categories;
        private int nextExpenseId;

        // Loads the data from the file. The first time it creates some default categories.
        public ExpenseBook(JsonFileStorage storage)
        {
            this.storage = storage;
            ExpenseData data = storage.Load();
            expenses = data.Expenses;
            categories = data.Categories;
            nextExpenseId = data.NextExpenseId;

            if (categories.Count == 0)
            {
                categories.Add(new Category(1, "Food"));
                categories.Add(new Category(2, "Transport"));
                categories.Add(new Category(3, "Bills"));
                categories.Add(new Category(4, "Fun"));
                categories.Add(new Category(5, "Other"));
                Save();
            }
        }

        // Saves everything to the JSON file.
        private void Save()
        {
            ExpenseData data = new ExpenseData();
            data.Expenses = expenses;
            data.Categories = categories;
            data.NextExpenseId = nextExpenseId;
            storage.Save(data);
        }

        // Returns the categories. A copy is returned so nobody can change our list.
        public List<Category> GetCategories()
        {
            return new List<Category>(categories);
        }

        // Finds a category by id. Returns null if it does not exist.
        public Category? FindCategory(int id)
        {
            foreach (Category category in categories)
            {
                if (category.Id == id)
                {
                    return category;
                }
            }
            return null;
        }

        // Creates a new expense and saves it.
        public Expense AddExpense(string title, decimal amount, int categoryId, DateTime date)
        {
            if (FindCategory(categoryId) == null)
            {
                throw new ArgumentException("Category " + categoryId + " does not exist.");
            }

            Expense expense = new Expense(nextExpenseId, title, amount, categoryId, date);
            expenses.Add(expense);
            nextExpenseId++;
            Save();
            return expense;
        }

        // Returns a copy of all expenses, so nobody can change our list.
        public List<Expense> GetAllExpenses()
        {
            return new List<Expense>(expenses);
        }

        // Finds one expense by id. Returns null if it does not exist.
        public Expense? FindExpenseById(int id)
        {
            foreach (Expense expense in expenses)
            {
                if (expense.Id == id)
                {
                    return expense;
                }
            }
            return null;
        }

        // Finds expenses whose title contains the text (big and small letters do not matter).
        public List<Expense> FindExpenses(string text)
        {
            List<Expense> result = new List<Expense>();
            foreach (Expense expense in expenses)
            {
                if (expense.Title.ToLower().Contains(text.ToLower()))
                {
                    result.Add(expense);
                }
            }
            return result;
        }

        // Changes an expense. Returns false if the expense does not exist.
        public bool UpdateExpense(int id, string title, decimal amount, int categoryId, DateTime date)
        {
            Expense? expense = FindExpenseById(id);
            if (expense == null)
            {
                return false;
            }
            if (FindCategory(categoryId) == null)
            {
                throw new ArgumentException("Category " + categoryId + " does not exist.");
            }

            expense.Update(title, amount, categoryId, date);
            Save();
            return true;
        }

        // Deletes an expense. Returns false if the expense does not exist.
        public bool DeleteExpense(int id)
        {
            Expense? expense = FindExpenseById(id);
            if (expense == null)
            {
                return false;
            }

            expenses.Remove(expense);
            Save();
            return true;
        }

        // Adds up all expenses.
        public decimal GetTotal()
        {
            decimal total = 0;
            foreach (Expense expense in expenses)
            {
                total = total + expense.Amount;
            }
            return total;
        }

        // Adds up the expenses of one category.
        public decimal GetTotalForCategory(int categoryId)
        {
            decimal total = 0;
            foreach (Expense expense in expenses)
            {
                if (expense.CategoryId == categoryId)
                {
                    total = total + expense.Amount;
                }
            }
            return total;
        }
    }
}

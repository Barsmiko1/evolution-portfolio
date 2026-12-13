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

        // Shows the menu once and runs the chosen action.
        public void Show()
        {
            Console.WriteLine();
            Console.WriteLine("===== Expenses of " + userService.CurrentUser?.Username + " =====");
            Console.WriteLine("1. Add expense");
            Console.WriteLine("2. List my expenses");
            Console.WriteLine("3. Find expense");
            Console.WriteLine("4. Edit expense");
            Console.WriteLine("5. Delete expense");
            Console.WriteLine("6. Totals per category");
            Console.WriteLine("9. Logout");
            Console.Write("Choose: ");
            // when the input ends (null) we log out
            string choice = (Console.ReadLine() ?? "9").Trim();

            try
            {
                switch (choice)
                {
                    case "1": AddExpense(); break;
                    case "2": PrintList(expenseService.GetMyExpenses()); break;
                    case "3": PrintList(expenseService.FindMyExpenses(ConsoleInput.ReadText("Search text: "))); break;
                    case "4": EditExpense(); break;
                    case "5": DeleteExpense(); break;
                    case "6": ShowTotals(); break;
                    case "9": userService.Logout(); Console.WriteLine("You are logged out."); break;
                    default: Console.WriteLine("Unknown choice, try again."); break;
                }
            }
            catch (ValidationException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // Prints a list of expenses.
        private void PrintList(List<Expense> expenses)
        {
            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses.");
            }
            foreach (Expense expense in expenses)
            {
                Console.WriteLine(expense.Id + ". " + expense.Date.ToString("yyyy-MM-dd") + "  " + expense.Title + "  "
                    + expense.Amount.ToString("0.00", CultureInfo.InvariantCulture) + " EUR  ("
                    + expenseService.GetCategoryName(expense.CategoryId) + ")");
            }
        }

        // Shows the categories and asks the user to choose one.
        private int ChooseCategory()
        {
            foreach (Category category in expenseService.GetCategories())
            {
                Console.WriteLine("   " + category.Id + ". " + category.Name);
            }
            return ConsoleInput.ReadInt("Category number: ");
        }

        // Asks for the data and adds an expense.
        private void AddExpense()
        {
            string title = ConsoleInput.ReadText("Title: ");
            decimal amount = ConsoleInput.ReadAmount("Amount: ");
            int categoryId = ChooseCategory();
            DateTime date = ConsoleInput.ReadDate("Date (yyyy-MM-dd, empty = today): ");

            Expense expense = expenseService.AddExpense(title, amount, categoryId, date);
            Console.WriteLine("Expense " + expense.Id + " added.");
        }

        // Asks which expense to change and the new data.
        private void EditExpense()
        {
            int id = ConsoleInput.ReadInt("Id of the expense to edit: ");
            if (expenseService.GetMyExpense(id) == null)
            {
                Console.WriteLine("You have no expense with id " + id + ".");
                return;
            }

            string title = ConsoleInput.ReadText("New title: ");
            decimal amount = ConsoleInput.ReadAmount("New amount: ");
            int categoryId = ChooseCategory();
            DateTime date = ConsoleInput.ReadDate("New date (yyyy-MM-dd, empty = today): ");

            expenseService.UpdateExpense(id, title, amount, categoryId, date);
            Console.WriteLine("Expense changed.");
        }

        // Asks which expense to delete.
        private void DeleteExpense()
        {
            int id = ConsoleInput.ReadInt("Id of the expense to delete: ");
            if (expenseService.DeleteExpense(id))
            {
                Console.WriteLine("Expense deleted.");
            }
            else
            {
                Console.WriteLine("You have no expense with id " + id + ".");
            }
        }

        // Shows how much the user spent in every category.
        private void ShowTotals()
        {
            decimal all = 0;
            foreach (CategoryTotal line in expenseService.GetMyTotals())
            {
                Console.WriteLine(line.CategoryName + ": " + line.Count + " expenses, "
                    + line.Total.ToString("0.00", CultureInfo.InvariantCulture) + " EUR");
                all = all + line.Total;
            }
            Console.WriteLine("All together: " + all.ToString("0.00", CultureInfo.InvariantCulture) + " EUR");
        }
    }
}

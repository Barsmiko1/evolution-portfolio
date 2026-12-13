using System.Globalization;
using Milestone02_OOP.Models;
using Milestone02_OOP.Storage;

namespace Milestone02_OOP
{
    // The console menu. All the data work is done by the ExpenseBook object.
    class Program
    {
        static ExpenseBook book = new ExpenseBook(new JsonFileStorage("expenses.json"));

        // Asks the user for a text and repeats until the text is not empty.
        static string ReadText(string question)
        {
            while (true)
            {
                Console.Write(question);
                string text = (Console.ReadLine() ?? "").Trim();
                if (text != "")
                {
                    return text;
                }
                Console.WriteLine("Please type something.");
            }
        }

        // Asks the user for a whole number.
        static int ReadInt(string question)
        {
            while (true)
            {
                int number;
                if (int.TryParse(ReadText(question), out number))
                {
                    return number;
                }
                Console.WriteLine("Please type a whole number.");
            }
        }

        // Asks the user for an amount of money. Both 2.50 and 2,50 are accepted.
        static decimal ReadAmount(string question)
        {
            while (true)
            {
                string text = ReadText(question).Replace(',', '.');
                decimal amount;
                if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
                {
                    return amount;
                }
                Console.WriteLine("Please type a number, for example 12.50");
            }
        }

        // Asks the user for a date like 2026-12-13. Empty answer means today.
        static DateTime ReadDate(string question)
        {
            while (true)
            {
                Console.Write(question);
                string text = (Console.ReadLine() ?? "").Trim();
                if (text == "")
                {
                    return DateTime.Today;
                }

                DateTime date;
                if (DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                {
                    return date;
                }
                Console.WriteLine("Please type the date like 2026-12-13");
            }
        }

        // Shows the categories and lets the user choose one.
        static int ChooseCategory()
        {
            foreach (Category category in book.GetCategories())
            {
                Console.WriteLine("   " + category);
            }
            return ReadInt("Category number: ");
        }

        // Shows one expense together with the name of its category.
        static void PrintExpense(Expense expense)
        {
            Category? category = book.FindCategory(expense.CategoryId);
            string categoryName = "?";
            if (category != null)
            {
                categoryName = category.Name;
            }
            Console.WriteLine(expense + "  (" + categoryName + ")");
        }

        // Asks for the data and adds a new expense.
        static void AddExpense()
        {
            string title = ReadText("Title: ");
            decimal amount = ReadAmount("Amount: ");
            int categoryId = ChooseCategory();
            DateTime date = ReadDate("Date (yyyy-MM-dd, empty = today): ");

            try
            {
                Expense expense = book.AddExpense(title, amount, categoryId, date);
                Console.WriteLine("Expense " + expense.Id + " added.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Not added: " + ex.Message);
            }
        }

        // Shows all expenses.
        static void ListExpenses()
        {
            List<Expense> all = book.GetAllExpenses();
            if (all.Count == 0)
            {
                Console.WriteLine("There are no expenses yet.");
            }
            foreach (Expense expense in all)
            {
                PrintExpense(expense);
            }
        }

        // Shows the expenses whose title contains the search text.
        static void FindExpenses()
        {
            List<Expense> found = book.FindExpenses(ReadText("Search text: "));
            if (found.Count == 0)
            {
                Console.WriteLine("Nothing was found.");
            }
            foreach (Expense expense in found)
            {
                PrintExpense(expense);
            }
        }

        // Changes an existing expense.
        static void EditExpense()
        {
            int id = ReadInt("Id of the expense to edit: ");
            Expense? expense = book.FindExpenseById(id);
            if (expense == null)
            {
                Console.WriteLine("There is no expense with id " + id + ".");
                return;
            }

            PrintExpense(expense);
            string title = ReadText("New title: ");
            decimal amount = ReadAmount("New amount: ");
            int categoryId = ChooseCategory();
            DateTime date = ReadDate("New date (yyyy-MM-dd, empty = today): ");

            try
            {
                book.UpdateExpense(id, title, amount, categoryId, date);
                Console.WriteLine("Expense changed.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Not changed: " + ex.Message);
            }
        }

        // Deletes an expense.
        static void DeleteExpense()
        {
            int id = ReadInt("Id of the expense to delete: ");
            if (book.DeleteExpense(id))
            {
                Console.WriteLine("Expense deleted.");
            }
            else
            {
                Console.WriteLine("There is no expense with id " + id + ".");
            }
        }

        // Shows the total and the total of every category.
        static void ShowTotals()
        {
            foreach (Category category in book.GetCategories())
            {
                decimal total = book.GetTotalForCategory(category.Id);
                Console.WriteLine(category.Name + ": " + total.ToString("0.00", CultureInfo.InvariantCulture) + " EUR");
            }
            Console.WriteLine("All together: " + book.GetTotal().ToString("0.00", CultureInfo.InvariantCulture) + " EUR");
        }

        // Prints the menu.
        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("===== Expense Tracker (OOP) =====");
            Console.WriteLine("1. Add expense");
            Console.WriteLine("2. List expenses");
            Console.WriteLine("3. Find expense");
            Console.WriteLine("4. Edit expense");
            Console.WriteLine("5. Delete expense");
            Console.WriteLine("6. Show totals");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");
        }

        // The program starts here.
        static void Main(string[] args)
        {
            bool running = true;
            while (running)
            {
                ShowMenu();
                // when the input ends (null) we treat it like choosing 0
                string choice = (Console.ReadLine() ?? "0").Trim();

                switch (choice)
                {
                    case "1": AddExpense(); break;
                    case "2": ListExpenses(); break;
                    case "3": FindExpenses(); break;
                    case "4": EditExpense(); break;
                    case "5": DeleteExpense(); break;
                    case "6": ShowTotals(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Unknown choice, try again."); break;
                }
            }

            Console.WriteLine("Bye!");
        }
    }
}

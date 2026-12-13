using System.Globalization;
using System.Text.Json;

namespace Milestone01_BasicConsole
{
    // The whole program is in this class. All data is kept in one list.
    class Program
    {
        static List<Expense> expenses = new List<Expense>();
        static string fileName = "expenses.json";
        static int nextId = 1;

        // the same options are reused every time (recommended in the System.Text.Json docs)
        static JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };

        // Writes all expenses to the JSON file.
        static void SaveToFile()
        {
            string json = JsonSerializer.Serialize(expenses, jsonOptions);
            File.WriteAllText(fileName, json);
        }

        // Reads the expenses from the JSON file when the program starts.
        static void LoadFromFile()
        {
            if (!File.Exists(fileName))
            {
                return;
            }

            try
            {
                string json = File.ReadAllText(fileName);
                List<Expense>? loaded = JsonSerializer.Deserialize<List<Expense>>(json);
                if (loaded != null)
                {
                    expenses = loaded;
                }
            }
            catch (JsonException)
            {
                Console.WriteLine("The file " + fileName + " is broken, starting with an empty list.");
            }

            // the next id is one bigger than the biggest id we have
            foreach (Expense expense in expenses)
            {
                if (expense.Id >= nextId)
                {
                    nextId = expense.Id + 1;
                }
            }
        }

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

        // Asks the user for an amount of money. Both 2.50 and 2,50 are accepted.
        static decimal ReadAmount(string question)
        {
            while (true)
            {
                string text = ReadText(question).Replace(',', '.');
                decimal amount;
                if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount) && amount > 0)
                {
                    return amount;
                }
                Console.WriteLine("Please type a number bigger than 0, for example 12.50");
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

        // Shows one expense on one line.
        static void PrintExpense(Expense expense)
        {
            Console.WriteLine(expense.Id + ". " + expense.Date.ToString("yyyy-MM-dd") + "  " + expense.Title
                + "  (" + expense.Category + ")  " + expense.Amount.ToString("0.00", CultureInfo.InvariantCulture) + " EUR");
        }

        // Asks the user for the data of a new expense and adds it to the list.
        static void AddExpense()
        {
            Expense expense = new Expense();
            expense.Id = nextId;
            expense.Title = ReadText("Title: ");
            expense.Amount = ReadAmount("Amount: ");
            expense.Category = ReadText("Category (for example Food, Transport): ");
            expense.Date = ReadDate("Date (yyyy-MM-dd, empty = today): ");

            expenses.Add(expense);
            nextId++;
            SaveToFile();
            Console.WriteLine("Expense added.");
        }

        // Shows all expenses.
        static void ListExpenses()
        {
            if (expenses.Count == 0)
            {
                Console.WriteLine("There are no expenses yet.");
                return;
            }

            for (int i = 0; i < expenses.Count; i++)
            {
                PrintExpense(expenses[i]);
            }
        }

        // Shows the expenses whose title or category contains the search text.
        static void FindExpenses()
        {
            string search = ReadText("Search text: ").ToLower();
            int found = 0;

            foreach (Expense expense in expenses)
            {
                if (expense.Title.ToLower().Contains(search) || expense.Category.ToLower().Contains(search))
                {
                    PrintExpense(expense);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine("Nothing was found.");
            }
        }

        // Deletes the expense with the id the user types.
        static void DeleteExpense()
        {
            string text = ReadText("Id of the expense to delete: ");
            int id;
            if (!int.TryParse(text, out id))
            {
                Console.WriteLine("The id must be a whole number.");
                return;
            }

            for (int i = 0; i < expenses.Count; i++)
            {
                if (expenses[i].Id == id)
                {
                    expenses.RemoveAt(i);
                    SaveToFile();
                    Console.WriteLine("Expense deleted.");
                    return;
                }
            }

            Console.WriteLine("There is no expense with id " + id + ".");
        }

        // Adds up all expenses and shows the total.
        static void ShowTotal()
        {
            decimal total = 0;
            foreach (Expense expense in expenses)
            {
                total = total + expense.Amount;
            }
            Console.WriteLine("You spent " + total.ToString("0.00", CultureInfo.InvariantCulture) + " EUR on " + expenses.Count + " expenses.");
        }

        // Prints the menu.
        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("===== Expense Tracker =====");
            Console.WriteLine("1. Add expense");
            Console.WriteLine("2. List expenses");
            Console.WriteLine("3. Find expense");
            Console.WriteLine("4. Delete expense");
            Console.WriteLine("5. Show total");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");
        }

        // The program starts here. It loads the file and shows the menu until the user chooses 0.
        static void Main(string[] args)
        {
            LoadFromFile();

            bool running = true;
            while (running)
            {
                ShowMenu();
                // when the input ends (null) we treat it like choosing 0
                string choice = (Console.ReadLine() ?? "0").Trim();

                if (choice == "1")
                {
                    AddExpense();
                }
                else if (choice == "2")
                {
                    ListExpenses();
                }
                else if (choice == "3")
                {
                    FindExpenses();
                }
                else if (choice == "4")
                {
                    DeleteExpense();
                }
                else if (choice == "5")
                {
                    ShowTotal();
                }
                else if (choice == "0")
                {
                    running = false;
                }
                else
                {
                    Console.WriteLine("Unknown choice, try again.");
                }
            }

            Console.WriteLine("Bye!");
        }
    }
}

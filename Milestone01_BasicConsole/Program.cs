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
    }
}

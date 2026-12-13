using System.Globalization;
using Milestone02_OOP.Models;
using Milestone02_OOP.Storage;

namespace Milestone02_OOP
{
    // The console menu. All the data work is done by the ExpenseBook object.
    class Program
    {
        static ExpenseBook book = new ExpenseBook(new JsonFileStorage("expenses.json"));
    }
}

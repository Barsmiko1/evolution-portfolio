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
    }
}

using Milestone03_LayeredConsole.Models;

namespace Milestone03_LayeredConsole.Repositories
{
    // Saves users in a JSON file.
    public class JsonUserRepository : IUserRepository
    {
        private readonly string fileName;

        public JsonUserRepository(string fileName)
        {
            this.fileName = fileName;
        }
    }
}

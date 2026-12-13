using Milestone03_LayeredConsole.Models;

namespace Milestone03_LayeredConsole.Repositories
{
    // What the program needs to do with saved users.
    // The service only knows this interface, not if the data is in a file or a database.
    public interface IUserRepository
    {
        User? FindById(int id);
        User? FindByUsername(string username);
        User Add(User user);
    }
}

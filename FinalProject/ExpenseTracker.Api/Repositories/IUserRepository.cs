using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Repositories
{
    // Database work for users. The services only know this interface.
    public interface IUserRepository
    {
        User? GetById(int id);
        User? GetByUsername(string username);
        bool UsernameExists(string username);
        void Add(User user);
    }
}

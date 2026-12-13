using Milestone03_LayeredConsole.Models;

namespace Milestone03_LayeredConsole.Repositories
{
    // What the program needs to do with saved categories.
    public interface ICategoryRepository
    {
        List<Category> GetAll();
        Category? FindById(int id);
    }
}

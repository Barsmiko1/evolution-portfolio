using Milestone04_Database.Models;

namespace Milestone04_Database.Repositories
{
    // What the program needs to do with saved categories.
    public interface ICategoryRepository
    {
        List<Category> GetAll();
        Category? FindById(int id);
    }
}

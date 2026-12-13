using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Repositories
{
    // What the program needs to do with saved categories.
    public interface ICategoryRepository
    {
        List<Category> GetAll();
        Category? FindById(int id);
    }
}

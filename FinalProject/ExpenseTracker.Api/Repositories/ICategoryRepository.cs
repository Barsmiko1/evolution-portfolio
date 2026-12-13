using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Repositories
{
    // Database work for categories.
    public interface ICategoryRepository
    {
        List<Category> GetAll();
        Category? GetById(int id);
    }
}

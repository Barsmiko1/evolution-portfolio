using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Repositories
{
    // Reads categories with Entity Framework Core.
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext db;

        public CategoryRepository(AppDbContext db)
        {
            this.db = db;
        }

        // Returns all categories sorted by name.
        public List<Category> GetAll()
        {
            return db.Categories.OrderBy(c => c.Name).ToList();
        }

        // Finds a category by id, or null.
        public Category? GetById(int id)
        {
            return db.Categories.FirstOrDefault(c => c.Id == id);
        }
    }
}

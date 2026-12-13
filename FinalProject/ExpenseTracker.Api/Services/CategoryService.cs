using ExpenseTracker.Api.Dtos;
using ExpenseTracker.Api.Errors;
using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Repositories;

namespace ExpenseTracker.Api.Services
{
    // Business logic for categories (they can only be read).
    public class CategoryService
    {
        private readonly ICategoryRepository categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            this.categoryRepository = categoryRepository;
        }

        // Returns all categories.
        public List<CategoryResponse> GetAll()
        {
            List<CategoryResponse> result = new List<CategoryResponse>();
            foreach (Category category in categoryRepository.GetAll())
            {
                result.Add(new CategoryResponse { Id = category.Id, Name = category.Name });
            }
            return result;
        }

        // Returns one category, or throws NotFoundException.
        public CategoryResponse GetById(int id)
        {
            Category? category = categoryRepository.GetById(id);
            if (category == null)
            {
                throw new NotFoundException("Category " + id + " does not exist.");
            }
            return new CategoryResponse { Id = category.Id, Name = category.Name };
        }
    }
}

using Milestone03_LayeredConsole.Models;

namespace Milestone03_LayeredConsole.Repositories
{
    // Saves categories in a JSON file. The first time it creates the default categories.
    public class JsonCategoryRepository : ICategoryRepository
    {
        private readonly string fileName;

        public JsonCategoryRepository(string fileName)
        {
            this.fileName = fileName;

            if (!File.Exists(fileName))
            {
                List<Category> defaults = new List<Category>();
                defaults.Add(new Category { Id = 1, Name = "Food" });
                defaults.Add(new Category { Id = 2, Name = "Transport" });
                defaults.Add(new Category { Id = 3, Name = "Bills" });
                defaults.Add(new Category { Id = 4, Name = "Fun" });
                defaults.Add(new Category { Id = 5, Name = "Other" });
                JsonFileHelper.SaveList(fileName, defaults);
            }
        }

        // Returns all categories.
        public List<Category> GetAll()
        {
            return JsonFileHelper.LoadList<Category>(fileName);
        }

        // Finds a category by id.
        public Category? FindById(int id)
        {
            foreach (Category category in GetAll())
            {
                if (category.Id == id)
                {
                    return category;
                }
            }
            return null;
        }
    }
}

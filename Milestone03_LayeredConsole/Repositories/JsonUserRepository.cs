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

        // Finds a user by id.
        public User? FindById(int id)
        {
            foreach (User user in JsonFileHelper.LoadList<User>(fileName))
            {
                if (user.Id == id)
                {
                    return user;
                }
            }
            return null;
        }

        // Finds a user by username. Big and small letters do not matter.
        public User? FindByUsername(string username)
        {
            foreach (User user in JsonFileHelper.LoadList<User>(fileName))
            {
                if (user.Username.ToLower() == username.ToLower())
                {
                    return user;
                }
            }
            return null;
        }

        // Saves a new user and gives it the next free id.
        public User Add(User user)
        {
            List<User> users = JsonFileHelper.LoadList<User>(fileName);

            int nextId = 1;
            foreach (User existing in users)
            {
                if (existing.Id >= nextId)
                {
                    nextId = existing.Id + 1;
                }
            }

            user.Id = nextId;
            users.Add(user);
            JsonFileHelper.SaveList(fileName, users);
            return user;
        }
    }
}

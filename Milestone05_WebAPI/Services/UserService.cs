using Milestone05_WebAPI.Models;
using Milestone05_WebAPI.Repositories;

namespace Milestone05_WebAPI.Services
{
    // Register and login for the Web API.
    // A web API does not remember who is logged in between requests,
    // so there is no CurrentUser here. Every request says which user it is about.
    public class UserService
    {
        private readonly IUserRepository userRepository;

        public UserService(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }

        // Finds a user by id. Returns null if the user does not exist.
        public User? FindById(int id)
        {
            return userRepository.FindById(id);
        }

        // Checks if somebody already has this username.
        public bool IsUsernameTaken(string username)
        {
            return userRepository.FindByUsername(username.Trim()) != null;
        }
    }
}

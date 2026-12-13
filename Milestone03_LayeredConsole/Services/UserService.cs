using Milestone03_LayeredConsole.Models;
using Milestone03_LayeredConsole.Repositories;

namespace Milestone03_LayeredConsole.Services
{
    // Register, login and logout. It also remembers who is logged in (the current user).
    public class UserService
    {
        private readonly IUserRepository userRepository;

        // The user that is logged in now, or null if nobody is logged in.
        public User? CurrentUser { get; private set; }

        public UserService(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }
    }
}

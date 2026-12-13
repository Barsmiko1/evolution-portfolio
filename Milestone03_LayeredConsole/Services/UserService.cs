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

        // Creates a new user. Throws ValidationException if a rule is broken.
        public User Register(string username, string password)
        {
            username = username.Trim();

            if (username.Length < 3 || username.Length > 20)
            {
                throw new ValidationException("Username must have 3 to 20 characters.");
            }
            foreach (char c in username)
            {
                if (!char.IsLetterOrDigit(c))
                {
                    throw new ValidationException("Username can only have letters and digits.");
                }
            }
            if (password.Length < 6)
            {
                throw new ValidationException("Password must have at least 6 characters.");
            }
            if (userRepository.FindByUsername(username) != null)
            {
                throw new ValidationException("Username '" + username + "' is already taken.");
            }

            User user = new User();
            user.Username = username;
            user.PasswordSalt = PasswordHasher.CreateSalt();
            user.PasswordHash = PasswordHasher.HashPassword(password, user.PasswordSalt);
            return userRepository.Add(user);
        }

        // Logs the user in. Returns false if the username or password is wrong.
        public bool Login(string username, string password)
        {
            User? user = userRepository.FindByUsername(username.Trim());
            if (user == null)
            {
                return false;
            }
            if (!PasswordHasher.CheckPassword(password, user.PasswordSalt, user.PasswordHash))
            {
                return false;
            }

            CurrentUser = user;
            return true;
        }

        // Logs the current user out.
        public void Logout()
        {
            CurrentUser = null;
        }
    }
}

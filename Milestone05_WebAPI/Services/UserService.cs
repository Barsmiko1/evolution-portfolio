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
            if (IsUsernameTaken(username))
            {
                throw new ValidationException("Username '" + username + "' is already taken.");
            }

            User user = new User();
            user.Username = username;
            user.PasswordSalt = PasswordHasher.CreateSalt();
            user.PasswordHash = PasswordHasher.HashPassword(password, user.PasswordSalt);
            return userRepository.Add(user);
        }

        // Checks the username and password. Returns the user, or null if they are wrong.
        public User? Login(string username, string password)
        {
            User? user = userRepository.FindByUsername(username.Trim());
            if (user == null)
            {
                return null;
            }
            if (!PasswordHasher.CheckPassword(password, user.PasswordSalt, user.PasswordHash))
            {
                return null;
            }
            return user;
        }
    }
}

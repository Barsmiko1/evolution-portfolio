using ExpenseTracker.Api.Dtos;
using ExpenseTracker.Api.Errors;
using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Repositories;
using ExpenseTracker.Api.Security;

namespace ExpenseTracker.Api.Services
{
    // Business rules for users: register, login and "who am I".
    public class AuthService
    {
        private readonly IUserRepository userRepository;
        private readonly TokenService tokenService;
        private readonly JwtSettings jwtSettings;

        public AuthService(IUserRepository userRepository, TokenService tokenService, JwtSettings jwtSettings)
        {
            this.userRepository = userRepository;
            this.tokenService = tokenService;
            this.jwtSettings = jwtSettings;
        }

        // Turns a User entity into the UserResponse DTO.
        private static UserResponse ToResponse(User user)
        {
            UserResponse response = new UserResponse();
            response.Id = user.Id;
            response.Username = user.Username;
            response.CreatedAt = user.CreatedAt;
            return response;
        }

        // Creates a new user. Rules: letters and digits only, username free,
        // password with at least one letter and one digit.
        public UserResponse Register(RegisterRequest request)
        {
            string username = request.Username.Trim();

            foreach (char c in username)
            {
                if (!char.IsLetterOrDigit(c))
                {
                    throw new ValidationException("Username can only have letters and digits.");
                }
            }

            bool hasLetter = false;
            bool hasDigit = false;
            foreach (char c in request.Password)
            {
                if (char.IsLetter(c))
                {
                    hasLetter = true;
                }
                if (char.IsDigit(c))
                {
                    hasDigit = true;
                }
            }
            if (!hasLetter || !hasDigit)
            {
                throw new ValidationException("Password must have at least one letter and one digit.");
            }

            if (userRepository.UsernameExists(username))
            {
                throw new ConflictException("Username '" + username + "' is already taken.");
            }

            User user = new User();
            user.Username = username;
            user.PasswordSalt = PasswordHasher.CreateSalt();
            user.PasswordHash = PasswordHasher.HashPassword(request.Password, user.PasswordSalt);
            user.CreatedAt = DateTime.UtcNow;
            userRepository.Add(user);

            return ToResponse(user);
        }
    }
}

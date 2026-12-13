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
    }
}

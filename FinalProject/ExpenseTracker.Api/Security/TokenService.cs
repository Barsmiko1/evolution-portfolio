using System.Security.Claims;
using System.Text;
using ExpenseTracker.Api.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ExpenseTracker.Api.Security
{
    // Creates the JWT token that a user gets after login.
    public class TokenService
    {
        private readonly JwtSettings settings;

        public TokenService(JwtSettings settings)
        {
            this.settings = settings;
        }
    }
}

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

        // Makes a signed token for the user. The token says who the user is ("sub" = user id)
        // and when it stops working (Expires).
        public string CreateToken(User user, DateTime expiresAt)
        {
            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key));

            ClaimsIdentity identity = new ClaimsIdentity();
            identity.AddClaim(new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()));
            identity.AddClaim(new Claim(JwtRegisteredClaimNames.UniqueName, user.Username));

            SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor();
            descriptor.Subject = identity;
            descriptor.Issuer = settings.Issuer;
            descriptor.Audience = settings.Audience;
            descriptor.Expires = expiresAt;
            descriptor.SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            JsonWebTokenHandler handler = new JsonWebTokenHandler();
            return handler.CreateToken(descriptor);
        }
    }
}

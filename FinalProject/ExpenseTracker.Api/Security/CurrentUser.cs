using System.Security.Claims;
using ExpenseTracker.Api.Errors;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ExpenseTracker.Api.Security
{
    // Reads the id of the logged in user from the token claims.
    // The "sub" claim was written by TokenService.CreateToken.
    public static class CurrentUser
    {
        public static int GetId(ClaimsPrincipal user)
        {
            Claim? claim = user.FindFirst(JwtRegisteredClaimNames.Sub);
            int id;
            if (claim == null || !int.TryParse(claim.Value, out id))
            {
                throw new UnauthorizedException("The token does not contain a user id.");
            }
            return id;
        }
    }
}

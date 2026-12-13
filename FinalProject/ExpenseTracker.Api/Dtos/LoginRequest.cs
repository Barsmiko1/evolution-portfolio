using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Api.Dtos
{
    // Body of POST /api/auth/login.
    public class LoginRequest
    {
        [Required]
        public string Username { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";
    }
}

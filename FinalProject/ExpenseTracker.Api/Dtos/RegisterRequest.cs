using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Api.Dtos
{
    // Body of POST /api/auth/register.
    public class RegisterRequest
    {
        [Required]
        [StringLength(20, MinimumLength = 3)]
        public string Username { get; set; } = "";

        [Required]
        [StringLength(100, MinimumLength = 8)]
        public string Password { get; set; } = "";
    }
}

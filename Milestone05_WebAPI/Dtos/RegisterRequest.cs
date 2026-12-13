using System.ComponentModel.DataAnnotations;

namespace Milestone05_WebAPI.Dtos
{
    // The JSON body for POST /api/users/register.
    // The attributes are checked by ASP.NET Core before the controller runs.
    // If a rule is broken, [ApiController] answers 400 Bad Request automatically.
    public class RegisterRequest
    {
        [Required]
        [StringLength(20, MinimumLength = 3)]
        public string Username { get; set; } = "";

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = "";
    }
}

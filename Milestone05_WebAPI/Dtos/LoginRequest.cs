using System.ComponentModel.DataAnnotations;

namespace Milestone05_WebAPI.Dtos
{
    // The JSON body for POST /api/users/login.
    public class LoginRequest
    {
        [Required]
        public string Username { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";
    }
}

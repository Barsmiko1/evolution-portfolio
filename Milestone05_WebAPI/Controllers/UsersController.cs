using Microsoft.AspNetCore.Mvc;
using Milestone05_WebAPI.Dtos;
using Milestone05_WebAPI.Models;
using Milestone05_WebAPI.Services;

namespace Milestone05_WebAPI.Controllers
{
    // Endpoints for users: register, login and get one user.
    [Route("api/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserService userService;

        // ASP.NET Core gives us the UserService (dependency injection, see Program.cs).
        public UsersController(UserService userService)
        {
            this.userService = userService;
        }
    }
}

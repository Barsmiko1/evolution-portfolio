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

        // Turns a User into the DTO that is sent back (without the password hash).
        private static UserResponse ToResponse(User user)
        {
            UserResponse response = new UserResponse();
            response.Id = user.Id;
            response.Username = user.Username;
            return response;
        }

        // GET api/users/5 -> 200 OK with the user, or 404 Not Found.
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserResponse> GetUser(int id)
        {
            User? user = userService.FindById(id);
            if (user == null)
            {
                return NotFound();
            }
            return ToResponse(user);
        }

        // POST api/users/register -> 201 Created, 400 Bad Request (broken rule) or 409 Conflict (name taken).
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public ActionResult<UserResponse> Register(RegisterRequest request)
        {
            if (userService.IsUsernameTaken(request.Username))
            {
                return Conflict("Username '" + request.Username + "' is already taken.");
            }

            try
            {
                User user = userService.Register(request.Username, request.Password);
                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, ToResponse(user));
            }
            catch (ValidationException ex)
            {
                ModelState.AddModelError("User", ex.Message);
                return ValidationProblem(ModelState);
            }
        }

        // POST api/users/login -> 200 OK with the user, or 401 Unauthorized.
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<UserResponse> Login(LoginRequest request)
        {
            User? user = userService.Login(request.Username, request.Password);
            if (user == null)
            {
                return Unauthorized("Wrong username or password.");
            }
            return ToResponse(user);
        }
    }
}

using ExpenseTracker.Api.Dtos;
using ExpenseTracker.Api.Security;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers
{
    // Register, login and "who am I".
    // Controllers stay small: they only call a service and choose the status code.
    // Errors (400, 401, 404, 409) come from AppExceptionHandler.
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService authService;

        public AuthController(AuthService authService)
        {
            this.authService = authService;
        }

        // POST api/auth/register -> 201 Created, 400 Bad Request or 409 Conflict.
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public ActionResult<UserResponse> Register(RegisterRequest request)
        {
            UserResponse user = authService.Register(request);
            return CreatedAtAction(nameof(Me), null, user);
        }

        // POST api/auth/login -> 200 OK with a token, or 401 Unauthorized.
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<LoginResponse> Login(LoginRequest request)
        {
            return authService.Login(request);
        }

        // GET api/auth/me -> 200 OK with the logged in user, or 401 without a valid token.
        [Authorize]
        [HttpGet("me")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<UserResponse> Me()
        {
            int userId = CurrentUser.GetId(User);
            return authService.GetUser(userId);
        }
    }
}

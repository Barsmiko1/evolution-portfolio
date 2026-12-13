using Milestone03_LayeredConsole.Services;

namespace Milestone03_LayeredConsole.Presentation
{
    // The menu that is shown when nobody is logged in: register, login, exit.
    public class AuthMenu
    {
        private readonly UserService userService;

        public AuthMenu(UserService userService)
        {
            this.userService = userService;
        }
    }
}

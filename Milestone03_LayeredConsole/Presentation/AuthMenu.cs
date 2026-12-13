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

        // Shows the menu once. Returns false if the user wants to exit the program.
        public bool Show()
        {
            Console.WriteLine();
            Console.WriteLine("===== Expense Tracker =====");
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");
            string choice = (Console.ReadLine() ?? "0").Trim();

            switch (choice)
            {
                case "1": Register(); break;
                case "2": Login(); break;
                case "0": return false;
                default: Console.WriteLine("Unknown choice, try again."); break;
            }
            return true;
        }

        // Asks for a username and password and creates the user.
        private void Register()
        {
            string username = ConsoleInput.ReadText("New username: ");
            string password = ConsoleInput.ReadPassword("New password: ");
            try
            {
                userService.Register(username, password);
                Console.WriteLine("User created. You can log in now.");
            }
            catch (ValidationException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // Asks for a username and password and logs the user in.
        private void Login()
        {
            string username = ConsoleInput.ReadText("Username: ");
            string password = ConsoleInput.ReadPassword("Password: ");
            if (userService.Login(username, password))
            {
                Console.WriteLine("Welcome, " + username + "!");
            }
            else
            {
                Console.WriteLine("Wrong username or password.");
            }
        }
    }
}

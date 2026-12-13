namespace Milestone03_LayeredConsole.Models
{
    // A user of the program. The password itself is never saved, only its hash and salt.
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string PasswordSalt { get; set; } = "";
    }
}

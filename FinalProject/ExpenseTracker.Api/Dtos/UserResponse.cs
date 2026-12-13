namespace ExpenseTracker.Api.Dtos
{
    // What the API sends back about a user (never the password hash).
    public class UserResponse
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}

namespace ExpenseTracker.Api.Dtos
{
    // Answer of a successful login. The client sends the token in the header:
    // Authorization: Bearer <token>
    public class LoginResponse
    {
        public string Token { get; set; } = "";
        public DateTime ExpiresAt { get; set; }
        public UserResponse User { get; set; } = new UserResponse();
    }
}

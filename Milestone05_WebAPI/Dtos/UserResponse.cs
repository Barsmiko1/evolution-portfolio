namespace Milestone05_WebAPI.Dtos
{
    // What the API sends back about a user. The password hash and salt are never sent.
    public class UserResponse
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
    }
}

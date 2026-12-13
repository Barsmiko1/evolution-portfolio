namespace ExpenseTracker.Api.Security
{
    // The settings for the login tokens. They come from the "Jwt" section in appsettings.
    public class JwtSettings
    {
        public string Issuer { get; set; } = "";
        public string Audience { get; set; } = "";
        public string Key { get; set; } = "";
        public int ExpiresInMinutes { get; set; } = 60;
    }
}

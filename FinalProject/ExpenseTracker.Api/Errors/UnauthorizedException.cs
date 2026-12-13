namespace ExpenseTracker.Api.Errors
{
    // Thrown when the username or password is wrong. The API answers 401 Unauthorized.
    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(string message) : base(message)
        {
        }
    }
}

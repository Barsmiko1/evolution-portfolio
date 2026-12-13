namespace ExpenseTracker.Api.Errors
{
    // Thrown when a logged in user tries to use data of another user. The API answers 403 Forbidden.
    public class ForbiddenException : Exception
    {
        public ForbiddenException(string message) : base(message)
        {
        }
    }
}

namespace ExpenseTracker.Api.Errors
{
    // Thrown when something does not exist. The API answers 404 Not Found.
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message)
        {
        }
    }
}

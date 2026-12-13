namespace ExpenseTracker.Api.Errors
{
    // Thrown when the data breaks a business rule. The API answers 400 Bad Request.
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message)
        {
        }
    }
}

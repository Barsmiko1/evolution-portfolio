namespace ExpenseTracker.Api.Errors
{
    // Thrown when the data already exists, for example a taken username. The API answers 409 Conflict.
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message)
        {
        }
    }
}

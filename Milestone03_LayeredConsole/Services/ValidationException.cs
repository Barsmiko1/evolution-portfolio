namespace Milestone03_LayeredConsole.Services
{
    // Thrown by the services when the user typed data that breaks a rule.
    // The presentation layer catches it and shows the message.
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message)
        {
        }
    }
}

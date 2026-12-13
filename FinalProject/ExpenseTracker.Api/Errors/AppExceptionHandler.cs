using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Errors
{
    // Catches the exceptions from the services in one place and answers with the right
    // status code and a ProblemDetails body. So the controllers do not need try/catch.
    // (IExceptionHandler from the ASP.NET Core docs "Handle errors in ASP.NET Core".)
    public class AppExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService problemDetailsService;

        public AppExceptionHandler(IProblemDetailsService problemDetailsService)
        {
            this.problemDetailsService = problemDetailsService;
        }
    }
}

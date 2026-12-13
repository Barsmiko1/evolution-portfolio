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

        // Chooses the status code for an exception. 0 means "not our exception".
        private static int GetStatusCode(Exception exception)
        {
            if (exception is ValidationException)
            {
                return StatusCodes.Status400BadRequest;
            }
            if (exception is UnauthorizedException)
            {
                return StatusCodes.Status401Unauthorized;
            }
            if (exception is ForbiddenException)
            {
                return StatusCodes.Status403Forbidden;
            }
            if (exception is NotFoundException)
            {
                return StatusCodes.Status404NotFound;
            }
            if (exception is ConflictException)
            {
                return StatusCodes.Status409Conflict;
            }
            return 0;
        }

        // A short title for the status code.
        private static string ReasonTitle(int statusCode)
        {
            switch (statusCode)
            {
                case 400: return "Bad Request";
                case 401: return "Unauthorized";
                case 403: return "Forbidden";
                case 404: return "Not Found";
                case 409: return "Conflict";
                default: return "Error";
            }
        }

        // Called by ASP.NET Core when a request throws an exception.
        // Returns false for other exceptions, then ASP.NET Core answers 500 Internal Server Error.
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            int statusCode = GetStatusCode(exception);
            if (statusCode == 0)
            {
                return false;
            }

            httpContext.Response.StatusCode = statusCode;

            ProblemDetails problem = new ProblemDetails();
            problem.Status = statusCode;
            problem.Title = ReasonTitle(statusCode);
            problem.Detail = exception.Message;

            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problem,
                Exception = exception
            });
        }
    }
}

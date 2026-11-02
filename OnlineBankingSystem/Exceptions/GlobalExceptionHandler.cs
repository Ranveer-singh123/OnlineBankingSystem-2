using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace OnlineBankingSystem.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            // Log error
            _logger.LogError(
                exception,
                "An unexpected error occurred."
            );

            // Default response
            int statusCode = 500;

            string message =
                "Something went wrong. Please try again later.";

            // 404 - Not Found
            if (exception is NotFoundException)
            {
                statusCode = 404;
                message = exception.Message;
            }

            // 400 - Bad Request
            if (exception is BadRequestException)
            {
                statusCode = 400;
                message = exception.Message;
            }

            //409 -DbUpdateConcurrency
            if (exception is DbUpdateConcurrencyException)
            {
                statusCode = 409;
                message =
                    "This account was updated by another request. Please refresh and try again.";
            }

            // Http Response status
            httpContext.Response.StatusCode = statusCode;

            httpContext.Response.ContentType =
                "application/json";

            // Create response
            var response = new ErrorResponse
            {
                StatusCode = statusCode,
                Message = message,
                Details = null
            };

            // Send JSON response
            await httpContext.Response.WriteAsJsonAsync(
                response,
                cancellationToken
            );

            return true;
        }

    }
}

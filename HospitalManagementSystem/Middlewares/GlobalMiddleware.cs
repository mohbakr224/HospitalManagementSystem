using System.Net;
using HospitalManagementSystem.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Middlewares
{
    public class GlobalMiddleware
    {
        private readonly ILogger<GlobalMiddleware> _logger;
        private readonly RequestDelegate _requestDelegate;

        public GlobalMiddleware(
            ILogger<GlobalMiddleware> logger,
            RequestDelegate requestDelegate)
        {
            _logger = logger;
            _requestDelegate = requestDelegate;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _requestDelegate(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred");

                await HandleException(context, ex);
            }
        }

        private async Task HandleException(
            HttpContext context,
            Exception ex)
        {
            int statusCode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                ConflictException => StatusCodes.Status409Conflict,
                ValidationExceptions => StatusCodes.Status400BadRequest,
                UnauthorizedException => StatusCodes.Status401Unauthorized,
                _ => StatusCodes.Status500InternalServerError
            };

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            if (ex is ValidationExceptions validationException)
            {
                var problemDetails = new ValidationProblemDetails(
                    validationException.Errors)
                {
                    Type = $"https://httpstatuses.com/{statusCode}",
                    Title = "Bad Request",
                    Status = statusCode,
                    Detail = ex.Message,
                    Instance = context.Request.Path
                };

                await context.Response.WriteAsJsonAsync(problemDetails);
            }
            else
            {
                var problemDetails = new ProblemDetails
                {
                    Type = $"https://httpstatuses.com/{statusCode}",
                    Title = GetTitle(statusCode),
                    Status = statusCode,
                    Detail = statusCode == StatusCodes.Status500InternalServerError
                        ? "An unexpected error occurred."
                        : ex.Message,
                    Instance = context.Request.Path
                };

                await context.Response.WriteAsJsonAsync(problemDetails);
            }
        }

        private static string GetTitle(int statusCode)
        {
            return statusCode switch
            {
                400 => "Bad Request",
                401 => "Unauthorized",
                403 => "Forbidden",
                404 => "Not Found",
                409 => "Conflict",
                429 => "Too Many Requests",
                500 => "Internal Server Error",
                _ => "An error occurred"
            };
        }
    }
}
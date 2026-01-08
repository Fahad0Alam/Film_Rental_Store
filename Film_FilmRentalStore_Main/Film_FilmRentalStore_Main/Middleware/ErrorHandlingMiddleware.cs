using System.Text.Json;
using FluentValidation;

namespace Film_FilmRentalStore_Main.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)

        {

            _next = next;

            _logger = logger;

        }

        public async Task InvokeAsync(HttpContext context)

        {

            try

            {

                await _next(context);

            }

            catch (Exception ex)

            {

                _logger.LogError(ex, "Unhandled exception");

                await HandleExceptionAsync(context, ex);

            }

        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)

        {

            var statusCode = ex switch

            {

                ValidationException => StatusCodes.Status400BadRequest,

                UnauthorizedAccessException => StatusCodes.Status401Unauthorized,

                KeyNotFoundException => StatusCodes.Status404NotFound,

                _ => StatusCodes.Status500InternalServerError

            };

            var env = context.RequestServices.GetService<IHostEnvironment>();

            var showDetails = env?.IsDevelopment() ?? false;

            object payload = ex is ValidationException vEx

                ? new

                {

                    status = statusCode,

                    title = "One or more validation errors occurred.",

                    errors = vEx.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }),

                    traceId = context.TraceIdentifier

                }

                : new

                {

                    status = statusCode,

                    title = "An error occurred while processing your request.",

                    detail = showDetails ? ex.Message : "Please contact support with the provided traceId.",

                    traceId = context.TraceIdentifier

                };

            var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions

            {

                PropertyNamingPolicy = JsonNamingPolicy.CamelCase

            });

            context.Response.ContentType = "application/json";

            context.Response.StatusCode = statusCode;

            return context.Response.WriteAsync(json);

        }
    }
}

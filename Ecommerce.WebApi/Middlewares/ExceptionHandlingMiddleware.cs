using Ecommerce.Application.Common.Results.Concretes;
using FluentValidation;

namespace Ecommerce.WebApi.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException ex)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Response.ContentType = "application/json";

                var errors = ex.Errors.Select(e => new ValidationMessage() { Message=e.ErrorMessage,Name=e.PropertyName});

                await context.Response.WriteAsJsonAsync(new ErrorDataResult<IEnumerable<ValidationMessage>>(errors: errors, status: 400));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                context.Response.StatusCode = 500;
                await context.Response.WriteAsJsonAsync(new { Message = ex.Message });
            }
        }
    }
    public class ValidationMessage
    {
        public string? Name { get; set; }
        public string? Message { get; set; }
    }
}

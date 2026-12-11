using FluentValidation;
using HotelBooking.Domain.Exceptions;
using HotelBooking.WebApi.Models;

namespace HotelBooking.WebApi.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        if (context.Response.HasStarted)
        {
            _logger.LogError(ex, "Exception after response has started");
            return;
        }

        var response = new ErrorResponse { TraceId = context.TraceIdentifier };

        if (ex is ValidationException validationException)
        {
            response.StatusCode = StatusCodes.Status400BadRequest;
            response.Message = "Validation failed";
            response.Errors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
        }
        else if (ex is NotFoundException)
        {
            response.StatusCode = StatusCodes.Status404NotFound;
            response.Message = ex.Message;
        }
        else if (ex is BadRequestException)
        {
            response.StatusCode = StatusCodes.Status400BadRequest;
            response.Message = ex.Message;
        }
        else if (ex is ConflictException)
        {
            response.StatusCode = StatusCodes.Status409Conflict;
            response.Message = ex.Message;
        }
        else if (ex is UnauthorizedException)
        {
            response.StatusCode = StatusCodes.Status401Unauthorized;
            response.Message = ex.Message;
        }
        else if (ex is ForbiddenException)
        {
            response.StatusCode = StatusCodes.Status403Forbidden;
            response.Message = ex.Message;
        }
        else
        {
            _logger.LogError(ex, "Unhandled exception. TraceId: {TraceId}", context.TraceIdentifier);
            response.StatusCode = StatusCodes.Status500InternalServerError;
            response.Message = "Internal server error. Please try again later";
        }

        context.Response.StatusCode = response.StatusCode;
        await context.Response.WriteAsJsonAsync(response);
    }
}

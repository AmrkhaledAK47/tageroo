using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Text.Json;
using TagerAI.BLL.Exceptions;
using TagerAI.BLL.Services.Channels.Exceptions;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;

namespace TagerAI.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;
    private readonly JsonSerializerOptions _jsonOptions;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment,
        IOptions<JsonOptions> jsonOptions   )
    {
        _next = next;
        _logger = logger;
        _environment = environment;
        _jsonOptions = jsonOptions.Value.JsonSerializerOptions;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {

            var (statusCode, result) = BuildErrorResult(context, exception);

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Unhandled exception occurred.");
            }
            else
            {
                _logger.LogWarning(exception, "Handled request exception occurred.");
            }

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var json = JsonSerializer.Serialize(result, _jsonOptions);
            await context.Response.WriteAsync(json);
        }
    }
    
    private (int StatusCode, GeneralResult<bool> Result) BuildErrorResult(HttpContext context, Exception exception)
    {
        return exception switch
        {
            NotFoundException or ChannelNotFoundException => (
                StatusCodes.Status404NotFound,
                GeneralResult<bool>.Fail(new[] { Errors.NotFound(exception.Message, ErrorCodes.Resource.NotFound) })
            ),
            ConflictException => (
                StatusCodes.Status409Conflict,
                GeneralResult<bool>.Fail(new[] { Errors.Conflict(exception.Message, ErrorCodes.Resource.Conflict) })
            ),
            DomainValidationException => (
                StatusCodes.Status400BadRequest,
                GeneralResult<bool>.Fail(new[] { Errors.Validation(exception.Message, ErrorCodes.Domain.Invalid) })
            ),
            _ => (
                StatusCodes.Status500InternalServerError,
                GeneralResult<bool>.Fail(new[]
                {
                Errors.Failure(
                    _environment.IsDevelopment() ? exception.Message : "An unexpected error occurred.",
                    ErrorCodes.Server.Unexpected)
                })
            )
        };
    }
  
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}

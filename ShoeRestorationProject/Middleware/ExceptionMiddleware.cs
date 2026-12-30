using System;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using ShoeRestorationProject.Common.Exceptions;

namespace ShoeRestorationProject.Middleware;

public class GlobalExceptionHandlerMiddleware : IMiddleware
{
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
                throw;

            var (statusCode, title) = exception switch
            {
                NotFoundException =>
                    (StatusCodes.Status404NotFound, "Not Found"),

                BadRequestException =>
                    (StatusCodes.Status400BadRequest, "Bad Request"),

                UniqueObjectException =>
                    (StatusCodes.Status409Conflict, "Conflict"),

                AuthenticationException =>
                    (StatusCodes.Status401Unauthorized, "Unauthorized"),

                _ =>
                    (StatusCodes.Status500InternalServerError,
                     "Internal Server Error")
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Unhandled exception");
            }

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = statusCode == StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred."
                    : exception.Message
            };

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            await context.Response.WriteAsJsonAsync(
                problem,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: context.RequestAborted);
        }
    }
}

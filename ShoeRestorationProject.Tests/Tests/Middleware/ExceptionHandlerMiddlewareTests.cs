using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Middleware;

namespace ShoeRestorationProject.Tests.Tests.Middleware;

public class GlobalExceptionHandlerMiddlewareTests
{
    [Theory(DisplayName = "InvokeAsync - response code equals to error code with bunch of exceptions")]
    [Trait("Category", "GlobalExceptionHandlerMiddleware Tests")]
    [InlineData(StatusCodes.Status404NotFound)]
    [InlineData(StatusCodes.Status400BadRequest)]
    [InlineData(StatusCodes.Status401Unauthorized)]
    public async Task InvokeAsync_Exception_ProperType(int expectedStatusCode)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        var exception = expectedStatusCode switch
        {
            StatusCodes.Status404NotFound => new NotFoundException(),
            StatusCodes.Status400BadRequest => new BadRequestException(),
            StatusCodes.Status401Unauthorized => new AuthenticationException(),
            _ => new Exception()
        };

        var middleware = new GlobalExceptionHandlerMiddleware(
            NullLogger<GlobalExceptionHandlerMiddleware>.Instance
        );

        await middleware.InvokeAsync(context, _ => throw exception);

        Assert.Equal(expectedStatusCode, context.Response.StatusCode);
    }
}

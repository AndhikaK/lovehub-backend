using System;
using System.Threading;
using System.Threading.Tasks;
using lovehub_backend.Common.Exceptions;
using lovehub_backend.Common.Response;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        _logger.LogError(exception, "An exception occurred.");

        var definition = exception switch
        {
            NotFoundException => ApiResponseCodes.ClientError.NotFound,
            UnauthorizedException => ApiResponseCodes.ClientError.Unauthorized,
            ForbiddenException => ApiResponseCodes.ClientError.Forbidden,
            _ => ApiResponseCodes.ServerError.InternalServerError,
        };

        context.Response.StatusCode = definition.HttpStatusCode;

        await context.Response.WriteAsJsonAsync(
            ApiResponse<object>.Create(definition),
            cancellationToken
        );

        return true;
    }
}

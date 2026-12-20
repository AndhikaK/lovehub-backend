using Microsoft.AspNetCore.Http;

namespace lovehub_backend.Common.Exceptions;

public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message)
        : base(message, StatusCodes.Status401Unauthorized) { }
}

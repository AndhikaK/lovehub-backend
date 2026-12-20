using Microsoft.AspNetCore.Http;

namespace lovehub_backend.Common.Exceptions;

public class ForbiddenException : AppException
{
    public ForbiddenException(string message)
        : base(message, StatusCodes.Status500InternalServerError) { }
}

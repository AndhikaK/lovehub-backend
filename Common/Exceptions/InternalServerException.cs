using Microsoft.AspNetCore.Http;

namespace lovehub_backend.Common.Exceptions;

public class InternalServerException : AppException
{
    public InternalServerException(string message)
        : base(message, StatusCodes.Status500InternalServerError) { }
}

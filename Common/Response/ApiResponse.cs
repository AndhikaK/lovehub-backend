using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace lovehub_backend.Common.Response;

public record ResponseDefinition(int HttpStatusCode, string Code, string Message);

public interface IApiResponse
{
    string ResponseCode { get; }
    string ResponseMessage { get; }
    string Language { get; }
    DateTimeOffset Timestamp { get; }
}

public static class ApiResponseCodes
{
    public static class Success
    {
        public static readonly ResponseDefinition Successful = new(
            StatusCodes.Status200OK,
            "2000000",
            "Successful"
        );

        public static readonly ResponseDefinition Created = new(
            StatusCodes.Status201Created,
            "2000001",
            "Created successfully"
        );
    }

    public static class ClientError
    {
        public static readonly ResponseDefinition BadRequest = new(
            StatusCodes.Status400BadRequest,
            "4000000",
            "Bad request"
        );

        public static readonly ResponseDefinition Unauthorized = new(
            StatusCodes.Status401Unauthorized,
            "4000001",
            "Unauthorized"
        );

        public static readonly ResponseDefinition Forbidden = new(
            StatusCodes.Status403Forbidden,
            "4000002",
            "Access forbidden"
        );

        public static readonly ResponseDefinition NotFound = new(
            StatusCodes.Status404NotFound,
            "4000003",
            "Resource not found"
        );
    }

    public static class ServerError
    {
        public static readonly ResponseDefinition InternalServerError = new(
            StatusCodes.Status500InternalServerError,
            "5000000",
            "Internal server error"
        );
    }
}

public class ApiResponse<T> : IApiResponse
{
    public string ResponseCode { get; init; } = string.Empty;
    public string ResponseMessage { get; init; } = string.Empty;
    public string Language { get; init; } = "EN";
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;
    public T? Data { get; init; }

    public static ApiResponse<T> Create(ResponseDefinition definition, T? data = default)
    {
        return new ApiResponse<T>
        {
            ResponseCode = definition.Code,
            ResponseMessage = definition.Message,
            Data = data,
        };
    }
}

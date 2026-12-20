using System;

namespace lovehub_backend.Common;

public class ApiResponse<T>
{
    public bool success { get; set; }
    public string message { get; set; } = string.Empty;
    public string timestamp { get; set; } = DateTimeOffset.UtcNow.ToString("O");
    public T? data { get; set; }

    public static ApiResponse<T> Ok()
    {
        return new ApiResponse<T> { success = true, data = default };
    }

    public static ApiResponse<T> Ok(T? data, string message = "")
    {
        return new ApiResponse<T>
        {
            success = true,
            data = data,
            message = message,
        };
    }

    public static ApiResponse<T> Fail(string message)
    {
        return new ApiResponse<T> { success = false, message = message };
    }
}

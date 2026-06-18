namespace Interprocess.PatientManagement.Api.Models;

public record ApiResponse<T>(bool Success, T? Data, string? Message, IEnumerable<string>? Errors = null)
{
    public static ApiResponse<T> Ok(T data) => new(true, data, null);
    public static ApiResponse<T> Fail(string message, IEnumerable<string>? errors = null) => new(false, default, message, errors);
}

public record ApiResponse(bool Success, string? Message, IEnumerable<string>? Errors = null)
{
    public static ApiResponse Ok(string? message = null) => new(true, message);
    public static ApiResponse Fail(string message, IEnumerable<string>? errors = null) => new(false, message, errors);
}

using System.Text.Json;
using Application.Interfaces.RpcClients;

namespace Application.Core.ApiResponse;

public class ApiResponse<T>
{
    public bool IsSuccess { get; set; }

    public T Value { get; set; } = default!;

    public string Error { get; set; } = default!;

    public int StatusCode { get; set; }

    public string? ErrorCode { get; set; }

    public JsonElement? Args { get; set; }

    public IReadOnlyList<FieldError>? FieldErrors { get; set; }

    public static ApiResponse<T> Success(T value, int statusCode = 200)
    {
        return new ApiResponse<T>
        { IsSuccess = true, Value = value, StatusCode = statusCode };
    }

    public static ApiResponse<T> Failure(ApiError error, int statusCode = 400)
    {
        return new ApiResponse<T>
        {
            IsSuccess = false,
            Error = error.Text,
            StatusCode = statusCode,
            ErrorCode = error.Code,
            Args = error.Args,
            FieldErrors = error.FieldErrors
        };
    }

    // A service's refusal as it came. fallback: for an answer without a word of its own.
    public static ApiResponse<T> From<TData>(RpcResult<TData> result, ApiError? fallback = null, int? statusCode = null)
        => Failure(result.Error ?? fallback ?? Errors.Unexpected.Saying("Unknown error"), statusCode ?? result.StatusCode);
}

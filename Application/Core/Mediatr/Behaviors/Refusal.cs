using Application.Core.ApiResponse;

namespace Application.Core.Mediatr.Behaviors;

// A failure in the request's own ApiResponse<T> (a cast from ApiResponse<object> fits only a request that answers with exactly
// that). Null: the request answers with something else.
internal static class Refusal<TResponse>
{
    public static readonly Func<ApiError, int, TResponse>? Of = typeof(TResponse) is { IsGenericType: true } type
        && type.GetGenericTypeDefinition() == typeof(ApiResponse<>)
        ? type.GetMethod(nameof(ApiResponse<object>.Failure))!.CreateDelegate<Func<ApiError, int, TResponse>>()
        : null;
}

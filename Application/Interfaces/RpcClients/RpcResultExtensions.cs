using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;

public static class RpcResultExtensions
{
    public static ApiResponse<TOut> ToApiResponse<TIn, TOut>(
        this RpcResult<TIn> result,
        Func<TIn, TOut> mapper,
        ApiError? defaultError = null)
    {
        var noAnswer = defaultError?.Code is null ? Errors.Unexpected.Saying(defaultError?.Text ?? "Unknown error") : defaultError;
        if (!result.IsSuccess || result.Data is null)
            return ApiResponse<TOut>.From(result, noAnswer);

        var mapped = mapper(result.Data);
        return mapped is null
            ? ApiResponse<TOut>.Failure(noAnswer, 500)
            : ApiResponse<TOut>.Success(mapped);
    }
}
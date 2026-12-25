using Application.Core.ApiResponse;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Core.Mediatr.Behaviors;

public class ExceptionHandlingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<ExceptionHandlingBehavior<TRequest, TResponse>> _logger;

    public ExceptionHandlingBehavior(ILogger<ExceptionHandlingBehavior<TRequest, TResponse>> logger)
        => _logger = logger;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next(cancellationToken);
        }
        // A client that went away is no failure, and nobody reads the answer.
        catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Unhandled exception for {RequestType}", typeof(TRequest).Name);

            // Rethrown, it would reach the browser with its stack (the developer exception page).
            if (Refusal<TResponse>.Of is { } refuse)
                return refuse(Errors.Unexpected, 500);

            throw;
        }
    }
}
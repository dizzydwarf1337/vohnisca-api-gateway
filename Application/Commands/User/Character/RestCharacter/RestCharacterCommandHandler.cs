using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using FluentValidation;
using MediatR;

namespace Application.Commands.User.Character.RestCharacter;

public class RestCharacterCommandHandler(ICharacterRpcClient client, IValidator<RestCharacterCommand> validator)
    : IRequestHandler<RestCharacterCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(RestCharacterCommand request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.IdempotencyKey, out var operationId) || operationId == Guid.Empty)
            return ApiResponse<bool>.Failure("Rest requires a UUID Idempotency-Key", 422);

        // ValidationBehavior currently falls through for ApiResponse<bool>.
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ApiResponse<bool>.Failure(validation.ToString(), 400);

        var result = await client.RestCharacter(request, operationId, request.Token!);
        return result.ToApiResponse(x => x, "Error resting character");
    }
}

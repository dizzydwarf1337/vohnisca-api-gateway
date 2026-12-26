using Application.Core.ApiResponse;
using Application.Core.Validation;
using Application.Interfaces.RpcClients;
using FluentValidation;
using MediatR;

namespace Application.Commands.User.Character.RestCharacter;

public class RestCharacterCommandHandler(ICharacterRpcClient client, IValidator<RestCharacterCommand> validator, ICampaignRpcClient? campaigns = null)
    : IRequestHandler<RestCharacterCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(RestCharacterCommand request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.IdempotencyKey, out var operationId) || operationId == Guid.Empty)
            return ApiResponse<bool>.Failure(Errors.RepeatKey.Saying("Rest requires a UUID Idempotency-Key"), 422);

        // ValidationBehavior currently falls through for ApiResponse<bool>.
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ApiResponse<bool>.Failure(ValidationErrors.Of(validation.Errors, validation.ToString()), 400);

        request.VerifiedMasterCampaignId = null;
        if (request.CampaignId is { } campaign && request.UserId is { } user && campaigns is not null)
        {
            var members = await campaigns.ListMembers(campaign, request.Token!);
            if (members.IsSuccess && members.Data?.Members.Any(m => m.Role == "master" &&
                Guid.TryParse(m.UserId, out var member) && member == user) == true)
                request.VerifiedMasterCampaignId = campaign;
        }
        var result = await client.RestCharacter(request, operationId, request.Token!);
        return result.ToApiResponse(x => x, "Error resting character");
    }
}

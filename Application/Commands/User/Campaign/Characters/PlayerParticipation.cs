using Application.Commands.User.Campaign.Shop;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Characters;

public class SetPlayerParticipationCommand : UserRequest<bool>
{
    public Guid CampaignId { get; init; }
    public bool IsPlayer { get; init; }
}

public class JoinCampaignCommand : UserRequest<CharacterCampaignMembership>
{
    public Guid CampaignId { get; init; }
    public Guid CharacterId { get; init; }
    public Guid OperationId { get; init; }
    public int ExpectedEpoch { get; init; }
}

public class PlayerParticipationHandlers(ICampaignRpcClient campaigns, ICharacterRpcClient characters) :
    IRequestHandler<SetPlayerParticipationCommand, ApiResponse<bool>>,
    IRequestHandler<JoinCampaignCommand, ApiResponse<CharacterCampaignMembership>>
{
    public async Task<ApiResponse<bool>> Handle(SetPlayerParticipationCommand request, CancellationToken ct)
        => (await campaigns.SetPlayerParticipation(request.CampaignId, request.IsPlayer, request.Token))
            .ToApiResponse(_ => true, "Could not update player participation");

    public async Task<ApiResponse<CharacterCampaignMembership>> Handle(JoinCampaignCommand request, CancellationToken ct)
    {
        // Campaign resolves the actor from the authenticated token. Never trust a client-supplied user id.
        var participation = await campaigns.RequirePlayerParticipation(request.CampaignId, request.Token);
        if (!participation.IsSuccess)
            return ApiResponse<CharacterCampaignMembership>.Failure(
                participation.Error ?? "Join this campaign as a player first", participation.StatusCode);

        if (participation.Data?.IsSuccess != true)
            return ApiResponse<CharacterCampaignMembership>.Failure("Player participation required", 403);

        var own = await ShopCharacterGuard.Own(characters, request.CharacterId, request.Token);
        if (!own.IsSuccess || own.Data is null)
            return ApiResponse<CharacterCampaignMembership>.Failure(own.Error ?? "Character unavailable", own.StatusCode);

        return (await characters.RequestCharacterCampaignMembership(request.CharacterId, request.CampaignId,
            request.OperationId, request.ExpectedEpoch, request.Token))
            .ToApiResponse(link => link, "Could not request campaign membership");
    }
}

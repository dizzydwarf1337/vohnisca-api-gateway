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

// Whether the master may put the player's character on the table without them: the campaign service lets only its player say so.
public class SetMasterMayPlayCommand : UserRequest<CampaignCharacterData>
{
    public Guid CampaignId { get; init; }
    public Guid CharacterId { get; init; }
    public bool Allowed { get; init; }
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
    IRequestHandler<SetMasterMayPlayCommand, ApiResponse<CampaignCharacterData>>,
    IRequestHandler<JoinCampaignCommand, ApiResponse<CharacterCampaignMembership>>
{
    public async Task<ApiResponse<bool>> Handle(SetPlayerParticipationCommand request, CancellationToken ct)
        => (await campaigns.SetPlayerParticipation(request.CampaignId, request.IsPlayer, request.Token))
            .ToApiResponse(_ => true, "Could not update player participation");

    public async Task<ApiResponse<CampaignCharacterData>> Handle(SetMasterMayPlayCommand request, CancellationToken ct)
        => (await campaigns.SetMasterMayPlay(request.CampaignId, request.CharacterId, request.Allowed, request.Token))
            .ToApiResponse(x => x.Character, "Could not update whether the master may play the character");

    public async Task<ApiResponse<CharacterCampaignMembership>> Handle(JoinCampaignCommand request, CancellationToken ct)
    {
        // Campaign resolves the actor from the authenticated token. Never trust a client-supplied user id.
        var participation = await campaigns.RequirePlayerParticipation(request.CampaignId, request.Token);
        if (!participation.IsSuccess)
            return ApiResponse<CharacterCampaignMembership>.From(participation,
                Errors.PlayerRequired.Saying("Join this campaign as a player first"));

        if (participation.Data?.IsSuccess != true)
            return ApiResponse<CharacterCampaignMembership>.Failure(Errors.PlayerRequired, 403);

        var own = await ShopCharacterGuard.Own(characters, request.CharacterId, request.Token);
        if (!own.IsSuccess || own.Data is null)
            return ApiResponse<CharacterCampaignMembership>.From(own, Errors.ServiceUnavailable.Saying("Character unavailable"));

        return (await characters.RequestCharacterCampaignMembership(request.CharacterId, request.CampaignId,
            request.OperationId, request.ExpectedEpoch, request.Token))
            .ToApiResponse(link => link, "Could not request campaign membership");
    }
}

using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Stash.RequestItemTake;

public class RequestItemTakeCommandHandler : IRequestHandler<RequestItemTakeCommand, ApiResponse<ItemRequestData>>
{
    // The character service names the viewer's relation to a character with these words (ViewerAccess,
    // camelCase on the wire): only the owner may take something for it.
    private const string OwnerAccess = "owner";

    private readonly ICampaignRpcClient _campaignRpcClient;
    private readonly ICharacterRpcClient _characterRpcClient;

    public RequestItemTakeCommandHandler(ICampaignRpcClient campaignRpcClient, ICharacterRpcClient characterRpcClient)
    {
        _campaignRpcClient = campaignRpcClient;
        _characterRpcClient = characterRpcClient;
    }

    public async Task<ApiResponse<ItemRequestData>> Handle(RequestItemTakeCommand request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.IdempotencyKey, out _))
            return ApiResponse<ItemRequestData>.Failure(Errors.RepeatKey, 422);
        if (request.CardId == Guid.Empty || request.CharacterId == Guid.Empty)
            return ApiResponse<ItemRequestData>.Failure(Errors.StashItemAndCharacter, 400);
        var replay = await _campaignRpcClient.FindItemTake(request.CardId, request.CharacterId, request.IdempotencyKey!, request.Token, request.Quantity);
        if (!replay.IsSuccess) return ApiResponse<ItemRequestData>.From(replay);
        if (replay.Data?.ItemRequest is { } previous) return ApiResponse<ItemRequestData>.Success(previous);
        var character = await _characterRpcClient.GetCharacterById(request.CharacterId, request.Token);
        if (!character.IsSuccess || character.Data is null)
            return ApiResponse<ItemRequestData>.From(character, Errors.CharacterNotFound, 404);

        if (!string.Equals(character.Data.Access, OwnerAccess, StringComparison.OrdinalIgnoreCase))
            return ApiResponse<ItemRequestData>.Failure(Errors.CharacterNotYours, 403);

        var result = await _campaignRpcClient.RequestItemTake(request.CardId, request.CharacterId, request.IdempotencyKey!, request.Token, request.Quantity, request.Note);
        return result.ToApiResponse(x => x.ItemRequest, "Error requesting item take");
    }
}
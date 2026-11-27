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
            return ApiResponse<ItemRequestData>.Failure("Idempotency-Key must be a UUID. Refresh the form before starting an operation; retry an uncertain operation with its original key.", 422);
        if (request.CardId == Guid.Empty || request.CharacterId == Guid.Empty)
            return ApiResponse<ItemRequestData>.Failure("Choose an item and a character", 400);
        var replay = await _campaignRpcClient.FindItemTake(request.CardId, request.CharacterId, request.IdempotencyKey!, request.Token);
        if (!replay.IsSuccess) return ApiResponse<ItemRequestData>.Failure(replay.Error ?? "Could not check the original operation", replay.StatusCode);
        if (replay.Data?.ItemRequest is { } previous) return ApiResponse<ItemRequestData>.Success(previous);
        var character = await _characterRpcClient.GetCharacterById(request.CharacterId, request.Token);
        if (!character.IsSuccess || character.Data is null)
            return ApiResponse<ItemRequestData>.Failure(character.Error ?? "Character not found", 404);

        if (!string.Equals(character.Data.Access, OwnerAccess, StringComparison.OrdinalIgnoreCase))
            return ApiResponse<ItemRequestData>.Failure("The character belongs to another user", 403);

        var result = await _campaignRpcClient.RequestItemTake(request.CardId, request.CharacterId, request.IdempotencyKey!, request.Token);
        return result.ToApiResponse(x => x.ItemRequest, "Error requesting item take");
    }
}
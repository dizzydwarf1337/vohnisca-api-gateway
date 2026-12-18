using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Card.ReturnItemCardToStash;

public class ReturnItemCardToStashCommandHandler : IRequestHandler<ReturnItemCardToStashCommand, ApiResponse<StashDepositData>>
{
    // The character service's word for the viewer who owns a character (ViewerAccess, camelCase).
    private const string OwnerAccess = "owner";

    private readonly ICampaignRpcClient _campaign;
    private readonly ICharacterRpcClient _characters;

    public ReturnItemCardToStashCommandHandler(ICampaignRpcClient campaign, ICharacterRpcClient characters)
    {
        _campaign = campaign;
        _characters = characters;
    }

    public async Task<ApiResponse<StashDepositData>> Handle(ReturnItemCardToStashCommand request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.IdempotencyKey, out _))
            return ApiResponse<StashDepositData>.Failure("Idempotency-Key must be a UUID. Retry an uncertain return with its original key.", 422);
        var replay = await _campaign.FindItemReturn(request.CardId, request.IdempotencyKey!, request.Token);
        if (!replay.IsSuccess) return ApiResponse<StashDepositData>.Failure(replay.Error ?? "Could not check the original return", replay.StatusCode);
        if (replay.Data?.StashDeposit is { } previous) return ApiResponse<StashDepositData>.Success(previous);
        var card = await _campaign.GetCampaignCard(request.CardId, request.Token!);
        if (!card.IsSuccess || card.Data is null)
            return ApiResponse<StashDepositData>.Failure(card.Error ?? "Card not found", 404);
        var holder = card.Data.Card.Meta is { } meta && meta.TryGetProperty("holderId", out var h) && Guid.TryParse(h.GetString(), out var id) ? id : (Guid?)null;
        if (holder is null)
            return ApiResponse<StashDepositData>.Failure("The item is not held by a character", 422);

        if (!await MayReturn(holder.Value, card.Data.Card.CampaignId, request))
            return ApiResponse<StashDepositData>.Failure("Only the holder's player or a master who may hand out items returns it", 403);

        var result = await _campaign.ReturnItemToStash(request.CardId, request.IdempotencyKey!, request.Token!);
        return result.ToApiResponse(x => x.StashDeposit!, "Error returning the item to the stash");
    }

    // The holder's player, or a master whose set has economy.grant (stage 09) — the campaign service's word.
    private async Task<bool> MayReturn(Guid holder, string campaignId, ReturnItemCardToStashCommand request)
    {
        var character = await _characters.GetCharacterById(holder, request.Token!);
        if (character.IsSuccess && string.Equals(character.Data?.Access, OwnerAccess, StringComparison.OrdinalIgnoreCase))
            return true;
        if (!Guid.TryParse(campaignId, out var campaign)) return false;
        var mine = await _campaign.GetMyPermissions(new PlanCall(campaign), request.Token!);
        return mine.IsSuccess && mine.Data.TryGetProperty("permissions", out var keys)
            && keys.EnumerateArray().Any(k => k.GetString() == "economy.grant");
    }
}

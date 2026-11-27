using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Stash.SubmitDeposit;

public class SubmitDepositCommandHandler(ICampaignRpcClient campaigns, ICharacterRpcClient characters)
    : IRequestHandler<SubmitDepositCommand, ApiResponse<StashDepositData>>
{
    public async Task<ApiResponse<StashDepositData>> Handle(SubmitDepositCommand request, CancellationToken ct)
    {
        if (!Guid.TryParse(request.IdempotencyKey, out _))
            return ApiResponse<StashDepositData>.Failure("Idempotency-Key must be a UUID. Refresh the form before starting an operation; retry an uncertain operation with its original key.", 422);
        if (request.StashId == Guid.Empty
            || request.CharacterId == Guid.Empty || request.ItemRefId == Guid.Empty || request.InstanceId == Guid.Empty
            || request.Quantity is < 1 or > 1000000)
            return ApiResponse<StashDepositData>.Failure("Choose an exact source item and a positive quantity", 400);
        var intent = new StashDepositIntent(request.CharacterId, request.ItemRefId, request.InstanceId, request.Quantity);
        var replay = await campaigns.FindStashDeposit(request.StashId, intent, request.IdempotencyKey!, request.Token);
        if (!replay.IsSuccess)
            return ApiResponse<StashDepositData>.Failure(replay.Error ?? "Could not check the original deposit", replay.StatusCode);
        if (replay.Data?.StashDeposit is { } old) return ApiResponse<StashDepositData>.Success(old);
        var character = await characters.GetCharacterById(request.CharacterId, request.Token);
        if (!character.IsSuccess || character.Data is null)
            return ApiResponse<StashDepositData>.Failure(character.Error ?? "Character unavailable", character.StatusCode);
        if (!string.Equals(character.Data.Access, "owner", StringComparison.OrdinalIgnoreCase))
            return ApiResponse<StashDepositData>.Failure("Only the character owner can submit a deposit", 403);
        var stash = await campaigns.GetStash(request.StashId, request.Token);
        if (!stash.IsSuccess || stash.Data is null)
            return ApiResponse<StashDepositData>.Failure(stash.Error ?? "Stash unavailable", stash.StatusCode);
        if (character.Data.Campaign?.CampaignId?.ToString() != stash.Data.Stash.CampaignId)
            return ApiResponse<StashDepositData>.Failure("The character must belong to this campaign", 403);
        var item = character.Data.Items.SingleOrDefault(i => request.InstanceId is { } instance
            ? i.InstanceId == instance : i.InstanceId is null && i.ItemId == request.ItemRefId);
        if (item is null || item.ItemId != request.ItemRefId || item.Unresolved || item.IsEquipped
            || item.Quantity < request.Quantity || (request.InstanceId is not null && request.Quantity != 1))
            return ApiResponse<StashDepositData>.Failure("Choose an available resolved, unequipped exact inventory item", 400);
        var result = await campaigns.SubmitStashDeposit(request.StashId, intent, request.IdempotencyKey!, request.Token);
        return result.ToApiResponse(x => x.StashDeposit!, "Could not submit the deposit");
    }
}

using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Stash.CheckDeposit;

public class CheckDepositQueryHandler(ICampaignRpcClient campaigns) : IRequestHandler<CheckDepositQuery, ApiResponse<StashDepositData?>>
{
    public async Task<ApiResponse<StashDepositData?>> Handle(CheckDepositQuery request, CancellationToken ct)
    {
        if (!Guid.TryParse(request.IdempotencyKey, out _) || request.StashId == Guid.Empty || request.CharacterId == Guid.Empty
            || request.ItemRefId == Guid.Empty || request.InstanceId == Guid.Empty || request.Quantity is < 1 or > 1000000)
            return ApiResponse<StashDepositData?>.Failure("A UUID Idempotency-Key and the original item intent are required to check this operation", 422);
        var result = await campaigns.FindStashDeposit(request.StashId,
            new StashDepositIntent(request.CharacterId, request.ItemRefId, request.InstanceId, request.Quantity), request.IdempotencyKey!, request.Token);
        return result.IsSuccess
            ? ApiResponse<StashDepositData?>.Success(result.Data?.StashDeposit)
            : ApiResponse<StashDepositData?>.Failure(result.Error ?? "Could not check the operation", result.StatusCode);
    }
}

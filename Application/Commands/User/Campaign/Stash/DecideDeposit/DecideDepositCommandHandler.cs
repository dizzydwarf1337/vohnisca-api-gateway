using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Stash.DecideDeposit;

public class DecideDepositCommandHandler(ICampaignRpcClient campaigns)
    : IRequestHandler<DecideDepositCommand, ApiResponse<StashDepositData>>
{
    public async Task<ApiResponse<StashDepositData>> Handle(DecideDepositCommand request, CancellationToken ct)
    {
        if (request.DepositId == Guid.Empty) return ApiResponse<StashDepositData>.Failure(Errors.Required.Saying("Deposit is required"), 400);
        var result = await campaigns.DecideStashDeposit(request.DepositId, request.Approve, request.Token, request.Reason);
        return result.ToApiResponse(x => x.StashDeposit!, "Could not decide the deposit");
    }
}

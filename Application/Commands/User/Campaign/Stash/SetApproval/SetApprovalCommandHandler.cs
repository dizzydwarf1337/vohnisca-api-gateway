using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Stash.SetApproval;

public class SetApprovalCommandHandler(ICampaignRpcClient campaigns) : IRequestHandler<SetApprovalCommand, ApiResponse<StashData>>
{
    public async Task<ApiResponse<StashData>> Handle(SetApprovalCommand request, CancellationToken ct)
    {
        if (request.StashId == Guid.Empty || request.RequireApproval is null)
            return ApiResponse<StashData>.Failure(Errors.Required.Saying("Choose whether master approval is required"), 400);
        var result = await campaigns.SetStashApproval(request.StashId, request.RequireApproval.Value, request.Token);
        return result.ToApiResponse(x => x.Stash, "Could not save stash approval");
    }
}

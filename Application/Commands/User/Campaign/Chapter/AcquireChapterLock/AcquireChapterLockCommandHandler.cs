using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Chapter.AcquireChapterLock;

public class AcquireChapterLockCommandHandler(ICampaignRpcClient campaign) : IRequestHandler<AcquireChapterLockCommand, ApiResponse<JsonElement?>>
{
    public async Task<ApiResponse<JsonElement?>> Handle(AcquireChapterLockCommand request, CancellationToken cancellationToken)
        => (await campaign.AcquireChapterLock(request.ChapterId, request.LockToken, request.TakeOver, request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in AcquireChapterLock");
}

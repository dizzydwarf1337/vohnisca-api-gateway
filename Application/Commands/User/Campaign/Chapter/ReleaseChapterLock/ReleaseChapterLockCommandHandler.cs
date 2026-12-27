using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Chapter.ReleaseChapterLock;

public class ReleaseChapterLockCommandHandler(ICampaignRpcClient campaign) : IRequestHandler<ReleaseChapterLockCommand, ApiResponse<JsonElement?>>
{
    public async Task<ApiResponse<JsonElement?>> Handle(ReleaseChapterLockCommand request, CancellationToken cancellationToken)
    {
        // Left out, it would go on as a token of zeros.
        if (request.LockToken == Guid.Empty) return ApiResponse<JsonElement?>.Failure(Errors.Required.Saying("Whose lock it is, its token says"), 400);
        return (await campaign.ReleaseChapterLock(request.ChapterId, request.LockToken, request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in ReleaseChapterLock");
    }
}

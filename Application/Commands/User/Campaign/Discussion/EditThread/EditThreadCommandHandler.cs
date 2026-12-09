using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Discussion.EditThread;

public class EditThreadCommandHandler(ICampaignRpcClient campaigns)
    : IRequestHandler<EditThreadCommand, ApiResponse<ThreadData>>
{
    public async Task<ApiResponse<ThreadData>> Handle(EditThreadCommand request, CancellationToken cancellationToken)
    {
        var result = await campaigns.EditThread(request.ThreadId, request.Title, request.Token);
        return result.ToApiResponse(x => x.Thread, "Error editing thread");
    }
}

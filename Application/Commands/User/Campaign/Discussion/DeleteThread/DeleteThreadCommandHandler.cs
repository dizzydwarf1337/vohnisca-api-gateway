using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Discussion.DeleteThread;

public class DeleteThreadCommandHandler(ICampaignRpcClient campaigns)
    : IRequestHandler<DeleteThreadCommand, ApiResponse<Unit>>
{
    public async Task<ApiResponse<Unit>> Handle(DeleteThreadCommand request, CancellationToken cancellationToken)
    {
        var result = await campaigns.DeleteThread(request.ThreadId, request.Token);
        return result.ToApiResponse(_ => Unit.Value, "Error deleting thread");
    }
}

using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Chapter.DeleteChapter;

public class DeleteChapterCommandHandler : IRequestHandler<DeleteChapterCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaignRpcClient;

    public DeleteChapterCommandHandler(ICampaignRpcClient campaignRpcClient)
        => _campaignRpcClient = campaignRpcClient;

    public async Task<ApiResponse<JsonElement?>> Handle(DeleteChapterCommand request, CancellationToken cancellationToken)
    {
        var result = await _campaignRpcClient.DeleteChapter(request.ChapterId, request.WithCards, request.Token);
        return result.ToApiResponse(r => (JsonElement?)r, "Error deleting chapter");
    }
}
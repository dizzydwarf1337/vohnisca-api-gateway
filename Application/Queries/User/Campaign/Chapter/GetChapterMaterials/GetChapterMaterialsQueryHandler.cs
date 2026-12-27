using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Chapter.GetChapterMaterials;

public class GetChapterMaterialsQueryHandler(ICampaignRpcClient campaign) : IRequestHandler<GetChapterMaterialsQuery, ApiResponse<JsonElement?>>
{
    public async Task<ApiResponse<JsonElement?>> Handle(GetChapterMaterialsQuery request, CancellationToken cancellationToken)
        => (await campaign.GetChapterMaterials(request.ChapterId, request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in GetChapterMaterials");
}

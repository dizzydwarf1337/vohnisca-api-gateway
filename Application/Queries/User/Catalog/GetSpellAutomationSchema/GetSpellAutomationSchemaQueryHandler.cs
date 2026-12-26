using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Catalog.GetSpellAutomationSchema;

public class GetSpellAutomationSchemaQueryHandler : IRequestHandler<GetSpellAutomationSchemaQuery, ApiResponse<JsonElement?>>
{
    private readonly IWorkshopRpcClient _client;
    public GetSpellAutomationSchemaQueryHandler(IWorkshopRpcClient client) => _client = client;

    public async Task<ApiResponse<JsonElement?>> Handle(GetSpellAutomationSchemaQuery request, CancellationToken cancellationToken)
    {
        var result = await _client.GetSpellAutomationSchema(request.Token!);
        return result.ToApiResponse(x => x, "Error getting the spell automation schema");
    }
}

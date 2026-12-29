using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Character.ListCharacterDrafts;

public class ListCharacterDraftsQueryHandler : IRequestHandler<ListCharacterDraftsQuery, ApiResponse<List<CharacterDraftRow>>>
{
    private readonly ICharacterRpcClient _client;
    public ListCharacterDraftsQueryHandler(ICharacterRpcClient client) => _client = client;

    public async Task<ApiResponse<List<CharacterDraftRow>>> Handle(ListCharacterDraftsQuery request, CancellationToken cancellationToken)
    {
        var result = await _client.ListCharacterDrafts(request.Token!);
        return result.ToApiResponse(x => x, "Error getting character drafts");
    }
}

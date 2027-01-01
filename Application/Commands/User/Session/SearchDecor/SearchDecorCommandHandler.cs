using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.SearchDecor;

public class SearchDecorCommandHandler : IRequestHandler<SearchDecorCommand, ApiResponse<CombatResultData>>
{
    private readonly ISessionRpcClient _client;
    public SearchDecorCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<CombatResultData>> Handle(SearchDecorCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.SearchDecor(request, request.Token!);
        return result.ToApiResponse(x => x, "Error searching the decoration");
    }
}

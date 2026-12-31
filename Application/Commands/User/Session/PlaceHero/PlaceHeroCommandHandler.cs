using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.PlaceHero;

public class PlaceHeroCommandHandler : IRequestHandler<PlaceHeroCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public PlaceHeroCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(PlaceHeroCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.PlaceHero(request, request.Token!);
        return result.ToApiResponse(x => x, "Error placing the hero");
    }
}

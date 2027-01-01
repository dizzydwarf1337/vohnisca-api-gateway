using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Character.Community;

// Heroes shown to the community, in the character service's own words both ways. IsKeyed: a repeat of the press must not do it twice, so
// the client's key goes with it; without one the press is its own.
public class CharacterCommunityRequest : UserRequest<JsonElement?>
{
    public required string Method { get; init; }
    public required Dictionary<string, object> Parameters { get; init; }
    public bool IsKeyed { get; init; }
}

public class CharacterCommunityRequestHandler(ICharacterRpcClient characters) : IRequestHandler<CharacterCommunityRequest, ApiResponse<JsonElement?>>
{
    public async Task<ApiResponse<JsonElement?>> Handle(CharacterCommunityRequest request, CancellationToken cancellationToken)
    {
        if (request.IsKeyed) request.Parameters["key"] = request.IdempotencyKey ?? Guid.NewGuid().ToString();
        return (await characters.Community(request.Method, request.Parameters, request.Token!)).ToApiResponse(said => (JsonElement?)said, $"Error in {request.Method}");
    }
}

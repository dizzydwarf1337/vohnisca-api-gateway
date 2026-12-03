using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Character.GetCharacterById;

// P-06: the character's progression log; who may read it — as its sheet — is decided by the character service.
public class GetCharacterProgressionQuery : UserRequest<CharacterProgressionData>
{
    public Guid Id { get; set; }
}

public class GetCharacterProgressionQueryHandler(ICharacterRpcClient client)
    : IRequestHandler<GetCharacterProgressionQuery, ApiResponse<CharacterProgressionData>>
{
    public async Task<ApiResponse<CharacterProgressionData>> Handle(GetCharacterProgressionQuery request, CancellationToken ct)
        => (await client.GetCharacterProgression(request.Id, request.Token!)).ToApiResponse(x => x, "Error getting the progression");
}

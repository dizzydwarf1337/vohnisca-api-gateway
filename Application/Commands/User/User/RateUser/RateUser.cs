using System.Text.Json.Serialization;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.User.RateUser;

public sealed record RatedUser(UserRating Rating);

// Role: what the one rated was, "gm" or "player". Value: 1, -1, or 0 to take the vote back.
public sealed class RateUser : UserRequest<RatedUser>
{
    [JsonIgnore] public Guid Id { get; set; }
    public string? Role { get; init; }
    [JsonRequired] public int Value { get; init; }
}

public sealed class RateUserHandler(IUserRpcClient users) : IRequestHandler<RateUser, ApiResponse<RatedUser>>
{
    public async Task<ApiResponse<RatedUser>> Handle(RateUser request, CancellationToken ct)
        => (await users.RateUser(request, request.Token!)).ToApiResponse(x => x);
}

using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.User.Stats;

public sealed record PlayedMonth(int Year, int Number, int Sessions, int Minutes);
public sealed record PlayedCampaign(Guid Id, string Title, int Sessions, int Minutes, DateTime LastPlayedAt);

// Campaigns: null when the user hides them.
public sealed record UserStats(
    int Sessions,
    int SessionsAsGm,
    int SessionsAsPlayer,
    int Minutes,
    int CampaignsPlayed,
    int CharactersPlayed,
    int DiceRolled,
    int Twenties,
    int Ones,
    int Fights,
    int Friends,
    DateTime? FirstPlayedAt,
    DateTime? LastPlayedAt,
    PlayedMonth[] Months,
    PlayedCampaign[]? Campaigns);

public sealed class GetUserStats : UserRequest<UserStats>
{
    public required Guid Id { get; init; }
}

public sealed class GetUserStatsHandler(IUserRpcClient users) : IRequestHandler<GetUserStats, ApiResponse<UserStats>>
{
    public async Task<ApiResponse<UserStats>> Handle(GetUserStats request, CancellationToken ct)
        => (await users.GetUserStats(request, request.Token!)).ToApiResponse(x => x);
}

using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.User.Blocks;

public sealed record BlockedUser(Guid Id, string UserName, string ProfilePicturePath, DateTime BlockedAt);

public sealed class GetBlockedUsers : UserRequest<BlockedUser[]>;

public sealed class BlockUser : UserRequest<bool>
{
    public required Guid Id { get; init; }
}

public sealed class UnblockUser : UserRequest<bool>
{
    public required Guid Id { get; init; }
}

public sealed class BlockHandlers(IUserRpcClient users) :
    IRequestHandler<GetBlockedUsers, ApiResponse<BlockedUser[]>>,
    IRequestHandler<BlockUser, ApiResponse<bool>>,
    IRequestHandler<UnblockUser, ApiResponse<bool>>
{
    public async Task<ApiResponse<BlockedUser[]>> Handle(GetBlockedUsers request, CancellationToken ct)
        => (await users.GetBlockedUsers(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(BlockUser request, CancellationToken ct)
        => (await users.BlockUser(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(UnblockUser request, CancellationToken ct)
        => (await users.UnblockUser(request, request.Token!)).ToApiResponse(x => x);
}

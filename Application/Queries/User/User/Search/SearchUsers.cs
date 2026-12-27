using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.User.Search;

public sealed record FoundUser(Guid Id, string UserName, string ProfilePicturePath, string Relation, bool CanRequest, Guid? RequestId);

public sealed class SearchUsers : UserRequest<FoundUser[]>
{
    public required string Search { get; init; }
}

public sealed class SearchUsersHandler(IUserRpcClient users) : IRequestHandler<SearchUsers, ApiResponse<FoundUser[]>>
{
    public async Task<ApiResponse<FoundUser[]>> Handle(SearchUsers request, CancellationToken ct)
        => (await users.SearchUsers(request, request.Token!)).ToApiResponse(x => x);
}

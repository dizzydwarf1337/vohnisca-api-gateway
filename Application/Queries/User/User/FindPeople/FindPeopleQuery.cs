using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.User.FindPeople;

public record PersonFound(Guid Id, string Name, string? PictureUrl);

// Whom to invite, by name. The names are the auth service's, a picture the user service's; nothing else of a person goes out.
public class FindPeopleQuery : UserRequest<List<PersonFound>>
{
    public required string Name { get; init; }
}

public class FindPeopleQueryHandler(IAuthRpcClient auth, IUserRpcClient users) : IRequestHandler<FindPeopleQuery, ApiResponse<List<PersonFound>>>
{
    public async Task<ApiResponse<List<PersonFound>>> Handle(FindPeopleQuery request, CancellationToken cancellationToken)
    {
        var found = await auth.FindPeople(request.Name, request.Token!);
        if (!found.IsSuccess) return ApiResponse<List<PersonFound>>.From(found);
        // Ten at most. Whoever blocked the caller is refused by the user service, and is shown without a picture.
        var pictures = await Task.WhenAll(found.Data!.People.Select(person => users.GetUser(person.Id, request.Token!)));
        return ApiResponse<List<PersonFound>>.Success(found.Data.People.Zip(pictures, (person, profile) => new PersonFound(person.Id, person.Name,
            profile.IsSuccess && profile.Data?.Data?.ProfilePicturePath is { Length: > 0 } picture ? picture : null)).ToList());
    }
}

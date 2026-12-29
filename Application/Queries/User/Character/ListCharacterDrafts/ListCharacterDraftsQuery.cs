using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Character.ListCharacterDrafts;

public class ListCharacterDraftsQuery : UserRequest<List<CharacterDraftRow>>
{
}

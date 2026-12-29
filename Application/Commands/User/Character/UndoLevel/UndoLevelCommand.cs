using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Character.UndoLevel;

public class UndoLevelCommand : UserRequest<bool>
{
    public Guid CharacterId { get; set; }
    // The level to undo, the character's last: sent again (a lost answer), it undoes no other.
    public int Level { get; set; }
}

public class UndoLevelCommandHandler(ICharacterRpcClient client) : IRequestHandler<UndoLevelCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(UndoLevelCommand request, CancellationToken cancellationToken)
        => (await client.UndoLevel(request, request.Token!)).ToApiResponse(x => x, "Error undoing the character's level");
}

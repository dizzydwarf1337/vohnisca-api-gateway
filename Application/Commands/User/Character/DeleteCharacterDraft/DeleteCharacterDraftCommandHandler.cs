using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Character.DeleteCharacterDraft;

public class DeleteCharacterDraftCommandHandler : IRequestHandler<DeleteCharacterDraftCommand, ApiResponse<bool>>
{
    private readonly ICharacterRpcClient _client;
    public DeleteCharacterDraftCommandHandler(ICharacterRpcClient client) => _client = client;

    public async Task<ApiResponse<bool>> Handle(DeleteCharacterDraftCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.DeleteCharacterDraft(request.DraftId, request.Token!);
        return result.ToApiResponse(x => x, "Error deleting character draft");
    }
}

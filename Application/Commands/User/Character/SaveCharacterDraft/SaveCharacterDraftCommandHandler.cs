using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Character.SaveCharacterDraft;

public class SaveCharacterDraftCommandHandler : IRequestHandler<SaveCharacterDraftCommand, ApiResponse<bool>>
{
    private readonly ICharacterRpcClient _client;
    public SaveCharacterDraftCommandHandler(ICharacterRpcClient client) => _client = client;

    public async Task<ApiResponse<bool>> Handle(SaveCharacterDraftCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.SaveCharacterDraft(request.DraftId, request.Data, request.Token!);
        return result.ToApiResponse(x => x, "Error saving character draft");
    }
}

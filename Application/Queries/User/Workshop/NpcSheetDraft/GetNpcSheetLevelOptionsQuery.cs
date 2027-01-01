using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Workshop.NpcSheetDraft;

// What the next level of a class asks of an NPC that is being made as a character.
public class GetNpcSheetLevelOptionsQuery : UserRequest<List<CreationChoiceRow>>
{
    public JsonElement Draft { get; set; }
    public Guid ClassId { get; set; }
    public Dictionary<string, List<string>> Choices { get; set; } = new();
    // As DraftNpcSheetQuery's.
    public Guid? NpcId { get; set; }
    public Guid? CardId { get; set; }
}

public class GetNpcSheetLevelOptionsQueryHandler(ICharacterRpcClient characters, IWorkshopRpcClient workshop) : IRequestHandler<GetNpcSheetLevelOptionsQuery, ApiResponse<List<CreationChoiceRow>>>
{
    public async Task<ApiResponse<List<CreationChoiceRow>>> Handle(GetNpcSheetLevelOptionsQuery request, CancellationToken cancellationToken)
    {
        var of = await workshop.NpcMadeOf(request.NpcId, request.CardId, request.Token!);
        return of.IsSuccess
            ? (await characters.GetNpcSheetLevelOptions(request, of.Data ?? [], request.Token!)).ToApiResponse(x => x, "Error getting level up options")
            : ApiResponse<List<CreationChoiceRow>>.From(of);
    }
}

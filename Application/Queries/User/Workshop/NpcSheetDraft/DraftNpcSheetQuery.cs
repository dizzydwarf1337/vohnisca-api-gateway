using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Workshop.NpcSheetDraft;

// An NPC made as a character: the character service builds it by the rules, the workshop tells its stat block in the form's own
// document and language. Nothing is saved.
public class DraftNpcSheetQuery : UserRequest<JsonElement?>
{
    public JsonElement Draft { get; set; }
    public string? Locale { get; set; }
}

public class DraftNpcSheetQueryHandler(ICharacterRpcClient characters, IWorkshopRpcClient workshop) : IRequestHandler<DraftNpcSheetQuery, ApiResponse<JsonElement?>>
{
    public async Task<ApiResponse<JsonElement?>> Handle(DraftNpcSheetQuery request, CancellationToken cancellationToken)
    {
        var made = await characters.GetNpcSheet(request.Draft, request.Token!);
        if (!made.IsSuccess) return ApiResponse<JsonElement?>.From(made);
        var body = JsonSerializer.SerializeToElement(new { statBlock = made.Data!.StatBlock, locale = request.Locale });
        return (await workshop.Builder("SettleNpcDraft", body, request.Token!)).ToApiResponse(x => (JsonElement?)x, "Workshop error");
    }
}

public sealed record NpcSheetData(JsonElement StatBlock);

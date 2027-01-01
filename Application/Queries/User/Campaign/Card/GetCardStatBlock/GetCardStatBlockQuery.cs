using System.Text.Json;
using System.Text.Json.Nodes;
using Application.Commands.User.Campaign.Card.SaveCardStatBlock;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Card.GetCardStatBlock;

public class GetCardStatBlockQuery : UserRequest<CardStatBlock>
{
    public Guid CardId { get; init; }
    public string? Locale { get; init; }
}

// StatBlock null: a draft, or a creature nobody has any more. Cards: how many cards have it. Simplified: the workshop doesn't show the
// creature, and this is what the campaign keeps of it, which has no automation to copy. Classes: the users' classes it has levels of, by name.
public record CardStatBlock(
    Guid CardId, Guid? NpcId, bool IsMine, string? CatalogKey, JsonElement? StatBlock, JsonElement? Computed, long? Revision, int Cards, bool Simplified,
    JsonElement? Classes = null);

public class GetCardStatBlockQueryHandler(ICampaignRpcClient campaign, IWorkshopRpcClient workshop)
    : IRequestHandler<GetCardStatBlockQuery, ApiResponse<CardStatBlock>>
{
    public async Task<ApiResponse<CardStatBlock>> Handle(GetCardStatBlockQuery request, CancellationToken cancellationToken)
    {
        var asked = await campaign.GetNpcCardSource(request.CardId, true, true, null, request.Token!);
        if (!asked.IsSuccess) return ApiResponse<CardStatBlock>.From(asked);
        var source = asked.Data!.Source;
        if (source.NpcId is not { } npcId) return Is(new(request.CardId, null, false, null, null, null, null, 0, false));

        var view = await workshop.Npc(npcId, request.Locale, request.Token!, request.CardId);
        if (view.Data is { } npc)
            return Is(new(request.CardId, npcId, npc.IsMine, npc.CatalogKey, npc.StatBlock, npc.Computed, npc.Revision, source.Cards, false, npc.Classes));
        if (!view.Is("npc.not-found")) return ApiResponse<CardStatBlock>.From(view);

        var (kept, computed) = source.StatBlock is { } block ? await Counted(block, request) : (null, null);
        return Is(new(request.CardId, npcId, false, null, kept, computed, source.Revision, source.Cards, true));
    }

    // The numbers of a creature that will be made anew. Its picture may be one only its own master may use: then it goes without.
    private async Task<(JsonElement? Kept, JsonElement? Computed)> Counted(JsonElement kept, GetCardStatBlockQuery request)
    {
        for (var pictured = true; ; pictured = false)
        {
            var said = await workshop.Builder("PreviewNpcStatBlock",
                JsonSerializer.SerializeToElement(new { statBlock = kept, locale = request.Locale }, JsonSerializerOptions.Web), request.Token!);
            if (!said.IsSuccess) return (kept, null);
            if (said.Data.TryGetProperty("computed", out var numbers) && numbers.ValueKind == JsonValueKind.Object) return (kept, numbers);
            if (!pictured || !said.Data.TryGetProperty("fieldErrors", out var errors) || errors.ValueKind != JsonValueKind.Array
                || errors.EnumerateArray().All(e => e.GetProperty("field").GetString() != "imagePath")) return (kept, null);
            var bare = JsonNode.Parse(kept.GetRawText())!;
            bare["imagePath"] = null;
            kept = JsonSerializer.SerializeToElement(bare);
        }
    }

    private static ApiResponse<CardStatBlock> Is(CardStatBlock found) => ApiResponse<CardStatBlock>.Success(found);
}

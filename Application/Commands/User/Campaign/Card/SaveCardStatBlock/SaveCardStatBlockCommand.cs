using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Card.SaveCardStatBlock;

public class SaveCardStatBlockCommand : UserRequest<SavedCardStatBlock>
{
    [JsonIgnore] public Guid CardId { get; set; }
    [JsonIgnore] public string? Locale { get; set; }
    public JsonElement StatBlock { get; set; }
    // The creature the form was opened with: null for a draft.
    public Guid? NpcId { get; set; }
    // "all": every card of this creature; "this": this card gets a creature of its own. Null: asked for when there are several.
    public string? Scope { get; set; }
    public long? ExpectedRevision { get; set; }
}

public record SavedCardStatBlock(CampaignCardData Card, Guid? NpcId, bool Copied, JsonElement? StatBlock, JsonElement? Computed, long? Revision);

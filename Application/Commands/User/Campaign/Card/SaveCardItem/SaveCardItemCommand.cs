using System.Text.Json.Serialization;
using Application.Commands.User.Workshop.UpdateItem;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Card.SaveCardItem;

public class SaveCardItemCommand : UserRequest<SavedCardItem>
{
    [JsonIgnore] public Guid CardId { get; set; }
    // The item the form was opened with: null for a draft.
    public Guid? ItemId { get; set; }
    // "all": every card of this item; "this": this card gets an item of its own. Null: asked for when there are several.
    public string? Scope { get; set; }
    public long? ExpectedRevision { get; set; }
    // The workshop's own form.
    public UpdateWorkshopItemCommand Item { get; set; } = null!;
}

public record SavedCardItem(CampaignCardData Card, Guid? ItemId, bool Copied, ItemDetail? Item);

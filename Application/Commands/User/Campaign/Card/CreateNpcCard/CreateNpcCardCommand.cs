using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Card.CreateNpcCard;

// An NPC card points at a workshop entry (refId): the entity lives in the workshop, the campaign keeps
// the card with what the players may know about it.
public class CreateNpcCardCommand : UserRequest<CampaignCardData>
{
    public Guid CampaignId { get; set; }
    public Guid? ChapterId { get; set; }
    // None: a draft, a name until SetCardSource gives it one.
    public Guid? RefId { get; set; }
    public string Title { get; set; }
    public string? Content { get; set; }
    public string? ContentFormat { get; set; }
    public Guid? ImageId { get; set; }
    public bool IsPublic { get; set; }
    // Only for the masters: who the creature is, what it wants and hides.
    public string? GmNote { get; set; }
}

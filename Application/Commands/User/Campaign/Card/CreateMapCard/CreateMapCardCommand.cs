using System.Text.Json;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Card.CreateMapCard;

// A world map card: of a world there is (WorldId), or of one made for it in the workshop first (NewWorld). The world's
// passport the campaign service keeps until the feed brings it is built here from the workshop's answer, never from the body.
public class CreateMapCardCommand : UserRequest<JsonElement?>
{
    public Guid CampaignId { get; set; }
    public Guid? WorldId { get; set; }
    public string? Title { get; set; }
    public JsonElement? NewWorld { get; set; }
}

using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Queries.User.Campaign.Studio.SearchCampaign;

public class SearchCampaignQuery : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    public string? Q { get; set; }
    // The language Q is written in.
    public string? Locale { get; set; }
    public int? Limit { get; set; }
    // The texts of the cards and the chapters too, not their titles alone.
    public bool? InTexts { get; set; }
}

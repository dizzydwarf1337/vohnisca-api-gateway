using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Queries.User.Campaign.Plan.ListPlans;

public class ListPlansQuery : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    public List<string>? Status { get; set; }
    public Guid? ChapterId { get; set; }
    public string? Search { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }
    public string? SortBy { get; set; }
    public string? SortDir { get; set; }
}

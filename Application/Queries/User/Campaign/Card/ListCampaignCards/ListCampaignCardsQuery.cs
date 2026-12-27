using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Queries.User.Campaign.Card.ListCampaignCards;

public class ListCampaignCardsQuery : UserRequest<object>
{
    public Guid CampaignId { get; set; }
    public string? Kind { get; set; }
    public Guid? ChapterId { get; set; }
    // True when the caller named no chapter at all: every card of the campaign, chapter cards included.
    public bool AllChapters { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    // Without it the answer is a bare list of all the cards, and the page is of no account.
    public bool Paged { get; set; }
    public string? Search { get; set; }
    // The language Search is written in.
    public string? Locale { get; set; }
    public string? Visibility { get; set; }
    public string[]? Roles { get; set; }
    public string[]? CreatureTypes { get; set; }
    public double[]? ChallengeRatings { get; set; }
    public string? ItemMode { get; set; }
    public Guid? ContainerId { get; set; }
    public bool FilterContainer { get; set; }
}

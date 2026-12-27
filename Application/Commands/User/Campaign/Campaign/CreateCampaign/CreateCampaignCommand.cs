using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Campaign.CreateCampaign;

public class CreateCampaignCommand : UserRequest<CampaignData>
{
    public string Title { get; set; }
    public string Description { get; set; }
    // The name of the party's common stash, in the author's language.
    public string? StashTitle { get; set; }
}
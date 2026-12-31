using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Campaign.CopyCampaign;

public class CopyCampaignCommand : UserRequest<CampaignData>
{
    public Guid CampaignId { get; init; }
}

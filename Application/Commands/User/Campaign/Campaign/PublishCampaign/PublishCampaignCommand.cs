using System.Text.Json;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Campaign.PublishCampaign;

public class PublishCampaignCommand : UserRequest<JsonElement?>
{
    public Guid CampaignId { get; init; }
}

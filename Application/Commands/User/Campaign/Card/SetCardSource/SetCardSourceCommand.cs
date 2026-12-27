using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Card.SetCardSource;

public class SetCardSourceCommand : UserRequest<CampaignCardData>
{
    [JsonIgnore] public Guid CardId { get; set; }
    public Guid RefId { get; set; }
}

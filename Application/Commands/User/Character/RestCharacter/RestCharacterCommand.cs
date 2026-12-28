using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Character.RestCharacter;

public class RestCharacterCommand : UserRequest<bool>
{
    [JsonIgnore] public Guid CharacterId { get; set; }
    [JsonRequired] public bool LongRest { get; set; }
    [JsonRequired] public long ExpectedVersion { get; set; }
    public Guid? CampaignId { get; set; }
    [JsonIgnore] public Guid? VerifiedMasterCampaignId { get; set; }
    public List<int>? HitDice { get; set; }
    // What it changes as the rest ends (GET characters/{id}/rest/swaps): Replaces for EntityId.
    public List<Swap>? Swaps { get; set; }

    public sealed record Swap(Guid SourceId, Guid Key, Guid EntityId, Guid Replaces);
}

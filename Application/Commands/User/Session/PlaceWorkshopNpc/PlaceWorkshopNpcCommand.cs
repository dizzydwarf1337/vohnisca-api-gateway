using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.PlaceWorkshopNpc;

// The GM puts a workshop NPC on the map, with its stat block (Team: its side, null: by its card's attitude to the party, else hostile).
public class PlaceWorkshopNpcCommand : UserRequest<SessionSceneData>
{
    public Guid SessionId { get; set; }
    public Guid NpcId { get; set; }
    // Null: where the scene starts, or as near it as there is room.
    public int? Col { get; set; }
    public int? Row { get; set; }
    public bool Hidden { get; set; }
    public string? Team { get; set; }
    // What the campaign's card calls it; null: the workshop's name.
    public string? Name { get; set; }
    // Up to 20 of the same, each with hit points and a number of its own.
    public int Count { get; set; } = 1;
    // The campaign's card it is placed from: the creature is the card's then, NpcId may be left out.
    public Guid? CardId { get; set; }
    public NpcFill? Fill { get; set; }
    // The card's own picture, which the gateway puts here itself; none: the creature's.
    public byte[]? Image { get; set; }
    public string? ImageContentType { get; set; }
    public string? LibraryImageUrl { get; set; }
}

// The numbers the stat block hasn't got. Save: into the stat block too, when it is the user's own.
public record NpcFill(int? MaxHitPoints = null, int? ArmorClass = null, bool Save = false);

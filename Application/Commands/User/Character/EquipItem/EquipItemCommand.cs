using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Character.EquipItem;

public class EquipItemCommand : UserRequest<bool>
{
    public Guid CharacterId { get; set; }
    public Guid ItemId { get; set; }
    // Null: the service finds where it goes, as at the table, and takes off what is in the way.
    public string? Slot { get; set; }
    // "main" or "off", for a weapon.
    public string? Hand { get; set; }
    public string? AccessorySlotName { get; set; }
}

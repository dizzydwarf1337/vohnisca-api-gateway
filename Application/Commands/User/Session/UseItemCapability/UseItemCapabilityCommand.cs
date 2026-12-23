using Application.Commands.User.Session.CastSpell;

namespace Application.Commands.User.Session.UseItemCapability;

// Stage 9: a character uses a capability of an item it carries (InventoryRow.features) as it uses a feature, aimed as a
// cast is (a wall a staff casts: both points; a scroll's option: Choice). InstanceId: the inventory row's itemId.
public class UseItemCapabilityCommand : CastInputCommand
{
    public Guid SessionId { get; set; }
    public Guid CharacterId { get; set; }
    public Guid InstanceId { get; set; }
    public Guid CapabilityId { get; set; }
    // As a Bonus Action, where a feature lets it (Fast Hands); null: only once the action is spent.
    public bool? AsBonusAction { get; set; }
}

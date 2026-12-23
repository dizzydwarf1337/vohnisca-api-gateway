
namespace Application.Commands.User.Session.CastSpell;

// A character casts a spell at tokens on the map; the dice roll on the server and the
// log tells what happened.
public class CastSpellCommand : CastInputCommand
{
    public Guid SessionId { get; set; }
    public Guid CharacterId { get; set; }
    public Guid SpellId { get; set; }
    // For a leveled spell (none for a ritual or a free cast).
    public int? SlotLevel { get; set; }
    public bool AsRitual { get; set; }
    // The grant it's cast from when two or more give the spell (two Magic Initiate takes): its
    // ability and free uses are that grant's own.
    public string? Source { get; set; }
    // Contract 15: the character's CastModifiers applied (Ids).
    public List<Guid>? CastModifiers { get; set; }
    // What it is cast into instead of taking effect (SceneTokenData.Stores: Ring of Spell Storing).
    public Guid? StoreIn { get; set; }
}

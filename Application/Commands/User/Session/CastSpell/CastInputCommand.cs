using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.CastSpell;

// Stage 9: how a cast is aimed and what it asks — the session service's CastInput, flat, the same for a spell cast
// (CastSpell) and an item's capability used (UseItemCapability: a spell it stores is aimed as that spell is).
public abstract class CastInputCommand : UserRequest<CombatResultData>
{
    // A token once per dart, ray or beam it takes (once otherwise).
    public List<Guid> TargetTokenIds { get; set; } = [];
    // "normal" | "advantage" | "disadvantage" (a spell attack).
    public string Mode { get; set; } = "normal";
    // The caster's pick when the spell lets them choose ("fire", "cold"...).
    public string? DamageType { get; set; }
    // What a buff asks its caster to pick (Resistance: a damage type; Guidance: a skill).
    public string? Choice { get; set; }
    public List<CastDecisionData>? Decisions { get; set; }
    // Where an area spell is placed or pointed, in cells: its targets are whoever is in it; a wall's second point.
    public double? AimCol { get; set; }
    public double? AimRow { get; set; }
    public double? CompanionCol { get; set; }
    public double? CompanionRow { get; set; }
    // The creatures a spell that lets its caster pick leaves alone (the party when none).
    public List<Guid>? SparedTokenIds { get; set; }
    // near-hit-damage (Conjure Minor Elementals): the damage type its spell attack's hit adds, of those its effect gives.
    public string? Element { get; set; }
    // As from the space of the creature the caster perceives through (SceneTokenData.CastsFrom: Gaze of Two Minds).
    public bool FromLinked { get; set; }
}

using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.Attack;

// One token attacks another: the roll against AC, and the damage dealt.
public class AttackCommand : UserRequest<CombatResultData>
{
    public Guid SessionId { get; set; }
    public Guid AttackerTokenId { get; set; }
    // A creature on the map — or a door or a chest (an object to break).
    public Guid TargetTokenId { get; set; }
    // One of the attacker's weapons (a character's attacks), or a custom attack (the GM's).
    public string? OptionId { get; set; }
    public CustomAttackData? Custom { get; set; }
    // "normal" | "advantage" | "disadvantage".
    public string Mode { get; set; } = "normal";
    // Off-turn, with the reaction (an opportunity attack).
    public bool Reaction { get; set; }
    // The GM's custom attack is kept on the NPC for the next time.
    public bool Remember { get; set; }
    // The features declared with it (UsableFeatureData.WithAttack), and what each asks answered.
    public List<DeclaredStrikeData>? Strikes { get; set; }
    // near-hit-damage (Conjure Minor Elementals): the damage type picked of the few its effect offers ("Acid" | "Cold"...).
    public string? Element { get; set; }
    // Tactical Master: the mastery property used in place of the weapon's own (one of AttackOptionData.Masteries).
    public string? Mastery { get; set; }
    // What its owner gives for the attack of a creature that attacks for it (SceneEntityData.AttackCosts); null: whichever is left.
    public string? OwnerCost { get; set; }
}

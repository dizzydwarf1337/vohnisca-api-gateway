using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Workshop.CreateItem;

// A user's own item in the workshop service. Rarity and Visibility by name ("Rare",
// "Public"); AbilityScoreBonuses by ability name ("Strength": 2); Image is the optional
// icon from the form's file.
public class CreateWorkshopItemCommand : UserRequest<CreatedContent>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    // None: the workshop counts them from the base and the rarity, or leaves an edited one as it was.
    public double? Weight { get; set; }
    public int? ValueInCopper { get; set; }
    public string? Rarity { get; set; }
    public string Visibility { get; set; } = "Private";
    // A copy of this item, with the form over it.
    public Guid? FromItemId { get; set; }
    // Another author's item that the workshop no longer shows: FromItemId can't name it, and it is never to be published all the same.
    public bool IsTaken { get; set; }
    // "weapon", "armor", "shield" or "gear", and the plain one of the rules a weapon or armor is made of; its numbers where they
    // aren't the base's, and whoever may attune to it. All of it the workshop's to check (GET items/options says what it takes).
    public string? ItemType { get; set; }
    public Guid? BaseItemId { get; set; }
    public System.Text.Json.JsonElement? Weapon { get; set; }
    public System.Text.Json.JsonElement? Armor { get; set; }
    public System.Text.Json.JsonElement? Requirements { get; set; }
    public string? AmmunitionType { get; set; }
    public int? PackSize { get; set; }
    // Pints of drinking water it holds; 0: none.
    public int? WaterPints { get; set; }
    // The light it sheds while lit; 0 and 0: none.
    public ItemLightData? Light { get; set; }
    // "wondrous", "potion"... (the workshop's to check); left out: gear, or what the record is.
    public string? CatalogCategory { get; set; }
    // Raw property names ("Consumable", "Glowing"), as the workshop's enum spells them.
    public List<string>? Properties { get; set; }
    public List<Guid>? GrantedSpellIds { get; set; }
    public Dictionary<string, int>? AbilityScoreBonuses { get; set; }
    public int? ArmorClassBonus { get; set; }
    // I-03: a magic item that needs attunement (one instance a piece); cursed: its bond can't be ended at will.
    public bool? RequiresAttunement { get; set; }
    public bool? Cursed { get; set; }
    // I-08: its charges (null: none);
    public ItemChargesData? Charges { get; set; }
    // Of a copy: without the source's charges.
    public bool RemoveCharges { get; set; }
    // I-09: what it gives and lets its holder do (ItemCapability list, the workshop's to check).
    public System.Text.Json.JsonElement? Capabilities { get; set; }
    // F-02: what it is to a spellcaster (focus kinds, held or worn, a component pouch, material tags; the workshop's to check).
    public System.Text.Json.JsonElement? Spellcasting { get; set; }
    public byte[]? Image { get; set; }
    public string? LibraryImageUrl { get; set; }
    public string? ImageContentType { get; set; }
}

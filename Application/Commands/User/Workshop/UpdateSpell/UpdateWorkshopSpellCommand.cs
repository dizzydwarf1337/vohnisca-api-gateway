using System.Text.Json;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Workshop.UpdateSpell;

public class UpdateWorkshopSpellCommand : UserRequest<bool>
{
    public Guid SpellId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public int Level { get; set; }
    public string School { get; set; } = "Abjuration";
    public string CastingTime { get; set; } = string.Empty;
    public string Range { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? AtHigherLevels { get; set; }
    public bool? HasVerbalComponent { get; set; }
    public bool? HasSomaticComponent { get; set; }
    public bool? HasMaterialComponent { get; set; }
    public string? MaterialComponents { get; set; }
    public List<MaterialRequirementData>? Materials { get; set; }
    public bool? IsRitual { get; set; }
    public bool? IsConcentration { get; set; }
    // Absent keeps the stored automation; ClearAutomation removes it (the workshop validates both).
    public JsonElement? Automation { get; set; }
    public bool ClearAutomation { get; set; }
    // The same for its teleport.
    public JsonElement? Teleport { get; set; }
    public bool ClearTeleport { get; set; }
    // The classes whose lists it is on: absent keeps them, an empty list takes it off.
    public List<Guid>? ClassIds { get; set; }
    public bool RemoveImage { get; set; }
    public string? LibraryImageUrl { get; set; }
    public byte[]? Image { get; set; }
    public string? ImageContentType { get; set; }
}

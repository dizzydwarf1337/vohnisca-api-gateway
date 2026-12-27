using System.Text.Json;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Workshop.CreateSpell;

// A user's own spell in the workshop service. School and Visibility by name ("Evocation",
// "Public", "FriendsOnly"); Image is the optional icon from the form's file; ids come from
// the route.
public class CreateWorkshopSpellCommand : UserRequest<CreatedContent>
{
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
    // The workshop owns and validates the automation contract; the gateway only carries it.
    public JsonElement? Automation { get; set; }
    public bool ClearAutomation { get; set; }
    public JsonElement? Teleport { get; set; }
    public bool ClearTeleport { get; set; }
    // The classes whose lists it is on.
    public List<Guid>? ClassIds { get; set; }
    public string Visibility { get; set; } = "Private";
    public string? LibraryImageUrl { get; set; }
    public byte[]? Image { get; set; }
    public string? ImageContentType { get; set; }
}

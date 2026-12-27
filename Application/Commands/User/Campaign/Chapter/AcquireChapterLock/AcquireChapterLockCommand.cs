using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Chapter.AcquireChapterLock;

public class AcquireChapterLockCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid ChapterId { get; set; }
    // "Token" is the user's own in every request.
    [JsonPropertyName("token")] public Guid? LockToken { get; set; }
    public bool TakeOver { get; set; }
}

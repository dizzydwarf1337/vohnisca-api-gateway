using System.Text.Json;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Chapter.ReleaseChapterLock;

public class ReleaseChapterLockCommand : UserRequest<JsonElement?>
{
    public Guid ChapterId { get; set; }
    public Guid LockToken { get; set; }
}

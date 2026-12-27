using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Chapter.UpdateChapter;

public class UpdateChapterCommand : UserRequest<ChapterData>
{
    public Guid ChapterId { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string? ContentFormat { get; set; }
    public int? ExpectedRevision { get; set; }
    public Guid? LockToken { get; set; }
}
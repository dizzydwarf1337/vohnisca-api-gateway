using System.Text.Json;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Chapter.DeleteChapter;

public class DeleteChapterCommand : UserRequest<JsonElement?>
{
    public Guid ChapterId { get; set; }
    public bool WithCards { get; set; }
}
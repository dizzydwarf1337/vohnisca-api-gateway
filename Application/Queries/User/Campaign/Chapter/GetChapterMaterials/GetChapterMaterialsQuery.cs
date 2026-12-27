using System.Text.Json;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Queries.User.Campaign.Chapter.GetChapterMaterials;

public class GetChapterMaterialsQuery : UserRequest<JsonElement?>
{
    public Guid ChapterId { get; set; }
}

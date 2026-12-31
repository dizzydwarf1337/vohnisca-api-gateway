using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Queries.User.Session.GetLeftLevels;

// The scenes the campaign's table left, map levels and others: set again, each goes on from there (the GM's).
public class GetLeftLevelsQuery : UserRequest<LeftLevelsData>
{
    public Guid SessionId { get; set; }
}

public sealed record LeftLevelsData(List<LeftLevelData> Levels);

// Name, ImageUrl: of a scene made at the table (ReturnToSceneCommand); null of a map level and of a campaign's scene.
public sealed record LeftLevelData(Guid LevelId, Guid MapId, DateTime LeftAt, string? Name = null, string? ImageUrl = null);

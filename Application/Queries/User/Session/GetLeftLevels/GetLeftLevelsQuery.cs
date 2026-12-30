using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Queries.User.Session.GetLeftLevels;

// The map levels the campaign's table left: loaded again, each goes on from there (the GM's).
public class GetLeftLevelsQuery : UserRequest<LeftLevelsData>
{
    public Guid SessionId { get; set; }
}

public sealed record LeftLevelsData(List<LeftLevelData> Levels);

public sealed record LeftLevelData(Guid LevelId, Guid MapId, DateTime LeftAt);

using Application.Core.Mediatr.Requests.UserRequest;
using Application.Queries.User.Session.GetLeftLevels;

namespace Application.Commands.User.Session.RemoveLeftScene;

// The GM takes a scene made at the table off the list of those left; the answer is the list without it.
public class RemoveLeftSceneCommand : UserRequest<LeftLevelsData>
{
    public Guid SessionId { get; set; }
    public Guid SceneId { get; set; }
}

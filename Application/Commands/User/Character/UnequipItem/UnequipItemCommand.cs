using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Character.UnequipItem;

public class UnequipItemCommand : UserRequest<bool>
{
    public Guid CharacterId { get; set; }
    public Guid ItemId { get; set; }
    // "main" or "off": out of that hand only, when the stack is in both.
    public string? Hand { get; set; }
}

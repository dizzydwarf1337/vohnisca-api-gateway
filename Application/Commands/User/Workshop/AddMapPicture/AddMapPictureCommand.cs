using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Workshop.AddMapPicture;

public class AddMapPictureCommand : UserRequest<string>
{
    public Guid MapId { get; set; }
    public byte[]? Image { get; set; }
    public string? ImageContentType { get; set; }
    public string? LibraryImageUrl { get; set; }
}

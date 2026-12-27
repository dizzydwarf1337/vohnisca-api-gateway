using Application.Commands.User.User.Notifications;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.UserService;

[Route("notifications")]
public class NotificationController : BaseController
{
    [HttpGet("")]
    public Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] bool unreadOnly = false)
        => HandleResponse(new ListNotificationsQuery { Page = page, UnreadOnly = unreadOnly });

    [HttpGet("unread-count")]
    public Task<IActionResult> UnreadCount() => HandleResponse(new CountNotificationsQuery { Locale = Locale });

    [HttpPost("read")]
    public Task<IActionResult> Read(ReadNotificationsCommand command) => HandleResponse(command);

    [HttpGet("settings")]
    public Task<IActionResult> Settings() => HandleResponse(new GetNotificationSettingsQuery());

    [HttpPut("settings")]
    public Task<IActionResult> SetSettings(SetNotificationSettingsCommand command) => HandleResponse(command);

    // Without a login. The key goes in the body: an address is written into every journal on the way.
    [HttpPost("unsubscribe")]
    public Task<IActionResult> Unsubscribe(UnsubscribeCommand command) => HandleResponse(command);
}

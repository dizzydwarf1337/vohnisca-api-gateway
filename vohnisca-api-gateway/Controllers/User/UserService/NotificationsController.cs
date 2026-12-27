using Application.Core.Requests;
using Application.Queries.User.User.Notifications;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.UserService;

[Route("notifications")]
public class NotificationsController : BaseController
{
    [HttpGet]
    [Route("")]
    public async Task<IActionResult> GetNotifications([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => await HandleResponse(new GetNotifications { Pagination = new PaginationSpecification { Page = page, PageSize = pageSize } });

    [HttpPut]
    [Route("{id:guid}/read")]
    public async Task<IActionResult> ReadNotification(Guid id)
        => await HandleResponse(new ReadNotification { NotificationId = id });

    [HttpPut]
    [Route("read-all")]
    public async Task<IActionResult> ReadAllNotifications()
        => await HandleResponse(new ReadAllNotifications());
}

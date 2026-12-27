using Application.Queries.User.User.Chats;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.UserService;

[Route("chats")]
public class ChatsController : BaseController
{
    [HttpGet]
    [Route("")]
    public async Task<IActionResult> GetChats()
        => await HandleResponse(new GetChats());

    // The chat of two people: opened again, it is the same one.
    [HttpPut]
    [Route("with/{userId:guid}")]
    public async Task<IActionResult> OpenChat(Guid userId)
        => await HandleResponse(new OpenChat { WithUserId = userId });

    [HttpGet]
    [Route("{id:guid}/messages")]
    public async Task<IActionResult> GetMessages(Guid id, [FromQuery] Guid? before, [FromQuery] int take = 50)
        => await HandleResponse(new GetMessages { ChatId = id, Before = before, Take = take });

    [HttpPost]
    [Route("{id:guid}/messages")]
    public async Task<IActionResult> SendMessage(Guid id, SendMessage command)
    {
        command.ChatId = id;
        return await HandleResponse(command);
    }

    [HttpPut]
    [Route("{id:guid}/read")]
    public async Task<IActionResult> ReadChat(Guid id)
        => await HandleResponse(new ReadChat { ChatId = id });

    [HttpDelete]
    [Route("messages/{id:guid}")]
    public async Task<IActionResult> DeleteMessage(Guid id)
        => await HandleResponse(new DeleteMessage { Id = id });
}

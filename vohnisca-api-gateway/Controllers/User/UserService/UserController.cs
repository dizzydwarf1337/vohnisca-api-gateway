using Application.Commands.User.User.Account;
using Application.Commands.User.User.DeleteProfilePicture;
using Application.Commands.User.User.RateUser;
using Application.Commands.User.User.UpdateUserData;
using Application.Queries.User.User.Blocks;
using Application.Queries.User.User.GetUser;
using Application.Queries.User.User.Me.GetMe;
using Application.Queries.User.User.Search;
using Application.Queries.User.User.Settings;
using Application.Queries.User.User.Stats;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.UserService;

[Route("user")]
public class UserController : BaseController
{
    [HttpGet]
    [Route("get-me")]
    public async Task<IActionResult> GetMe()
        => await HandleResponse(new GetMeQuery());

    [HttpGet]
    [Route("{id:guid}")]
    public async Task<IActionResult> GetUser(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest();

        return await HandleResponse(new GetUserQuery
        {
            Id = id
        });
    }

    [HttpPut]
    [Route("update")]
    public async Task<IActionResult> UpdateUserData([FromForm] UpdateUserDataCommand command,
        [FromForm] IFormFile? file)
    {
        if (command == null)
            return BadRequest();

        var (bytes, contentType, url) = await PictureAsync(file, "reference");
        command.UserData.LibraryImageUrl = url;

        command.UserData.ProfilePicture = bytes;
        command.UserData.ProfilePictureContentType = contentType;

        return await HandleResponse(command);
    }

    [HttpDelete]
    [Route("delete-profile-picture")]
    public async Task<IActionResult> DeleteProfilePicture()
        => await HandleResponse(new DeleteProfilePictureCommand());

    [HttpGet]
    [Route("search")]
    public async Task<IActionResult> SearchUsers([FromQuery] string? search)
        => await HandleResponse(new SearchUsers { Search = search ?? "" });

    [HttpGet]
    [Route("{id:guid}/stats")]
    public async Task<IActionResult> GetUserStats(Guid id)
        => await HandleResponse(new GetUserStats { Id = id });

    [HttpGet]
    [Route("settings")]
    public async Task<IActionResult> GetSettings()
        => await HandleResponse(new GetSettings());

    [HttpPut]
    [Route("settings")]
    public async Task<IActionResult> UpdateSettings(UpdateSettings command)
        => await HandleResponse(command);

    [HttpGet]
    [Route("blocked")]
    public async Task<IActionResult> GetBlockedUsers()
        => await HandleResponse(new GetBlockedUsers());

    [HttpPut]
    [Route("{id:guid}/block")]
    public async Task<IActionResult> BlockUser(Guid id)
        => await HandleResponse(new BlockUser { Id = id });

    [HttpDelete]
    [Route("{id:guid}/block")]
    public async Task<IActionResult> UnblockUser(Guid id)
        => await HandleResponse(new UnblockUser { Id = id });

    [HttpPut]
    [Route("{id:guid}/rating")]
    public async Task<IActionResult> RateUser(Guid id, RateUser command)
    {
        command.Id = id;
        return await HandleResponse(command);
    }

    [HttpPut]
    [Route("password")]
    public async Task<IActionResult> ChangePassword(ChangePassword command)
        => await HandleResponse(command);

    [HttpPut]
    [Route("email")]
    public async Task<IActionResult> ChangeEmail(ChangeEmail command)
    {
        command.Locale = Locale;
        return await HandleResponse(command);
    }

    // A POST: the password goes in the body, and a DELETE's body may be dropped on the way.
    [HttpPost]
    [Route("delete")]
    public async Task<IActionResult> DeleteAccount(DeleteAccount command)
        => await HandleResponse(command);
}

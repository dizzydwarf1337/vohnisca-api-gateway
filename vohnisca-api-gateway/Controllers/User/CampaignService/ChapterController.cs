using Application.Commands.User.Campaign.Chapter.AcquireChapterLock;
using Application.Commands.User.Campaign.Chapter.CreateChapter;
using Application.Commands.User.Campaign.Chapter.DeleteChapter;
using Application.Commands.User.Campaign.Chapter.GrantChapterAccess;
using Application.Commands.User.Campaign.Chapter.MoveChapter;
using Application.Commands.User.Campaign.Chapter.ReleaseChapterLock;
using Application.Commands.User.Campaign.Chapter.ReorderChapters;
using Application.Commands.User.Campaign.Chapter.RevokeChapterAccess;
using Application.Commands.User.Campaign.Chapter.SetChapterVisibility;
using Application.Commands.User.Campaign.Chapter.SetCurrentChapter;
using Application.Commands.User.Campaign.Chapter.UpdateChapter;
using Application.Queries.User.Campaign.Chapter.GetChapter;
using Application.Queries.User.Campaign.Chapter.GetChapterMaterials;
using Application.Queries.User.Campaign.Chapter.ListCampaignChapters;
using Application.Queries.User.Campaign.Note.ListChapterNotes;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.CampaignService;

[Route("chapters")]
public class ChapterController : BaseController
{
    [HttpPost]
    [Route("")]
    public async Task<IActionResult> CreateChapter(CreateChapterCommand command)
        => await HandleResponse(command);


    [HttpGet]
    [Route("{id:guid}")]
    public async Task<IActionResult> GetChapter(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest();

        return await HandleResponse(new GetChapterQuery { ChapterId = id });
    }

    [HttpPut]
    [Route("{id:guid}")]
    public async Task<IActionResult> UpdateChapter(Guid id, UpdateChapterCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.ChapterId = id;

        return await HandleResponse(command);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteChapter(Guid id, [FromQuery] bool withCards = false)
    {
        if (id == Guid.Empty)
            return BadRequest();

        return await HandleResponse(new DeleteChapterCommand { ChapterId = id, WithCards = withCards });
    }

    [HttpGet("{id:guid}/materials")]
    public Task<IActionResult> GetChapterMaterials(Guid id)
        => HandleResponse(new GetChapterMaterialsQuery { ChapterId = id });

    [HttpPost("{id:guid}/lock")]
    public Task<IActionResult> AcquireChapterLock(Guid id, AcquireChapterLockCommand command)
    {
        command.ChapterId = id;
        return HandleResponse(command);
    }

    [HttpDelete("{id:guid}/lock")]
    public Task<IActionResult> ReleaseChapterLock(Guid id, [FromQuery] Guid token)
        => HandleResponse(new ReleaseChapterLockCommand { ChapterId = id, LockToken = token });

    [HttpPut]
    [Route("{id:guid}/move")]
    public async Task<IActionResult> MoveChapter(Guid id, MoveChapterCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.ChapterId = id;

        return await HandleResponse(command);
    }

    [HttpPut]
    [Route("reorder")]
    public async Task<IActionResult> ReorderChapters(ReorderChaptersCommand command)
        => await HandleResponse(command);

    [HttpPut("{id:guid}/visibility")]
    public async Task<IActionResult> SetChapterVisibility(Guid id, SetChapterVisibilityCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.ChapterId = id;

        return await HandleResponse(command);
    }

    [HttpPost]
    [Route("{id:guid}/grant-access")]
    public async Task<IActionResult> GrantChapterAccess(Guid id, GrantChapterAccessCommand command)
    {
        if (id == Guid.Empty || command is null) return BadRequest();

        command.ChapterId = id;

        return await HandleResponse(command);
    }

    [HttpDelete]
    [Route("{id:guid}/revoke-access")]
    public async Task<IActionResult> RevokeChapterAccess(Guid id, [FromBody] RevokeChapterAccessCommand command)
    {
        if (id == Guid.Empty || command is null) return BadRequest();

        command.ChapterId = id;

        return await HandleResponse(command);
    }

    [HttpPut]
    [Route("{id:guid}/current")]
    public async Task<IActionResult> SetCurrentChapter(Guid id, SetCurrentChapterCommand command)
    {
        if (id == Guid.Empty || command is null) return BadRequest();

        command.ChapterId = id;

        return await HandleResponse(command);
    }

    [HttpGet]
    [Route("{id:guid}/notes")]
    public async Task<IActionResult> ListChapterNotes(Guid id)
    {
        if (id == Guid.Empty) return BadRequest();
        return await HandleResponse(new ListChapterNotesQuery { ChapterId = id });
    }

    [HttpGet]
    [Route("/campaigns/{campaignId:guid}/chapters")]
    public async Task<IActionResult> ListCampaignChapters(Guid campaignId)
    {
        if (campaignId == Guid.Empty) return BadRequest();
        return await HandleResponse(new ListCampaignChaptersQuery { CampaignId = campaignId });
    }
}
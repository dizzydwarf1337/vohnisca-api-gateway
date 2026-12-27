using Application.Commands.User.Campaign.Trash.RestoreFromTrash;
using Application.Queries.User.Campaign.Trash.ListTrash;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.CampaignService;

[Route("campaigns/{campaignId:guid}/trash")]
public class TrashController : BaseController
{
    [HttpGet]
    public Task<IActionResult> ListTrash(Guid campaignId)
        => HandleResponse(new ListTrashQuery { CampaignId = campaignId });

    [HttpPost("{deletionId:guid}/restore")]
    public Task<IActionResult> RestoreFromTrash(Guid campaignId, Guid deletionId)
        => HandleResponse(new RestoreFromTrashCommand { CampaignId = campaignId, DeletionId = deletionId });
}

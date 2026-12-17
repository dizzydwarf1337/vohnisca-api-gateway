using Application.Commands.User.Campaign.Permission.SetMemberPermissions;
using Application.Queries.User.Campaign.Permission.GetMyPermissions;
using Application.Queries.User.Campaign.Permission.GetPermissionRegistry;
using Application.Queries.User.Campaign.Permission.ListCoMasters;
using Application.Queries.User.Campaign.Permission.ListPermissionChanges;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.CampaignService;

// Stage 09 (09-contract.md §5). Who may read or change what is the campaign service's decision; the whole
// membership with every set (GetMembershipSnapshot) is not routed here — it is for the session service only.
public class PermissionController : BaseController
{
    [HttpGet("/campaign-permissions")]
    public Task<IActionResult> GetPermissionRegistry() => HandleResponse(new GetPermissionRegistryQuery());

    [HttpGet("/campaigns/{campaignId:guid}/me/permissions")]
    public Task<IActionResult> GetMyPermissions(Guid campaignId)
        => HandleResponse(new GetMyPermissionsQuery { CampaignId = campaignId });

    [HttpGet("/campaigns/{campaignId:guid}/co-masters")]
    public Task<IActionResult> ListCoMasters(Guid campaignId)
        => HandleResponse(new ListCoMastersQuery { CampaignId = campaignId });

    [HttpPut("/campaigns/{campaignId:guid}/members/{targetUserId:guid}/permissions")]
    public Task<IActionResult> SetMemberPermissions(Guid campaignId, Guid targetUserId, SetMemberPermissionsCommand command)
    {
        command.CampaignId = campaignId;
        command.TargetUserId = targetUserId;
        return HandleResponse(command);
    }

    [HttpGet("/campaigns/{campaignId:guid}/permission-changes")]
    public Task<IActionResult> ListPermissionChanges(Guid campaignId, [FromQuery] ListPermissionChangesQuery query)
    {
        query.CampaignId = campaignId;
        return HandleResponse(query);
    }
}

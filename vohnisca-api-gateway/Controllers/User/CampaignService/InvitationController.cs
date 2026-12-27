using Application.Commands.Public.Campaign.PreviewInvitation;
using Application.Queries.User.User.FindPeople;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.CampaignService;

// Into a campaign by a link or by name. A link's key travels in bodies only, never in an address.
[Route("campaigns/{campaignId:guid}")]
public class InvitationController : CampaignPassController
{
    public record KeyBody(string Key);
    public record PersonBody(Guid UserId);
    public record AnswerBody(bool Accept);

    [HttpPost("invitation-links")]
    public Task<IActionResult> CreateLink(Guid campaignId) => Send("CreateInvitationLink", "invitation", null, ("campaignId", campaignId));

    [HttpPost("invitations")]
    public Task<IActionResult> Invite(Guid campaignId, PersonBody body) => Send("InvitePerson", "invitation", null, ("campaignId", campaignId), ("targetUserId", body.UserId));

    [HttpGet("invitations")]
    public Task<IActionResult> List(Guid campaignId) => Send("ListInvitations", "invitations", null, ("campaignId", campaignId));

    [HttpDelete("/campaign-invitations/{id:guid}")]
    public Task<IActionResult> Revoke(Guid id) => Send("RevokeInvitation", null, null, ("invitationId", id));

    [HttpPost("/campaign-invitations/{id:guid}/answer")]
    public Task<IActionResult> Answer(Guid id, AnswerBody body) => Send("AnswerInvitation", null, null, ("invitationId", id), ("accept", body.Accept));

    [HttpGet("/my-invitations")]
    public Task<IActionResult> Mine() => Send("ListMyInvitations", "invitations", null);

    [HttpPost("/invitations/join")]
    public Task<IActionResult> Join(KeyBody body) => Send("JoinByInvitation", null, null, ("key", body.Key));

    [HttpPost("/public/invitations/preview")]
    public Task<IActionResult> Preview(PreviewInvitationCommand command) => HandleResponse(command);

    [HttpGet("/people")]
    public Task<IActionResult> FindPeople([FromQuery] string name) => HandleResponse(new FindPeopleQuery { Name = name });
}

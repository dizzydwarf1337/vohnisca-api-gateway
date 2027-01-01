using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Commands.User.Campaign.Campaign.CopyCampaign;
using Application.Commands.User.Character.Community;
using Application.Commands.User.Workshop.ClassBuilder;
using Application.Queries.User.Campaign.Community;
using Microsoft.AspNetCore.Mvc;
using vohnisca_api_gateway.Controllers.User.CampaignService;

namespace vohnisca_api_gateway.Controllers.User.CommunityService;

// What people have shown to everyone, to be looked at, voted for (+1, -1, 0 takes the vote back) and taken: the workshop's things, heroes and
// campaigns, each by its own service. They are published by their own routes: visibility in the workshop, .../published of a hero and a campaign.
[Route("community")]
public class CommunityController : CampaignPassController
{
    public record VoteBody([property: JsonRequired] int Value);

    private Task<IActionResult> Workshop(string method, object body)
        => HandleResponse(new WorkshopBuilderRequest { Method = method, Body = JsonSerializer.SerializeToElement(body) });

    private Task<IActionResult> Character(string method, bool isKeyed, params (string Name, object? Value)[] parameters)
        => HandleResponse(new CharacterCommunityRequest { Method = method, Parameters = Given(parameters), IsKeyed = isKeyed });

    private static Dictionary<string, object> Given(params (string Name, object? Value)[] parameters)
        => parameters.Where(p => p.Value is not null).ToDictionary(p => p.Name, p => p.Value!);

    // ---- maps, world maps, NPCs, items, spells, classes, subclasses, feats ----

    [HttpGet("content")]
    public Task<IActionResult> ListContent([FromQuery] string? kind, [FromQuery] string? search, [FromQuery] string? sort, [FromQuery] Guid? ownerId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => Workshop("ListCommunity", new { kind, search, sort, ownerId, pagination = new { page, pageSize } });

    [HttpPut("content/{kind}/{id:guid}/vote")]
    public Task<IActionResult> VoteContent(string kind, Guid id, VoteBody body) => Workshop("VoteContent", new { kind, contentId = id, value = body.Value });

    // ---- heroes ----

    [HttpGet("characters")]
    public Task<IActionResult> ListCharacters([FromQuery] string? search, [FromQuery] string? sort, [FromQuery] Guid? ownerId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => Character("ListCommunityCharacters", false, ("search", search), ("sort", sort), ("ownerId", ownerId), ("pagination", new { page, pageSize }));

    [HttpPut("characters/{id:guid}/vote")]
    public Task<IActionResult> VoteCharacter(Guid id, VoteBody body) => Character("VoteCharacter", false, ("characterId", id), ("value", body.Value));

    // What would come into the taker's library with the hero: said to them before they take it.
    [HttpGet("characters/{id:guid}/copy")]
    public Task<IActionResult> PreviewCharacterCopy(Guid id) => Character("PreviewCharacterCopy", false, ("characterId", id));

    [HttpPost("characters/{id:guid}/copy")]
    public Task<IActionResult> CopyCharacter(Guid id) => Character("CopyCharacter", true, ("characterId", id));

    // ---- campaigns ----

    [HttpGet("campaigns")]
    public Task<IActionResult> ListCampaigns([FromQuery] string? search, [FromQuery] string? sort, [FromQuery] Guid? ownerId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => HandleResponse(new ListCommunityCampaignsQuery
        {
            Parameters = Given(("search", search), ("sort", sort), ("ownerId", ownerId), ("page", page), ("perPage", pageSize)),
        });

    [HttpGet("campaigns/{id:guid}")]
    public Task<IActionResult> GetCampaign(Guid id) => HandleResponse(new GetCommunityCampaignQuery { CampaignId = id });

    [HttpPut("campaigns/{id:guid}/vote")]
    public Task<IActionResult> VoteCampaign(Guid id, VoteBody body) => Send("VoteCampaign", null, null, ("campaignId", id), ("value", body.Value));

    // The same of a campaign, in numbers alone. The workshop makes these copies and counts them itself.
    [HttpGet("campaigns/{id:guid}/copy")]
    public Task<IActionResult> PreviewCampaignCopy(Guid id) => Workshop("PreviewCampaignCopy", new { campaignId = id });

    [HttpPost("campaigns/{id:guid}/copy")]
    public Task<IActionResult> CopyCampaign(Guid id) => HandleResponse(new CopyCampaignCommand { CampaignId = id });
}

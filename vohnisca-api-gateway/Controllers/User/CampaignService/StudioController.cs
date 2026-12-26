using Application.Commands.User.Campaign.Studio.BulkCards;
using Application.Commands.User.Campaign.Studio.Pin;
using Application.Commands.User.Campaign.Studio.Unpin;
using Application.Queries.User.Campaign.Studio.ListBacklinks;
using Application.Queries.User.Campaign.Studio.ListPins;
using Application.Queries.User.Campaign.Studio.SearchCampaign;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.CampaignService;

// Stage 10.1–10.4 (10-contract.md). What the reader may see is the campaign service's decision.
public class StudioController : BaseController
{
    [HttpGet("/campaigns/{campaignId:guid}/search")]
    public Task<IActionResult> SearchCampaign(Guid campaignId, [FromQuery] SearchCampaignQuery query)
    {
        query.CampaignId = campaignId;
        query.Locale = Locale;
        return HandleResponse(query);
    }

    [HttpGet("/campaigns/{campaignId:guid}/backlinks")]
    public Task<IActionResult> ListBacklinks(Guid campaignId, [FromQuery] ListBacklinksQuery query)
    {
        query.CampaignId = campaignId;
        return HandleResponse(query);
    }

    [HttpGet("/campaigns/{campaignId:guid}/pins")]
    public Task<IActionResult> ListPins(Guid campaignId)
        => HandleResponse(new ListPinsQuery { CampaignId = campaignId });

    [HttpPost("/campaigns/{campaignId:guid}/pins")]
    public Task<IActionResult> Pin(Guid campaignId, PinCommand command)
    {
        command.CampaignId = campaignId;
        return HandleResponse(command);
    }

    [HttpDelete("/campaigns/{campaignId:guid}/pins/{pinId:long}")]
    public Task<IActionResult> Unpin(Guid campaignId, long pinId)
        => HandleResponse(new UnpinCommand { CampaignId = campaignId, PinId = pinId });

    [HttpPost("/campaigns/{campaignId:guid}/cards/bulk")]
    public Task<IActionResult> BulkCards(Guid campaignId, BulkCardsCommand command)
    {
        command.CampaignId = campaignId;
        return HandleResponse(command);
    }
}

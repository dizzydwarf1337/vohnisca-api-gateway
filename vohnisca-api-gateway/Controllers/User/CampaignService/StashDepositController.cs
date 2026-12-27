using Application.Commands.User.Campaign.Stash.SubmitDeposit;
using Application.Commands.User.Campaign.Stash.SetApproval;
using Application.Commands.User.Campaign.Stash.SetItemsVisibility;
using Application.Queries.User.Campaign.Stash.CheckDeposit;
using Application.Queries.User.Campaign.Stash.GetTransfer;
using Application.Commands.User.Campaign.Stash.DecideDeposit;
using Application.Queries.User.Campaign.Stash.ListDeposits;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.CampaignService;

[Route("stashes")]
public class StashDepositController : BaseController
{
    [HttpGet("{id:guid}/deposits")]
    public async Task<IActionResult> List(Guid id)
        => id == Guid.Empty ? BadRequest() : await HandleResponse(new ListDepositsQuery { StashId = id });

    [HttpPost("{id:guid}/deposits")]
    public async Task<IActionResult> Submit(Guid id, SubmitDepositCommand command)
    {
        if (id == Guid.Empty || command is null) return BadRequest();
        command.StashId = id;
        return await HandleResponse(command);
    }

    [HttpGet("/stash-transfers/{id:guid}")]
    public async Task<IActionResult> Result(Guid id)
        => id == Guid.Empty ? BadRequest() : await HandleResponse(new GetTransferQuery { ReceiptId = id });

    [HttpPut("{id:guid}/approval")]
    public async Task<IActionResult> SetApproval(Guid id, SetApprovalCommand command)
    {
        if (id == Guid.Empty || command is null) return BadRequest();
        command.StashId = id;
        return await HandleResponse(command);
    }

    [HttpPut("{id:guid}/items/visibility")]
    public async Task<IActionResult> SetItemsVisibility(Guid id, SetItemsVisibilityCommand command)
    {
        if (id == Guid.Empty || command is null) return BadRequest();
        command.StashId = id;
        return await HandleResponse(command);
    }

    [HttpPost("{id:guid}/deposits/check")]
    public async Task<IActionResult> Check(Guid id, CheckDepositQuery query)
    {
        if (id == Guid.Empty || query is null) return BadRequest();
        query.StashId = id;
        return await HandleResponse(query);
    }

    [HttpPost("/stash-deposits/{id:guid}/approve")]
    public async Task<IActionResult> Approve(Guid id)
        => id == Guid.Empty ? BadRequest() : await HandleResponse(new DecideDepositCommand { DepositId = id, Approve = true });

    [HttpPost("/stash-deposits/{id:guid}/reject")]
    public async Task<IActionResult> Reject(Guid id, [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] DecideDepositCommand? command)
        => id == Guid.Empty ? BadRequest() : await HandleResponse(new DecideDepositCommand { DepositId = id, Approve = false, Reason = command?.Reason });
}

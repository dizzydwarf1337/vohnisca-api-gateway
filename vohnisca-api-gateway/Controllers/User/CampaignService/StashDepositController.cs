using Application.Commands.User.Campaign.Stash.SubmitDeposit;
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

    [HttpPost("/stash-deposits/{id:guid}/approve")]
    public async Task<IActionResult> Approve(Guid id)
        => id == Guid.Empty ? BadRequest() : await HandleResponse(new DecideDepositCommand { DepositId = id, Approve = true });

    [HttpPost("/stash-deposits/{id:guid}/reject")]
    public async Task<IActionResult> Reject(Guid id)
        => id == Guid.Empty ? BadRequest() : await HandleResponse(new DecideDepositCommand { DepositId = id, Approve = false });
}

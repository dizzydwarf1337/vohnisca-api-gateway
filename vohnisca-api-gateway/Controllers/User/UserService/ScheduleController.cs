using Application.Commands.User.User.Schedule;
using Application.Queries.User.User.Schedule;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.UserService;

[Route("schedule")]
public class ScheduleController : BaseController
{
    [HttpGet("")]
    public Task<IActionResult> GetSchedule([FromQuery] DateTimeOffset from, [FromQuery] DateTimeOffset to)
        => HandleResponse(new GetSchedule { From = from, To = to });

    [HttpGet("upcoming")]
    public Task<IActionResult> GetUpcomingSessions([FromQuery] Guid? campaignId, [FromQuery] int take = 3)
        => HandleResponse(new GetUpcomingSessions { CampaignId = campaignId, Take = take });

    [HttpGet("campaigns/{id:guid}/availability")]
    public Task<IActionResult> GetPartyAvailability(Guid id, [FromQuery] DateTimeOffset from, [FromQuery] DateTimeOffset to)
        => HandleResponse(new GetPartyAvailability { CampaignId = id, From = from, To = to });

    [HttpPost("sessions")]
    public Task<IActionResult> PlanSession(PlanSession command) => HandleResponse(command);

    [HttpGet("sessions/{id:guid}")]
    public Task<IActionResult> GetPlannedSession(Guid id) => HandleResponse(new GetPlannedSession { Id = id });

    [HttpPut("sessions/{id:guid}")]
    public Task<IActionResult> ChangeSession(Guid id, ChangeSession command)
    {
        command.Id = id;
        return HandleResponse(command);
    }

    [HttpPut("sessions/{id:guid}/plan")]
    public Task<IActionResult> SetSessionPlan(Guid id, SetSessionPlan command)
    {
        command.Id = id;
        return HandleResponse(command);
    }

    [HttpPut("sessions/{id:guid}/cancel")]
    public Task<IActionResult> CancelSession(Guid id, CancelSession command)
    {
        command.Id = id;
        return HandleResponse(command);
    }

    [HttpPut("sessions/{id:guid}/restore")]
    public Task<IActionResult> RestoreSession(Guid id) => HandleResponse(new RestoreSession { Id = id });

    [HttpPut("sessions/{id:guid}/answer")]
    public Task<IActionResult> AnswerSession(Guid id, AnswerSession command)
    {
        command.Id = id;
        return HandleResponse(command);
    }

    [HttpPost("sessions/{id:guid}/nudge")]
    public Task<IActionResult> NudgeSession(Guid id) => HandleResponse(new NudgeSession { Id = id });

    [HttpPost("polls")]
    public Task<IActionResult> StartPoll(StartPoll command) => HandleResponse(command);

    [HttpGet("polls/{id:guid}")]
    public Task<IActionResult> GetSessionPoll(Guid id) => HandleResponse(new GetSessionPoll { Id = id });

    [HttpPut("polls/{id:guid}/votes")]
    public Task<IActionResult> VotePoll(Guid id, VotePoll command)
    {
        command.Id = id;
        return HandleResponse(command);
    }

    [HttpPut("polls/{id:guid}/settle")]
    public Task<IActionResult> SettlePoll(Guid id, SettlePoll command)
    {
        command.Id = id;
        return HandleResponse(command);
    }

    [HttpDelete("polls/{id:guid}")]
    public Task<IActionResult> DropPoll(Guid id) => HandleResponse(new DropPoll { Id = id });

    [HttpPost("busy")]
    public Task<IActionResult> AddBusyTime(AddBusyTime command) => HandleResponse(command);

    [HttpDelete("busy/{id:guid}")]
    public Task<IActionResult> DeleteBusyTime(Guid id) => HandleResponse(new DeleteBusyTime { Id = id });

    [HttpGet("calendar-key")]
    public Task<IActionResult> GetCalendarKey() => HandleResponse(new GetCalendarKey());

    [HttpPut("calendar-key")]
    public Task<IActionResult> RenewCalendarKey() => HandleResponse(new RenewCalendarKey());
}

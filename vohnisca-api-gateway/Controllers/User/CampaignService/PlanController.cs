using Application.Commands.User.Campaign.Plan.AddPlanMaterial;
using Application.Commands.User.Campaign.Plan.AddPlanStep;
using Application.Commands.User.Campaign.Plan.ArchivePlan;
using Application.Commands.User.Campaign.Plan.ClosePlanEpisodesForSession;
using Application.Commands.User.Campaign.Plan.CompletePlan;
using Application.Commands.User.Campaign.Plan.CreatePlan;
using Application.Commands.User.Campaign.Plan.DeletePlan;
using Application.Commands.User.Campaign.Plan.PublishPlanEpisodeRecap;
using Application.Commands.User.Campaign.Plan.RemovePlanMaterial;
using Application.Commands.User.Campaign.Plan.RemovePlanStep;
using Application.Commands.User.Campaign.Plan.ReorderPlanMaterials;
using Application.Commands.User.Campaign.Plan.ReorderPlanSteps;
using Application.Commands.User.Campaign.Plan.RestorePlan;
using Application.Commands.User.Campaign.Plan.SetPlanCurrentStep;
using Application.Commands.User.Campaign.Plan.SetPlanStepState;
using Application.Commands.User.Campaign.Plan.SetSessionActivePlan;
using Application.Commands.User.Campaign.Plan.UpdatePlan;
using Application.Commands.User.Campaign.Plan.UpdatePlanEpisode;
using Application.Commands.User.Campaign.Plan.UpdatePlanMaterial;
using Application.Commands.User.Campaign.Plan.UpdatePlanStep;
using Application.Commands.User.Campaign.Plan.WrapPlanEpisode;
using Application.Queries.User.Campaign.Plan.GetPlan;
using Application.Queries.User.Campaign.Plan.GetSessionPlans;
using Application.Queries.User.Campaign.Plan.ListCardPlanUsages;
using Application.Queries.User.Campaign.Plan.ListPlans;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.CampaignService;

// Adventure plans (08-contract.md §10). Who may do what, and whether the open session lets a plan move, is
// decided by the campaign service; the gateway adds the session service's word on that session.
[Route("/campaigns/{campaignId:guid}")]
public class PlanController : BaseController
{
    [HttpGet("plans")]
    public Task<IActionResult> ListPlans(Guid campaignId, [FromQuery] ListPlansQuery query)
    {
        query.CampaignId = campaignId;
        return HandleResponse(query);
    }

    [HttpPost("plans")]
    public Task<IActionResult> CreatePlan(Guid campaignId, CreatePlanCommand command)
    {
        command.CampaignId = campaignId;
        return HandleResponse(command);
    }

    [HttpGet("plans/{planId:guid}")]
    public Task<IActionResult> GetPlan(Guid campaignId, Guid planId)
    {
        return HandleResponse(new GetPlanQuery { CampaignId = campaignId, PlanId = planId });
    }

    [HttpPut("plans/{planId:guid}")]
    public Task<IActionResult> UpdatePlan(Guid campaignId, Guid planId, UpdatePlanCommand command)
    {
        command.CampaignId = campaignId;
        command.PlanId = planId;
        return HandleResponse(command);
    }

    [HttpDelete("plans/{planId:guid}")]
    public Task<IActionResult> DeletePlan(Guid campaignId, Guid planId, [FromQuery] int? expectedVersion)
    {
        return HandleResponse(new DeletePlanCommand { CampaignId = campaignId, PlanId = planId, ExpectedVersion = expectedVersion });
    }

    [HttpPost("plans/{planId:guid}/complete")]
    public Task<IActionResult> CompletePlan(Guid campaignId, Guid planId, CompletePlanCommand command)
    {
        command.CampaignId = campaignId;
        command.PlanId = planId;
        return HandleResponse(command);
    }

    [HttpPost("plans/{planId:guid}/archive")]
    public Task<IActionResult> ArchivePlan(Guid campaignId, Guid planId, ArchivePlanCommand command)
    {
        command.CampaignId = campaignId;
        command.PlanId = planId;
        return HandleResponse(command);
    }

    [HttpPost("plans/{planId:guid}/restore")]
    public Task<IActionResult> RestorePlan(Guid campaignId, Guid planId, RestorePlanCommand command)
    {
        command.CampaignId = campaignId;
        command.PlanId = planId;
        return HandleResponse(command);
    }

    [HttpPost("plans/{planId:guid}/steps")]
    public Task<IActionResult> AddPlanStep(Guid campaignId, Guid planId, AddPlanStepCommand command)
    {
        command.CampaignId = campaignId;
        command.PlanId = planId;
        return HandleResponse(command);
    }

    [HttpPut("plans/{planId:guid}/steps/order")]
    public Task<IActionResult> ReorderPlanSteps(Guid campaignId, Guid planId, ReorderPlanStepsCommand command)
    {
        command.CampaignId = campaignId;
        command.PlanId = planId;
        return HandleResponse(command);
    }

    [HttpPut("plans/{planId:guid}/steps/{stepId:guid}")]
    public Task<IActionResult> UpdatePlanStep(Guid campaignId, Guid planId, Guid stepId, UpdatePlanStepCommand command)
    {
        command.CampaignId = campaignId;
        command.PlanId = planId;
        command.StepId = stepId;
        return HandleResponse(command);
    }

    [HttpDelete("plans/{planId:guid}/steps/{stepId:guid}")]
    public Task<IActionResult> RemovePlanStep(Guid campaignId, Guid planId, Guid stepId, [FromQuery] int? expectedVersion)
    {
        return HandleResponse(new RemovePlanStepCommand { CampaignId = campaignId, PlanId = planId, StepId = stepId, ExpectedVersion = expectedVersion });
    }

    [HttpPut("plans/{planId:guid}/steps/{stepId:guid}/state")]
    public Task<IActionResult> SetPlanStepState(Guid campaignId, Guid planId, Guid stepId, SetPlanStepStateCommand command)
    {
        command.CampaignId = campaignId;
        command.PlanId = planId;
        command.StepId = stepId;
        return HandleResponse(command);
    }

    [HttpPut("plans/{planId:guid}/current-step")]
    public Task<IActionResult> SetPlanCurrentStep(Guid campaignId, Guid planId, SetPlanCurrentStepCommand command)
    {
        command.CampaignId = campaignId;
        command.PlanId = planId;
        return HandleResponse(command);
    }

    [HttpPost("plans/{planId:guid}/materials")]
    public Task<IActionResult> AddPlanMaterial(Guid campaignId, Guid planId, AddPlanMaterialCommand command)
    {
        command.CampaignId = campaignId;
        command.PlanId = planId;
        return HandleResponse(command);
    }

    [HttpPut("plans/{planId:guid}/materials/order")]
    public Task<IActionResult> ReorderPlanMaterials(Guid campaignId, Guid planId, ReorderPlanMaterialsCommand command)
    {
        command.CampaignId = campaignId;
        command.PlanId = planId;
        return HandleResponse(command);
    }

    [HttpPut("plans/{planId:guid}/materials/{materialId:guid}")]
    public Task<IActionResult> UpdatePlanMaterial(Guid campaignId, Guid planId, Guid materialId, UpdatePlanMaterialCommand command)
    {
        command.CampaignId = campaignId;
        command.PlanId = planId;
        command.MaterialId = materialId;
        return HandleResponse(command);
    }

    [HttpDelete("plans/{planId:guid}/materials/{materialId:guid}")]
    public Task<IActionResult> RemovePlanMaterial(Guid campaignId, Guid planId, Guid materialId, [FromQuery] int? expectedVersion)
    {
        return HandleResponse(new RemovePlanMaterialCommand { CampaignId = campaignId, PlanId = planId, MaterialId = materialId, ExpectedVersion = expectedVersion });
    }

    [HttpPost("plans/{planId:guid}/episodes/{episodeId:guid}/wrap")]
    public Task<IActionResult> WrapPlanEpisode(Guid campaignId, Guid planId, Guid episodeId, WrapPlanEpisodeCommand command)
    {
        command.CampaignId = campaignId;
        command.PlanId = planId;
        command.EpisodeId = episodeId;
        return HandleResponse(command);
    }

    [HttpPut("plans/{planId:guid}/episodes/{episodeId:guid}")]
    public Task<IActionResult> UpdatePlanEpisode(Guid campaignId, Guid planId, Guid episodeId, UpdatePlanEpisodeCommand command)
    {
        command.CampaignId = campaignId;
        command.PlanId = planId;
        command.EpisodeId = episodeId;
        return HandleResponse(command);
    }

    [HttpPost("plans/{planId:guid}/episodes/{episodeId:guid}/publish-recap")]
    public Task<IActionResult> PublishPlanEpisodeRecap(Guid campaignId, Guid planId, Guid episodeId, PublishPlanEpisodeRecapCommand command)
    {
        command.CampaignId = campaignId;
        command.PlanId = planId;
        command.EpisodeId = episodeId;
        return HandleResponse(command);
    }

    [HttpGet("sessions/{sessionId:guid}/plans")]
    public Task<IActionResult> GetSessionPlans(Guid campaignId, Guid sessionId)
    {
        return HandleResponse(new GetSessionPlansQuery { CampaignId = campaignId, SessionId = sessionId });
    }

    [HttpPut("sessions/{sessionId:guid}/active-plan")]
    public Task<IActionResult> SetSessionActivePlan(Guid campaignId, Guid sessionId, SetSessionActivePlanCommand command)
    {
        command.CampaignId = campaignId;
        command.SessionId = sessionId;
        return HandleResponse(command);
    }

    [HttpPost("sessions/{sessionId:guid}/plan-episodes/close")]
    public Task<IActionResult> ClosePlanEpisodesForSession(Guid campaignId, Guid sessionId, ClosePlanEpisodesForSessionCommand command)
    {
        command.CampaignId = campaignId;
        command.SessionId = sessionId;
        return HandleResponse(command);
    }

    [HttpGet("cards/{cardId:guid}/plan-usages")]
    public Task<IActionResult> ListCardPlanUsages(Guid campaignId, Guid cardId)
    {
        return HandleResponse(new ListCardPlanUsagesQuery { CampaignId = campaignId, CardId = cardId });
    }
}

using Application.Commands.User.Campaign.Characters;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.CampaignService;

// A campaign's characters and its milestone advancement (P-06 / P-07). Who may do what — the master or a
// co-master grants, releases and admits; members read — is decided by the campaign service.
[Route("campaigns")]
public class CampaignCharactersController : BaseController
{
    [HttpGet]
    [Route("{id:guid}/characters")]
    public async Task<IActionResult> ListCampaignCharacters(Guid id)
        => id == Guid.Empty ? BadRequest() : await HandleResponse(new ListCampaignCharactersQuery { CampaignId = id });

    [HttpPut]
    [Route("{id:guid}/hit-points-mode")]
    public async Task<IActionResult> SetHitPointsMode(Guid id, SetHitPointsModeCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();
        command.CampaignId = id;
        return await HandleResponse(command);
    }

    [HttpPut]
    [Route("{id:guid}/progression")]
    public async Task<IActionResult> SetProgressionMode(Guid id, SetProgressionModeCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();
        command.CampaignId = id;
        return await HandleResponse(command);
    }

    [HttpPost]
    [Route("{id:guid}/experience-awards")]
    public async Task<IActionResult> AwardExperience(Guid id, AwardExperienceCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();
        command.CampaignId = id;
        return await HandleResponse(command);
    }

    [HttpGet]
    [Route("{id:guid}/experience-awards")]
    public async Task<IActionResult> ListExperienceAwards(Guid id)
        => id == Guid.Empty ? BadRequest() : await HandleResponse(new ListExperienceAwardsQuery { CampaignId = id });

    [HttpPost]
    [Route("{id:guid}/characters/{characterId:guid}/level-up-grant")]
    public Task<IActionResult> GrantLevelUp(Guid id, Guid characterId) => Act(id, characterId, CampaignCharacterAction.GrantLevelUp);

    public record Participation(bool? IsPlayer);
    public record MasterMayPlay(bool? Allowed);
    public record MembershipOperation(Guid OperationId, int? ExpectedEpoch, Guid? SourceRequestId = null);

    [HttpPut("{id:guid}/player-participation")]
    public async Task<IActionResult> Participate(Guid id, [FromBody] Participation body)
        => id == Guid.Empty || body?.IsPlayer is not bool enabled
            ? BadRequest()
            : await HandleResponse(new SetPlayerParticipationCommand { CampaignId = id, IsPlayer = enabled });

    [HttpPut("{id:guid}/characters/{characterId:guid}/master-may-play")]
    public async Task<IActionResult> LetMasterPlay(Guid id, Guid characterId, [FromBody] MasterMayPlay body)
        => id == Guid.Empty || characterId == Guid.Empty || body?.Allowed is not bool allowed
            ? BadRequest()
            : await HandleResponse(new SetMasterMayPlayCommand { CampaignId = id, CharacterId = characterId, Allowed = allowed });

    [HttpPost("{id:guid}/characters/{characterId:guid}/join-request")]
    public async Task<IActionResult> Join(Guid id, Guid characterId, [FromBody] MembershipOperation body)
    {
        if (id == Guid.Empty || characterId == Guid.Empty || body is null ||
            body.OperationId == Guid.Empty || body.ExpectedEpoch is null or < 0)
            return BadRequest();
        return await HandleResponse(new JoinCampaignCommand
        {
            CampaignId = id,
            CharacterId = characterId,
            OperationId = body.OperationId,
            ExpectedEpoch = body.ExpectedEpoch.Value
        });
    }

    [HttpPost("{id:guid}/characters/{characterId:guid}/release")]
    public Task<IActionResult> Release(Guid id, Guid characterId, [FromBody] MembershipOperation body)
        => Act(id, characterId, CampaignCharacterAction.ReleaseCampaignCharacter, body);

    [HttpPost("{id:guid}/characters/{characterId:guid}/admit")]
    public Task<IActionResult> Admit(Guid id, Guid characterId, [FromBody] MembershipOperation body)
        => Act(id, characterId, CampaignCharacterAction.AdmitCampaignCharacter, body);

    [HttpPost("{id:guid}/characters/{characterId:guid}/reject")]
    public Task<IActionResult> Reject(Guid id, Guid characterId, [FromBody] MembershipOperation body)
        => Act(id, characterId, CampaignCharacterAction.RejectCampaignCharacter, body);

    private async Task<IActionResult> Act(Guid id, Guid characterId, CampaignCharacterAction action, MembershipOperation? body = null)
    {
        if (id == Guid.Empty || characterId == Guid.Empty) return BadRequest();
        if (action != CampaignCharacterAction.GrantLevelUp &&
            (body is null || body.OperationId == Guid.Empty || body.ExpectedEpoch is null or < 0))
            return BadRequest();
        var decision = action is CampaignCharacterAction.AdmitCampaignCharacter or CampaignCharacterAction.RejectCampaignCharacter;
        if (decision && body?.SourceRequestId.GetValueOrDefault() == Guid.Empty) return BadRequest();

        return await HandleResponse(new CampaignCharacterCommand
        {
            CampaignId = id,
            CharacterId = characterId,
            Action = action,
            OperationId = body?.OperationId,
            ExpectedEpoch = body?.ExpectedEpoch,
            SourceRequestId = decision ? body?.SourceRequestId : null
        });
    }
}

using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;
using Application.Core.ApiResponse;
using FluentValidation;

namespace Application.Commands.User.Campaign.Characters;

// A campaign's characters and its milestone advancement (P-06 / P-07): the campaign service decides who may
// (the master or a co-master) and tells character-service over the bus.
public class ListCampaignCharactersQuery : UserRequest<List<CampaignCharacterData>>
{
    public Guid CampaignId { get; set; }
}

public class SetHitPointsModeCommand : UserRequest<CampaignData>
{
    public Guid CampaignId { get; set; }
    // "fixed" or "roll".
    public string Mode { get; set; } = string.Empty;
}

public class SetProgressionModeCommand : UserRequest<CampaignData>
{
    public Guid CampaignId { get; set; }
    // "milestone" or "experience" (P-06).
    public string Mode { get; set; } = string.Empty;
}

// AwardId: the client's own id for the award, so that sending it again gives nothing more.
public class AwardExperienceCommand : UserRequest<ExperienceAwardData>
{
    public Guid CampaignId { get; set; }
    public Guid AwardId { get; set; }
    public int Amount { get; set; }
    public string? Reason { get; set; }
    public List<Guid> CharacterIds { get; set; } = [];
    public bool All { get; set; }
}

public class ListExperienceAwardsQuery : UserRequest<List<ExperienceAwardData>>
{
    public Guid CampaignId { get; set; }
}

// What the game master does with one character: grant a level, release it, admit it back.
public enum CampaignCharacterAction
{
    GrantLevelUp,
    ReleaseCampaignCharacter,
    AdmitCampaignCharacter,
    RejectCampaignCharacter,
}

public class CampaignCharacterCommand : UserRequest<CampaignCharacterData>
{
    public Guid CampaignId { get; set; }
    public Guid CharacterId { get; set; }
    public CampaignCharacterAction Action { get; set; }
    public Guid? OperationId { get; set; }
    public int? ExpectedEpoch { get; set; }
    public Guid? SourceRequestId { get; set; }
}

public class SetHitPointsModeCommandValidator : AbstractValidator<SetHitPointsModeCommand>
{
    public SetHitPointsModeCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.Mode).Must(m => m is "fixed" or "roll").WithMessage("Hit points are \"fixed\" or \"roll\"");
    }
}

public class SetProgressionModeCommandValidator : AbstractValidator<SetProgressionModeCommand>
{
    public SetProgressionModeCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.Mode).Must(m => m is "milestone" or "experience").WithMessage("Progression is \"milestone\" or \"experience\"");
    }
}

public class AwardExperienceCommandValidator : AbstractValidator<AwardExperienceCommand>
{
    public AwardExperienceCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.AwardId).NotEmpty();
        RuleFor(x => x.Amount).NotEqual(0).InclusiveBetween(-1_000_000, 1_000_000);
        RuleFor(x => x.Reason).NotEmpty().When(x => x.Amount < 0).WithMessage("A correction needs a reason");
        RuleFor(x => x.CharacterIds).NotEmpty().When(x => !x.All).WithMessage("Whom the experience goes to");
    }
}

public class CampaignCharacterCommandHandlers :
    IRequestHandler<ListCampaignCharactersQuery, ApiResponse<List<CampaignCharacterData>>>,
    IRequestHandler<SetHitPointsModeCommand, ApiResponse<CampaignData>>,
    IRequestHandler<CampaignCharacterCommand, ApiResponse<CampaignCharacterData>>,
    IRequestHandler<SetProgressionModeCommand, ApiResponse<CampaignData>>,
    IRequestHandler<AwardExperienceCommand, ApiResponse<ExperienceAwardData>>,
    IRequestHandler<ListExperienceAwardsQuery, ApiResponse<List<ExperienceAwardData>>>
{
    private readonly ICampaignRpcClient _campaigns;

    public CampaignCharacterCommandHandlers(ICampaignRpcClient campaigns) => _campaigns = campaigns;

    public async Task<ApiResponse<List<CampaignCharacterData>>> Handle(ListCampaignCharactersQuery request, CancellationToken ct)
        => (await _campaigns.ListCampaignCharacters(request.CampaignId, request.Token)).ToApiResponse(x => x.Characters, "Error listing the campaign's characters");

    public async Task<ApiResponse<CampaignData>> Handle(SetHitPointsModeCommand request, CancellationToken ct)
        => (await _campaigns.SetHitPointsMode(request.CampaignId, request.Mode, request.Token)).ToApiResponse(x => x.Campaign, "Error setting the hit points rule");

    public async Task<ApiResponse<CampaignCharacterData>> Handle(CampaignCharacterCommand request, CancellationToken ct)
        => (await _campaigns.CampaignCharacterAction(request.Action.ToString(), request.CampaignId, request.CharacterId, request.Token,
            request.OperationId, request.ExpectedEpoch, request.SourceRequestId))
            .ToApiResponse(x => x.Character, "Error with the campaign's character");

    public async Task<ApiResponse<CampaignData>> Handle(SetProgressionModeCommand request, CancellationToken ct)
        => (await _campaigns.SetProgressionMode(request.CampaignId, request.Mode, request.Token)).ToApiResponse(x => x.Campaign, "Error setting the progression");

    public async Task<ApiResponse<ExperienceAwardData>> Handle(AwardExperienceCommand request, CancellationToken ct)
        => (await _campaigns.AwardExperience(request.CampaignId, request.AwardId, request.Amount, request.Reason, request.CharacterIds, request.All, request.Token))
            .ToApiResponse(x => x.Award, "Error awarding experience");

    public async Task<ApiResponse<List<ExperienceAwardData>>> Handle(ListExperienceAwardsQuery request, CancellationToken ct)
        => (await _campaigns.ListExperienceAwards(request.CampaignId, request.Token)).ToApiResponse(x => x.Awards, "Error listing the experience awards");
}

using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Chapter.RollChapterCheck;

// A check rolled away from the table, from a chapter's text: the campaign service rolls and writes it down. The bonus is the sheet's,
// asked for here: a client has no field to send one in. The character service answers only for the caller's own hero, the campaign
// service only for a hero admitted to this campaign.
public class RollChapterCheckCommand : UserRequest<JsonElement?>
{
    public Guid CampaignId { get; set; }
    public string Check { get; set; } = "";
    public Guid? CharacterId { get; set; }
    public Guid? ChapterId { get; set; }
}

public class RollChapterCheckCommandHandler(ICampaignRpcClient campaign, ICharacterRpcClient characters) : IRequestHandler<RollChapterCheckCommand, ApiResponse<JsonElement?>>
{
    public async Task<ApiResponse<JsonElement?>> Handle(RollChapterCheckCommand request, CancellationToken ct)
    {
        Dictionary<string, object> roll = new() { ["campaignId"] = request.CampaignId, ["check"] = request.Check };
        if (request.ChapterId is { } chapterId) roll["chapterId"] = chapterId;
        if (request.CharacterId is { } characterId)
        {
            var bonus = await characters.GetCheckBonus(characterId, request.Check, request.Token!);
            if (!bonus.IsSuccess || bonus.Data is null) return ApiResponse<JsonElement?>.From(bonus, Errors.CharacterNotFound, bonus.IsSuccess ? 404 : null);
            roll["characterId"] = characterId;
            roll["bonus"] = bonus.Data.Bonus;
        }
        return (await campaign.Item("RollChapterCheck", roll, request.Token!)).ToApiResponse(rolled => (JsonElement?)rolled, "Error in RollChapterCheck");
    }
}

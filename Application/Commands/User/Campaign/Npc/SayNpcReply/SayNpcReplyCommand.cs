using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Npc.SayNpcReply;

// A hero's reply to an NPC. A check's bonus is the sheet's, asked for here: a client has no field to send one in.
public class SayNpcReplyCommand : UserRequest<JsonElement?>
{
    public Guid DialogueId { get; set; }
    public Guid CharacterId { get; set; }
    public Guid NodeId { get; set; }
    public Guid ReplyId { get; set; }
}

public class SayNpcReplyCommandHandler(ICampaignRpcClient campaign, ICharacterRpcClient characters) : IRequestHandler<SayNpcReplyCommand, ApiResponse<JsonElement?>>
{
    public async Task<ApiResponse<JsonElement?>> Handle(SayNpcReplyCommand request, CancellationToken ct)
    {
        var now = await campaign.Item("GetNpcTalk", new() { ["dialogueId"] = request.DialogueId, ["characterId"] = request.CharacterId }, request.Token);
        if (!now.IsSuccess) return now.ToApiResponse(said => (JsonElement?)said, "Error in GetNpcTalk");
        Dictionary<string, object> said = new()
        {
            ["dialogueId"] = request.DialogueId, ["characterId"] = request.CharacterId, ["nodeId"] = request.NodeId, ["replyId"] = request.ReplyId,
        };
        // A reply not on offer goes as it is: the campaign service refuses it in its own words.
        var reply = now.Data.GetProperty("talk").GetProperty("replies").EnumerateArray().FirstOrDefault(r => r.GetProperty("id").GetGuid() == request.ReplyId);
        if (reply.ValueKind == JsonValueKind.Object && reply.GetProperty("skill").GetString() is { } skill)
        {
            var bonus = await characters.GetCheckBonus(request.CharacterId, skill, request.Token);
            if (!bonus.IsSuccess || bonus.Data is null) return ApiResponse<JsonElement?>.From(bonus, Errors.CharacterNotFound, 404);
            said["bonus"] = bonus.Data.Bonus;
        }
        return (await campaign.Item("SayNpcReply", said, request.Token)).ToApiResponse(answer => (JsonElement?)answer.GetProperty("talk"), "Error in SayNpcReply");
    }
}

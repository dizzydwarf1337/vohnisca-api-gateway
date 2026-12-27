using System.Text.Json;
using Application.Commands.User.Campaign.Npc.SayNpcReply;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.CampaignService;

// What an NPC of the campaign has to say, whom it likes and what became of it.
[Route("campaign-cards/{cardId:guid}")]
public class CampaignNpcController : CampaignPassController
{
    public record DialogueBody(string Title, bool IsOpen, JsonElement Nodes, int? ExpectedRevision = null);
    public record TalkBody(Guid CharacterId);
    public record AttitudeBody(int Value, Guid? CharacterId = null);
    public record RelationBody(int OnDeath, bool OnlyKilled, bool BlamesKiller, string? Label = null);
    public record FateBody(bool IsDead, bool? IsKilled = null, Guid? CharacterId = null);

    // ---- dialogues ----

    [HttpGet("dialogues")]
    public Task<IActionResult> Dialogues(Guid cardId) => Send("ListNpcDialogues", "dialogues", null, ("cardId", cardId));

    [HttpPost("dialogues")]
    public Task<IActionResult> CreateDialogue(Guid cardId, DialogueBody body) => SaveDialogue(("cardId", cardId), body);

    [HttpPut("/npc-dialogues/{dialogueId:guid}")]
    public Task<IActionResult> UpdateDialogue(Guid dialogueId, DialogueBody body) => SaveDialogue(("dialogueId", dialogueId), body);

    private Task<IActionResult> SaveDialogue((string, object?) where, DialogueBody body)
        => Send("SaveNpcDialogue", "dialogue", null, where, ("title", body.Title), ("isOpen", body.IsOpen), ("nodes", body.Nodes), ("expectedRevision", body.ExpectedRevision));

    [HttpDelete("/npc-dialogues/{dialogueId:guid}")]
    public Task<IActionResult> DeleteDialogue(Guid dialogueId) => Send("DeleteNpcDialogue", null, null, ("dialogueId", dialogueId));

    // ---- a hero's talk ----

    [HttpGet("/npc-dialogues/{dialogueId:guid}/talk")]
    public Task<IActionResult> Talk(Guid dialogueId, [FromQuery] Guid characterId) => Send("GetNpcTalk", "talk", null, ("dialogueId", dialogueId), ("characterId", characterId));

    [HttpPost("/npc-dialogues/{dialogueId:guid}/talk/restart")]
    public Task<IActionResult> RestartTalk(Guid dialogueId, TalkBody body) => Send("RestartNpcTalk", "talk", null, ("dialogueId", dialogueId), ("characterId", body.CharacterId));

    [HttpPost("/npc-dialogues/{dialogueId:guid}/talk/replies")]
    public Task<IActionResult> Say(Guid dialogueId, SayNpcReplyCommand command)
    {
        command.DialogueId = dialogueId;
        return HandleResponse(command);
    }

    [HttpGet("talks")]
    public Task<IActionResult> Talks(Guid cardId) => Send("ListNpcTalks", "talks", null, ("cardId", cardId));

    [HttpDelete("/npc-talks/{talkId:guid}")]
    public Task<IActionResult> ResetTalk(Guid talkId) => Send("ResetNpcTalk", null, null, ("talkId", talkId));

    // ---- attitudes, relations, death ----

    [HttpGet("social")]
    public Task<IActionResult> Social(Guid cardId) => Send("GetNpcSocial", "social", null, ("cardId", cardId));

    [HttpPut("attitude")]
    public Task<IActionResult> SetAttitude(Guid cardId, AttitudeBody body)
        => Send("SetNpcAttitude", "social", null, ("cardId", cardId), ("characterId", body.CharacterId), ("value", body.Value));

    [HttpPut("relations/{aboutCardId:guid}")]
    public Task<IActionResult> SaveRelation(Guid cardId, Guid aboutCardId, RelationBody body)
        => Send("SaveNpcRelation", "social", null, ("cardId", cardId), ("aboutCardId", aboutCardId), ("label", body.Label), ("onDeath", body.OnDeath),
            ("onlyKilled", body.OnlyKilled), ("blamesKiller", body.BlamesKiller));

    [HttpDelete("relations/{aboutCardId:guid}")]
    public Task<IActionResult> DeleteRelation(Guid cardId, Guid aboutCardId) => Send("DeleteNpcRelation", "social", null, ("cardId", cardId), ("aboutCardId", aboutCardId));

    [HttpPut("fate")]
    public Task<IActionResult> SetFate(Guid cardId, FateBody body)
        => Send("SetNpcFate", "social", null, ("cardId", cardId), ("isDead", body.IsDead), ("isKilled", body.IsKilled), ("characterId", body.CharacterId));
}

using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Commands.User.Campaign.Campaign.PublishCampaign;
using Application.Commands.User.Campaign.Chapter.RollChapterCheck;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.CampaignService;

// The campaign's own pages: the quest log, what a member writes for themselves, a player's home and the master's overview.
[Route("campaigns/{campaignId:guid}")]
public class CampaignPageController : CampaignPassController
{
    public record QuestBody(string Title, string? Text, Guid? ChapterId, string? Status, JsonElement? Goals, int? ExpectedRevision = null,
        bool? IsSolo = null, Guid? CharacterId = null, JsonElement? Rewards = null, JsonElement? Attitudes = null, List<Guid>? CharacterIds = null);
    public record GiveBody(bool IsSolo, Guid? CharacterId = null, List<Guid>? CharacterIds = null);
    public record CompleteBody(List<Guid>? CharacterIds = null, Guid? StashId = null);
    public record GoalBody(bool? Done = null, bool? Hidden = null);
    public record StatusBody(string Status);
    public record TextBody(string? Text);
    public record PublishedBody([property: JsonRequired] bool IsPublished);
    public record SeenBody(JsonElement? Items = null, string? AsOf = null);

    // A campaign with a small adventure in it, in the reader's language (resources/ready-campaign of the campaign service).
    [HttpPost("/campaigns/ready")]
    public Task<IActionResult> CreateReady() => Send("CreateReadyCampaign", "campaign", null, ("locale", Locale));

    // Shown to the community as it is now, each time anew, or taken back from it: its creator's alone to say.
    [HttpPut("published")]
    public Task<IActionResult> SetPublished(Guid campaignId, PublishedBody body) => body.IsPublished
        ? HandleResponse(new PublishCampaignCommand { CampaignId = campaignId })
        : Send("PublishCampaign", null, null, ("campaignId", campaignId), ("isPublished", false));

    // ---- a player's home ----

    [HttpGet("player-home")]
    public Task<IActionResult> PlayerHome(Guid campaignId, [FromQuery] Guid? characterId)
        => Send("GetPlayerHome", "home", null, ("campaignId", campaignId), ("characterId", characterId));

    [HttpGet("news")]
    public Task<IActionResult> News(Guid campaignId) => Send("ListNews", "news", null, ("campaignId", campaignId));

    [HttpPost("news/seen")]
    public Task<IActionResult> MarkSeen(Guid campaignId, SeenBody body) => Send("MarkSeen", null, null, ("campaignId", campaignId), ("items", body.Items), ("asOf", body.AsOf));

    // ---- the master's overview, the schedule, the master's own lines of the history ----

    public record GameBody(string? Title, string StartsAt);
    public record EntryBody(string Text, bool? IsOpen = null);

    [HttpGet("master-overview")]
    public Task<IActionResult> MasterOverview(Guid campaignId) => Send("GetMasterOverview", "overview", null, ("campaignId", campaignId));

    [HttpGet("games")]
    public Task<IActionResult> Games(Guid campaignId) => Send("ListGames", "games", null, ("campaignId", campaignId));

    // For the shared schedule: of every campaign the caller is in. The moments go as they came, the service refuses a wrong window.
    [HttpGet("/schedule/games")]
    public Task<IActionResult> MyGames([FromQuery] string? from, [FromQuery] string? to) => Send("ListMyGames", "games", null, ("from", from), ("to", to));

    [HttpPost("games")]
    public Task<IActionResult> ScheduleGame(Guid campaignId, GameBody body)
        => Send("ScheduleGame", "game", null, ("campaignId", campaignId), ("title", body.Title), ("startsAt", body.StartsAt));

    [HttpPut("/games/{gameId:guid}")]
    public Task<IActionResult> MoveGame(Guid gameId, GameBody body) => Send("MoveGame", "game", null, ("gameId", gameId), ("title", body.Title), ("startsAt", body.StartsAt));

    [HttpPost("/games/{gameId:guid}/cancel")]
    public Task<IActionResult> CancelGame(Guid gameId) => Send("CancelGame", "game", null, ("gameId", gameId));

    [HttpPost("history/entries")]
    public Task<IActionResult> WriteEntry(Guid campaignId, EntryBody body)
        => Send("SaveHistoryEntry", "historyEntry", null, ("campaignId", campaignId), ("text", body.Text), ("isOpen", body.IsOpen));

    [HttpPut("/history-entries/{entryId:guid}")]
    public Task<IActionResult> RewriteEntry(Guid entryId, EntryBody body)
        => Send("SaveHistoryEntry", "historyEntry", null, ("entryId", entryId), ("text", body.Text), ("isOpen", body.IsOpen));

    [HttpDelete("/history-entries/{entryId:guid}")]
    public Task<IActionResult> DeleteEntry(Guid entryId) => Send("DeleteHistoryEntry", null, null, ("entryId", entryId));

    // ---- the discussions: one feed, polls ----

    public record PollBody(string Question, List<string> Options, bool? IsMultiple = null, bool? IsSecret = null, string? ClosesAt = null);
    public record VoteBody(List<Guid> OptionIds);

    [HttpGet("discussion-feed")]
    public Task<IActionResult> Feed(Guid campaignId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => Send("ListCampaignThreads", null, null, ("campaignId", campaignId), ("allChapters", true), ("page", page), ("pageSize", pageSize));

    [HttpPost("/threads/{threadId:guid}/polls")]
    public Task<IActionResult> CreatePoll(Guid threadId, PollBody body)
        => Send("CreatePoll", "poll", null, ("threadId", threadId), ("question", body.Question), ("options", body.Options), ("isMultiple", body.IsMultiple),
            ("isSecret", body.IsSecret), ("closesAt", body.ClosesAt));

    [HttpPut("/polls/{pollId:guid}/vote")]
    public Task<IActionResult> Vote(Guid pollId, VoteBody body) => Send("VotePoll", "poll", null, ("pollId", pollId), ("optionIds", body.OptionIds));

    [HttpPost("/polls/{pollId:guid}/close")]
    public Task<IActionResult> ClosePoll(Guid pollId) => Send("ClosePoll", "poll", null, ("pollId", pollId));

    [HttpDelete("/polls/{pollId:guid}")]
    public Task<IActionResult> DeletePoll(Guid pollId) => Send("DeletePoll", null, null, ("pollId", pollId));

    // ---- quests ----

    [HttpGet("quests")]
    public Task<IActionResult> Quests(Guid campaignId) => Send("ListQuests", "quests", null, ("campaignId", campaignId));

    [HttpPost("quests")]
    public Task<IActionResult> CreateQuest(Guid campaignId, QuestBody body) => SaveQuest(("campaignId", campaignId), body);

    [HttpPut("/quests/{questId:guid}")]
    public Task<IActionResult> UpdateQuest(Guid questId, QuestBody body) => SaveQuest(("questId", questId), body);

    private Task<IActionResult> SaveQuest((string, object?) where, QuestBody body)
        => Send("SaveQuest", "quest", null, where, ("title", body.Title), ("text", body.Text), ("chapterId", body.ChapterId), ("status", body.Status),
            ("goals", body.Goals), ("expectedRevision", body.ExpectedRevision), ("isSolo", body.IsSolo), ("characterId", body.CharacterId),
            ("characterIds", body.CharacterIds), ("rewards", body.Rewards), ("attitudes", body.Attitudes));

    [HttpPut("/quests/{questId:guid}/status")]
    public Task<IActionResult> SetQuestStatus(Guid questId, StatusBody body) => Send("SetQuestStatus", "quest", null, ("questId", questId), ("status", body.Status));

    // For a hero, for some of them, or, with neither named, for the whole campaign.
    [HttpPost("/quests/{questId:guid}/give")]
    public Task<IActionResult> GiveQuest(Guid questId, GiveBody body)
        => Send("GiveQuest", "quest", null, ("questId", questId), ("isSolo", body.IsSolo), ("characterId", body.CharacterId), ("characterIds", body.CharacterIds));

    [HttpPost("/quests/{questId:guid}/goals/{goalId:guid}/deliver")]
    public Task<IActionResult> DeliverQuestItem(Guid questId, Guid goalId) => Send("DeliverQuestItem", "quest", null, ("questId", questId), ("goalId", goalId));

    [HttpPost("/quests/{questId:guid}/complete")]
    public Task<IActionResult> CompleteQuest(Guid questId, CompleteBody body)
        => Send("CompleteQuest", "quest", null, ("questId", questId), ("characterIds", body.CharacterIds), ("stashId", body.StashId));

    [HttpPost("/quests/{questId:guid}/decline")]
    public Task<IActionResult> DeclineQuest(Guid questId) => Send("DeclineQuest", "quest", null, ("questId", questId));

    [HttpPut("/quests/{questId:guid}/goals/{goalId:guid}")]
    public Task<IActionResult> SetQuestGoal(Guid questId, Guid goalId, GoalBody body)
        => Send("SetQuestGoal", "quest", null, ("questId", questId), ("goalId", goalId), ("done", body.Done), ("hidden", body.Hidden));

    [HttpDelete("/quests/{questId:guid}")]
    public Task<IActionResult> DeleteQuest(Guid questId) => Send("DeleteQuest", null, null, ("questId", questId));

    // ---- a check rolled from a chapter's text, away from the table ----

    [HttpPost("check-rolls")]
    public Task<IActionResult> RollCheck(Guid campaignId, RollChapterCheckCommand command)
    {
        command.CampaignId = campaignId;
        return HandleResponse(command);
    }

    // ---- what a member wrote for themselves ----

    [HttpGet("my-notes")]
    public Task<IActionResult> MyNotes(Guid campaignId) => Send("ListMyMaterialNotes", "notes", null, ("campaignId", campaignId));

    [HttpGet("/campaign-cards/{cardId:guid}/my-notes")]
    public Task<IActionResult> CardNotes(Guid cardId) => Send("GetMaterialNotes", null, null, ("cardId", cardId));

    [HttpPut("/campaign-cards/{cardId:guid}/my-notes")]
    public Task<IActionResult> SetCardNote(Guid cardId, TextBody body) => Send("SetMaterialNote", null, null, ("cardId", cardId), ("text", body.Text ?? ""));

    [HttpGet("/chapters/{chapterId:guid}/my-notes")]
    public Task<IActionResult> ChapterNotes(Guid chapterId) => Send("GetMaterialNotes", null, null, ("chapterId", chapterId));

    [HttpPut("/chapters/{chapterId:guid}/my-notes")]
    public Task<IActionResult> SetChapterNote(Guid chapterId, TextBody body) => Send("SetMaterialNote", null, null, ("chapterId", chapterId), ("text", body.Text ?? ""));
}

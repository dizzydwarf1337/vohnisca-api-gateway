using System.Reflection;
using System.Text.Json;
using Application.Commands.User.Campaign.Plan;
using Application.Commands.User.Campaign.Plan.AddPlanStep;
using Application.Commands.User.Campaign.Plan.ClosePlanEpisodesForSession;
using Application.Commands.User.Campaign.Plan.CreatePlan;
using Application.Commands.User.Campaign.Plan.SetPlanCurrentStep;
using Application.Commands.User.Campaign.Plan.SetSessionActivePlan;
using Application.Commands.User.Campaign.Plan.UpdatePlan;
using Application.Commands.User.Campaign.Plan.UpdatePlanStep;
using Application.Interfaces.RpcClients;
using Application.Queries.User.Session.GetCampaignHistory;
using Application.Queries.User.Session.GetCampaignSession;
using Infrastructure.RpcClients;
using Microsoft.Extensions.Logging.Abstractions;
using Newtonsoft.Json;

namespace Tests;

// 08-contract.md §5.3, §8.3: the gateway's half of a plan's session checks (T-02, T-16).
public class PlanTableTests
{
    private static readonly Guid Campaign = Guid.NewGuid();
    private static readonly Guid Open = Guid.NewGuid();
    private static readonly Guid Gm = Guid.NewGuid();
    private static readonly JsonElement Ok = JsonDocument.Parse("""{"plan":{"id":"p"},"sessionPlans":{"activePlan":null},"closed":1}""").RootElement;

    private static T Proxy<T>(Func<MethodInfo?, object?[]?, object?> call) where T : class
    {
        var proxy = DispatchProxy.Create<T, ShopReplayTests.RpcProxy>();
        ((ShopReplayTests.RpcProxy)(object)proxy).Call = call;
        return proxy;
    }

    private static ISessionRpcClient Sessions(string? status, List<SessionSummaryData>? archive = null, Action<GetCampaignHistoryQuery>? sawHistory = null, int? archiveDown = null)
        => Proxy<ISessionRpcClient>((method, args) =>
        {
            if (method!.Name == nameof(ISessionRpcClient.GetCampaignSession))
            {
                Assert.Equal(Campaign, ((GetCampaignSessionQuery)args![0]!).CampaignId);
                var session = status is null ? null : JsonConvert.DeserializeObject<SessionData>(
                    $$"""{"id":"{{Open}}","campaignId":"{{Campaign}}","campaignTitle":"c","gmUserId":"{{Gm}}","gmName":"g","status":"{{status}}","openedAt":"2026-12-17T10:00:00Z","players":[],"log":[]}""");
                return Task.FromResult(RpcResult<CampaignSessionData>.Success(new(session)));
            }
            Assert.Equal(nameof(ISessionRpcClient.GetCampaignHistory), method.Name);
            sawHistory?.Invoke((GetCampaignHistoryQuery)args![0]!);
            if (archiveDown is { } code) return Task.FromResult(RpcResult<CampaignHistoryData>.Failure("down", code));
            return Task.FromResult(RpcResult<CampaignHistoryData>.Success(new(archive ?? [], 0, 0, archive?.Count ?? 0)));
        });

    private static ICampaignRpcClient Campaigns(Action<string, Dictionary<string, object>> saw) => Proxy<ICampaignRpcClient>((method, args) =>
    {
        saw(method!.Name, ((PlanCall)args![0]!).Params);
        return Task.FromResult(RpcResult<JsonElement>.Success(Ok));
    });

    private static ICampaignRpcClient Untouched() => Proxy<ICampaignRpcClient>((m, _) => throw new InvalidOperationException($"{m!.Name} must not be called"));

    private static IUserRpcClient Unlinked() => Proxy<IUserRpcClient>((m, _) => throw new InvalidOperationException($"{m!.Name} must not be called"));

    private static IUserRpcClient Users(Action<object?[]> saw, bool linked = true) => Proxy<IUserRpcClient>((method, args) =>
    {
        Assert.Equal(nameof(IUserRpcClient.LinkGameSession), method!.Name);
        saw(args!);
        return Task.FromResult(linked ? RpcResult<bool>.Success(true) : RpcResult<bool>.Failure("down", 500));
    });

    private static SetSessionActivePlanCommandHandler Choose(ICampaignRpcClient campaign, ISessionRpcClient sessions, IUserRpcClient? users = null)
        => new(campaign, sessions, users ?? Unlinked(), NullLogger<SetSessionActivePlanCommandHandler>.Instance);

    private static JsonElement PlanOf(Guid id) => JsonDocument.Parse("\"" + id + "\"").RootElement;

    private static SessionSummaryData Archived(Guid id, string status) => JsonConvert.DeserializeObject<SessionSummaryData>(
        $$"""{"id":"{{id}}","campaignId":"{{Campaign}}","campaignTitle":"c","gmUserId":"{{Gm}}","gmName":"g","gm":true,"status":"{{status}}","openedAt":"2026-12-17T10:00:00Z","keptGameState":false,"players":[],"diceRolled":0,"fights":0,"log":[]}""")!;

    [Fact]
    public async Task Choosing_a_plan_for_a_session_that_is_not_the_open_one_fails_before_the_campaign_service()
    {
        var result = await Choose(Untouched(), Sessions("live")).Handle(new()
        { CampaignId = Campaign, SessionId = Guid.NewGuid(), Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        Assert.Equal(409, result.StatusCode);
        Assert.StartsWith("session.not_open", result.Error);

        var none = await Choose(Untouched(), Sessions(null)).Handle(new()
        { CampaignId = Campaign, SessionId = Open, Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        Assert.Equal(409, none.StatusCode);
    }

    [Fact]
    public async Task Choosing_a_plan_in_the_lobby_passes_the_session_services_table()
    {
        Dictionary<string, object>? sent = null;
        var result = await Choose(Campaigns((_, p) => sent = p), Sessions("lobby"), Users(_ => { })).Handle(new()
        { CampaignId = Campaign, SessionId = Open, PlanId = PlanOf(Guid.NewGuid()), Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        Assert.True(result.IsSuccess);
        var table = Assert.IsType<Dictionary<string, object>>(sent!["table"]);
        Assert.Equal(Open, table["sessionId"]);
        Assert.Equal(Gm, table["gmUserId"]);
        Assert.Equal("lobby", table["status"]);
    }

    // В10: the schedule marks the session of the plan played when this table's game is played.
    [Fact]
    public async Task A_chosen_plan_links_the_table_to_the_plans_session_in_the_schedule()
    {
        var plan = Guid.NewGuid();
        object?[]? linked = null;
        var result = await Choose(Campaigns((_, _) => { }), Sessions("lobby"), Users(args => linked = args)).Handle(new()
        { CampaignId = Campaign, SessionId = Open, PlanId = PlanOf(plan), Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        Assert.True(result.IsSuccess);
        Assert.Equal(new object?[] { Campaign, plan, Open, "t" }, linked);
    }

    [Fact]
    public async Task A_schedule_that_cannot_link_the_table_does_not_take_the_chosen_plan_back()
    {
        var result = await Choose(Campaigns((_, _) => { }), Sessions("live"), Users(_ => { }, linked: false)).Handle(new()
        { CampaignId = Campaign, SessionId = Open, PlanId = PlanOf(Guid.NewGuid()), Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        Assert.True(result.IsSuccess);
        Assert.Equal(200, result.StatusCode);
        Assert.Equal(JsonValueKind.Object, result.Value!.Value.ValueKind);
    }

    // Review of wave 3: a plan taken off must unlink its scheduled session, or this table's game marks it played.
    [Fact]
    public async Task A_plan_taken_off_unlinks_the_table_from_the_schedule()
    {
        foreach (var plan in new[] { JsonDocument.Parse("null").RootElement, default })
        {
            object?[]? linked = null;
            var off = await Choose(Campaigns((_, _) => { }), Sessions("live"), Users(args => linked = args)).Handle(new()
            { CampaignId = Campaign, SessionId = Open, PlanId = plan, Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
            Assert.True(off.IsSuccess);
            Assert.Equal(new object?[] { Campaign, null, Open, "t" }, linked);
        }
    }

    [Fact]
    public async Task A_plan_refused_by_the_campaign_service_touches_no_schedule()
    {
        var campaigns = Proxy<ICampaignRpcClient>((_, _) => Task.FromResult(RpcResult<JsonElement>.Failure("plan.not-found: No such plan", 404)));
        var refused = await Choose(campaigns, Sessions("live")).Handle(new()
        { CampaignId = Campaign, SessionId = Open, PlanId = PlanOf(Guid.NewGuid()), Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        Assert.False(refused.IsSuccess);
    }

    [Fact]
    public async Task Progress_without_an_open_session_sends_no_table_so_the_service_refuses_it()
    {
        Dictionary<string, object>? sent = null;
        await new SetPlanCurrentStepCommandHandler(Campaigns((_, p) => sent = p), Sessions(null)).Handle(new()
        { CampaignId = Campaign, PlanId = Guid.NewGuid(), ExpectedVersion = 3, Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        Assert.False(sent!.ContainsKey("table"));
        Assert.False(sent.ContainsKey("stepId"));
        Assert.Equal(3, sent["expectedVersion"]);
    }

    [Fact]
    public async Task Closing_the_open_session_is_refused()
    {
        var result = await new ClosePlanEpisodesForSessionCommandHandler(Untouched(), Sessions("live")).Handle(new()
        { CampaignId = Campaign, SessionId = Open, Outcome = "played", Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        Assert.Equal(409, result.StatusCode);
        Assert.StartsWith("session.still_open", result.Error);
    }

    [Theory]
    [InlineData("ended", "played")]
    [InlineData("cancelled", "cancelled")]
    public async Task The_archive_decides_how_a_closed_session_ended_over_the_clients_word(string archived, string outcome)
    {
        var closed = Guid.NewGuid();
        Dictionary<string, object>? sent = null;
        GetCampaignHistoryQuery? asked = null;
        var result = await new ClosePlanEpisodesForSessionCommandHandler(Campaigns((_, p) => sent = p), Sessions(null, [Archived(closed, archived)], q => asked = q)).Handle(new()
        { CampaignId = Campaign, SessionId = closed, Outcome = outcome == "played" ? "cancelled" : "played", Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        Assert.True(result.IsSuccess);
        Assert.Equal(closed, asked!.SessionId);
        Assert.Equal(outcome, sent!["outcome"]);
        Assert.Equal("archive", sent["source"]);
    }

    [Fact]
    public async Task A_session_missing_from_the_archive_needs_the_masters_word()
    {
        var lost = Guid.NewGuid();
        var refused = await new ClosePlanEpisodesForSessionCommandHandler(Untouched(), Sessions(null)).Handle(new()
        { CampaignId = Campaign, SessionId = lost, Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        Assert.Equal(409, refused.StatusCode);
        Assert.StartsWith("session.not_in_archive", refused.Error);

        Dictionary<string, object>? sent = null;
        var manual = await new ClosePlanEpisodesForSessionCommandHandler(Campaigns((_, p) => sent = p), Sessions(null)).Handle(new()
        { CampaignId = Campaign, SessionId = lost, Outcome = "cancelled", Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        Assert.True(manual.IsSuccess);
        Assert.Equal("cancelled", sent!["outcome"]);
        Assert.Equal("manual", sent["source"]);
    }

    [Theory]
    [InlineData(500, 503)]
    [InlineData(403, 403)]
    public async Task An_archive_that_cannot_answer_does_not_take_the_masters_word(int archive, int status)
    {
        var result = await new ClosePlanEpisodesForSessionCommandHandler(Untouched(), Sessions(null, archiveDown: archive)).Handle(new()
        { CampaignId = Campaign, SessionId = Guid.NewGuid(), Outcome = "cancelled", Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        Assert.Equal(status, result.StatusCode);
        Assert.StartsWith("session.archive_unavailable", result.Error);
    }

    // A refusal has no plan: MVC writes it with System.Text.Json, which throws on an empty JsonElement (a 500 for a 409).
    [Fact]
    public async Task A_refused_plan_command_is_written_as_an_answer_not_a_crash()
    {
        var campaigns = Proxy<ICampaignRpcClient>((_, _) => Task.FromResult(RpcResult<JsonElement>.Failure("plan.duplicate_material: The card is already in this list", 409)));
        var result = await new UpdatePlanCommandHandler(campaigns).Handle(new()
        { CampaignId = Campaign, PlanId = Guid.NewGuid(), ExpectedVersion = 1, Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        var json = System.Text.Json.JsonSerializer.Serialize(result, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Contains("\"value\":null", json);
        Assert.Contains("\"statusCode\":409", json);
    }

    [Fact]
    public async Task A_field_left_out_is_not_sent_and_one_sent_as_null_is_sent_as_null()
    {
        Dictionary<string, object>? sent = null;
        var command = System.Text.Json.JsonSerializer.Deserialize<UpdatePlanCommand>("""{"expectedVersion":2,"chapterId":null,"title":"New"}""", new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        command.CampaignId = Campaign; command.PlanId = Guid.NewGuid(); command.Token = "t"; command.IdempotencyKey = Guid.NewGuid().ToString();
        await new UpdatePlanCommandHandler(Campaigns((_, p) => sent = p)).Handle(command, default);

        Assert.False(sent!.ContainsKey("summary"));
        var wire = JsonConvert.SerializeObject(sent, new JsonSerializerSettings { Converters = { new JsonElementConverter() } });
        Assert.Contains("\"chapterId\":null", wire);
        Assert.Contains("\"title\":\"New\"", wire);
        Assert.Contains("\"idempotencyKey\"", wire);
    }

    private static T Body<T>(string json) => System.Text.Json.JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;

    private static string Wire(Dictionary<string, object> sent) => JsonConvert.SerializeObject(sent, new JsonSerializerSettings { Converters = { new JsonElementConverter() } });

    // В2: an ordinary save of a step must keep its chapter section; only an explicit null unlinks it.
    [Fact]
    public async Task A_step_saved_without_its_section_keeps_it_and_a_null_chapter_unlinks_it()
    {
        Dictionary<string, object>? sent = null;
        var plain = Body<UpdatePlanStepCommand>("""{"expectedVersion":2,"title":"Gates"}""");
        plain.CampaignId = Campaign; plain.PlanId = Guid.NewGuid(); plain.StepId = Guid.NewGuid(); plain.Token = "t"; plain.IdempotencyKey = Guid.NewGuid().ToString();
        await new UpdatePlanStepCommandHandler(Campaigns((_, p) => sent = p)).Handle(plain, default);
        Assert.False(sent!.ContainsKey("chapterId"));
        Assert.False(sent.ContainsKey("chapterHeading"));
        Assert.False(sent.ContainsKey("chapterHeadingIndex"));

        var unlink = Body<UpdatePlanStepCommand>("""{"expectedVersion":3,"chapterId":null}""");
        unlink.CampaignId = Campaign; unlink.PlanId = Guid.NewGuid(); unlink.StepId = Guid.NewGuid(); unlink.Token = "t"; unlink.IdempotencyKey = Guid.NewGuid().ToString();
        await new UpdatePlanStepCommandHandler(Campaigns((_, p) => sent = p)).Handle(unlink, default);
        Assert.Contains("\"chapterId\":null", Wire(sent));
        Assert.False(sent.ContainsKey("chapterHeading"));
    }

    [Fact]
    public async Task A_steps_section_goes_to_the_service_and_comes_back_in_the_plan()
    {
        var chapter = Guid.NewGuid();
        Dictionary<string, object>? sent = null;
        var plan = JsonDocument.Parse($$$"""{"plan":{"id":"p","steps":[{"id":"s","chapterId":"{{{chapter}}}","chapterHeading":"Gates","chapterHeadingIndex":1}]}}""").RootElement;
        var campaigns = Proxy<ICampaignRpcClient>((_, args) =>
        {
            sent = ((PlanCall)args![0]!).Params;
            return Task.FromResult(RpcResult<JsonElement>.Success(plan));
        });
        var command = Body<AddPlanStepCommand>($$"""{"expectedVersion":1,"title":"Gates","chapterId":"{{chapter}}","chapterHeading":"Gates","chapterHeadingIndex":1}""");
        command.CampaignId = Campaign; command.PlanId = Guid.NewGuid(); command.Token = "t"; command.IdempotencyKey = Guid.NewGuid().ToString();
        var result = await new AddPlanStepCommandHandler(campaigns).Handle(command, default);

        var wire = Wire(sent!);
        Assert.Contains($"\"chapterId\":\"{chapter}\"", wire);
        Assert.Contains("\"chapterHeading\":\"Gates\"", wire);
        Assert.Contains("\"chapterHeadingIndex\":1", wire);
        var step = result.Value!.Value.GetProperty("steps")[0];
        Assert.Equal(chapter.ToString(), step.GetProperty("chapterId").GetString());
        Assert.Equal("Gates", step.GetProperty("chapterHeading").GetString());
        Assert.Equal(1, step.GetProperty("chapterHeadingIndex").GetInt32());
    }

    [Fact]
    public async Task A_plan_from_a_chapter_names_the_chapter_to_the_service()
    {
        var chapter = Guid.NewGuid();
        Dictionary<string, object>? sent = null;
        var command = Body<CreatePlanCommand>($$"""{"title":"Night","stepsFromChapter":"{{chapter}}"}""");
        command.CampaignId = Campaign; command.Token = "t"; command.IdempotencyKey = Guid.NewGuid().ToString();
        await new CreatePlanCommandHandler(Campaigns((_, p) => sent = p)).Handle(command, default);
        Assert.Contains($"\"stepsFromChapter\":\"{chapter}\"", Wire(sent!));

        var plain = Body<CreatePlanCommand>("""{"title":"Night"}""");
        plain.CampaignId = Campaign; plain.Token = "t"; plain.IdempotencyKey = Guid.NewGuid().ToString();
        await new CreatePlanCommandHandler(Campaigns((_, p) => sent = p)).Handle(plain, default);
        Assert.False(sent!.ContainsKey("stepsFromChapter"));
    }
}

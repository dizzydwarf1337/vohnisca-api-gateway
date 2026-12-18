using System.Reflection;
using System.Text.Json;
using Application.Commands.User.Campaign.Plan;
using Application.Commands.User.Campaign.Plan.ClosePlanEpisodesForSession;
using Application.Commands.User.Campaign.Plan.SetPlanCurrentStep;
using Application.Commands.User.Campaign.Plan.SetSessionActivePlan;
using Application.Commands.User.Campaign.Plan.UpdatePlan;
using Application.Interfaces.RpcClients;
using Application.Queries.User.Session.GetCampaignHistory;
using Application.Queries.User.Session.GetCampaignSession;
using Infrastructure.RpcClients;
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

    private static SessionSummaryData Archived(Guid id, string status) => JsonConvert.DeserializeObject<SessionSummaryData>(
        $$"""{"id":"{{id}}","campaignId":"{{Campaign}}","campaignTitle":"c","gmUserId":"{{Gm}}","gmName":"g","gm":true,"status":"{{status}}","openedAt":"2026-12-17T10:00:00Z","keptGameState":false,"players":[],"diceRolled":0,"fights":0,"log":[]}""")!;

    [Fact]
    public async Task Choosing_a_plan_for_a_session_that_is_not_the_open_one_fails_before_the_campaign_service()
    {
        var result = await new SetSessionActivePlanCommandHandler(Untouched(), Sessions("live")).Handle(new()
        { CampaignId = Campaign, SessionId = Guid.NewGuid(), Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        Assert.Equal(409, result.StatusCode);
        Assert.StartsWith("session.not_open", result.Error);

        var none = await new SetSessionActivePlanCommandHandler(Untouched(), Sessions(null)).Handle(new()
        { CampaignId = Campaign, SessionId = Open, Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        Assert.Equal(409, none.StatusCode);
    }

    [Fact]
    public async Task Choosing_a_plan_in_the_lobby_passes_the_session_services_table()
    {
        Dictionary<string, object>? sent = null;
        var result = await new SetSessionActivePlanCommandHandler(Campaigns((_, p) => sent = p), Sessions("lobby")).Handle(new()
        { CampaignId = Campaign, SessionId = Open, PlanId = JsonDocument.Parse("\"" + Guid.NewGuid() + "\"").RootElement, Token = "t", IdempotencyKey = Guid.NewGuid().ToString() }, default);
        Assert.True(result.IsSuccess);
        var table = Assert.IsType<Dictionary<string, object>>(sent!["table"]);
        Assert.Equal(Open, table["sessionId"]);
        Assert.Equal(Gm, table["gmUserId"]);
        Assert.Equal("lobby", table["status"]);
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
}

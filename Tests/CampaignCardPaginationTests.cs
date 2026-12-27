using System.Reflection;
using System.Text.Json;
using Application.Interfaces.RpcClients;
using Application.Queries.User.Campaign.Card.ListCampaignCards;
using Microsoft.Extensions.Logging.Abstractions;

namespace Tests;

public class CampaignCardPaginationTests
{
    // Without a language the search is the campaign's own.
    private static readonly IWorkshopRpcClient NoWorkshop = Unasked();

    private static IWorkshopRpcClient Unasked()
    {
        var client = DispatchProxy.Create<IWorkshopRpcClient, ShopReplayTests.RpcProxy>();
        ((ShopReplayTests.RpcProxy)(object)client).Call = (method, _) => throw new InvalidOperationException($"{method!.Name} must not be called");
        return client;
    }

    [Fact]
    public async Task Without_paged_every_card_comes_whatever_page_is_asked_for()
    {
        var pages = new List<int>();
        var client = DispatchProxy.Create<ICampaignRpcClient, ShopReplayTests.RpcProxy>();
        ((ShopReplayTests.RpcProxy)(object)client).Call = (_, args) =>
        {
            pages.Add((int)args![4]!);
            var card = JsonSerializer.Deserialize<CardsResponse>($$"""{"items":[{"id":"card-{{args[4]}}"}]}""", new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
            return Task.FromResult(RpcResult<CardsResponse>.Success(card with { HasNextPage = pages.Count < 3 }));
        };
        var response = await new ListCampaignCardsQueryHandler(client, NoWorkshop, NullLogger<ListCampaignCardsQueryHandler>.Instance)
            .Handle(new ListCampaignCardsQuery { CampaignId = Guid.NewGuid(), Page = 2, PageSize = 1, Token = "t" }, default);
        Assert.Equal([1, 2, 3], pages);
        Assert.Equal(["card-1", "card-2", "card-3"], Assert.IsType<List<CampaignCardData>>(response.Value).Select(c => c.Id));
    }

    [Fact]
    public async Task Cards_forward_one_page_with_filters()
    {
        var campaign = Guid.NewGuid();
        var request = new ListCampaignCardsQuery
        {
            CampaignId = campaign, Kind = "npc", ChapterId = null, AllChapters = false,
            Page = 3, PageSize = 12, Paged = true, Search = "Crypt", Visibility = "private",
            Roles = ["bestiary"], CreatureTypes = ["undead"], ChallengeRatings = [0.25, 2],
            ItemMode = "items", ContainerId = null, FilterContainer = true, Token = "owner-token"
        };
        var payload = JsonSerializer.Deserialize<CardsResponse>("""
            {"items":[{"id":"npc","kind":"npc","title":"Crypt guard","refData":{"item":{"attacks":[{"name":"Bite"}]}}}],
             "page":3,"pageSize":12,"total":37,"pagesCount":4,"hasNextPage":true}
            """, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        var calls = 0;
        var client = DispatchProxy.Create<ICampaignRpcClient, ShopReplayTests.RpcProxy>();
        ((ShopReplayTests.RpcProxy)(object)client).Call = (method, args) =>
        {
            calls++;
            Assert.Equal("ListCampaignCards", method!.Name);
            Assert.Equal(campaign, args![0]);
            Assert.Equal("npc", args[1]);
            Assert.Null(args[2]);
            Assert.Equal(false, args[3]);
            Assert.Equal(3, args[4]);
            Assert.Equal(12, args[5]);
            Assert.Equal("owner-token", args[6]);
            var filters = Assert.IsType<Dictionary<string, object>>(args[7]);
            Assert.Equal("Crypt", filters["search"]);
            Assert.Equal("private", filters["visibility"]);
            Assert.Equal(new[] { "bestiary" }, Assert.IsType<string[]>(filters["roles"]));
            Assert.Equal(new[] { "undead" }, Assert.IsType<string[]>(filters["creatureTypes"]));
            Assert.Equal(new[] { 0.25, 2 }, Assert.IsType<double[]>(filters["challengeRatings"]));
            Assert.Equal("items", filters["itemMode"]);
            Assert.True(filters.ContainsKey("containerId"));
            Assert.Null(filters["containerId"]);
            return Task.FromResult(RpcResult<CardsResponse>.Success(payload));
        };
        var response = await new ListCampaignCardsQueryHandler(client, NoWorkshop, NullLogger<ListCampaignCardsQueryHandler>.Instance).Handle(request, default);
        Assert.True(response.IsSuccess);
        Assert.Equal(1, calls);
        var http = JsonSerializer.SerializeToElement(response.Value, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Equal(3, http.GetProperty("page").GetInt32());
        Assert.Equal(12, http.GetProperty("pageSize").GetInt32());
        Assert.Equal(37, http.GetProperty("total").GetInt32());
        Assert.Equal(4, http.GetProperty("pagesCount").GetInt32());
        Assert.True(http.GetProperty("hasNextPage").GetBoolean());
        var items = http.GetProperty("items");
        Assert.Equal(JsonValueKind.Array, items.ValueKind);
        Assert.Equal("Bite", items[0].GetProperty("refData").GetProperty("item").GetProperty("attacks")[0].GetProperty("name").GetString());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Container_filter_distinguishes_absence_and_specific_parent(bool specified)
    {
        var parent = Guid.NewGuid();
        var request = new ListCampaignCardsQuery { CampaignId = Guid.NewGuid(), ContainerId = parent, FilterContainer = specified };
        var client = DispatchProxy.Create<ICampaignRpcClient, ShopReplayTests.RpcProxy>();
        ((ShopReplayTests.RpcProxy)(object)client).Call = (_, args) =>
        {
            var filters = Assert.IsType<Dictionary<string, object>>(args![7]);
            Assert.Equal(specified, filters.ContainsKey("containerId"));
            if (specified) Assert.Equal(parent, filters["containerId"]);
            return Task.FromResult(RpcResult<CardsResponse>.Success(new([])));
        };
        await new ListCampaignCardsQueryHandler(client, NoWorkshop, NullLogger<ListCampaignCardsQueryHandler>.Instance).Handle(request, default);
    }

    [Fact]
    public void Filter_constraints_accept_fractional_cr_and_reject_invalid_values()
    {
        var validator = new ListCampaignCardsQueryValidator();
        var request = new ListCampaignCardsQuery { CampaignId = Guid.NewGuid(), ChallengeRatings = [0, 0.125, 0.25, 100] };
        Assert.True(validator.Validate(request).IsValid);
        request.PageSize = 101;
        request.Page = 0;
        request.Search = new string('x', 201);
        request.Visibility = "hidden";
        request.Roles = ["unknown"];
        request.CreatureTypes = [new string('x', 81)];
        request.ChallengeRatings = [double.NaN, -1, 101];
        request.ItemMode = "everything";
        var failures = validator.Validate(request).Errors.Select(x => x.PropertyName).ToArray();
        foreach (var name in new[] { "PageSize", "Page", "Search", "Visibility", "Roles[0]", "CreatureTypes[0]", "ChallengeRatings[0]", "ChallengeRatings[1]", "ChallengeRatings[2]", "ItemMode" })
            Assert.Contains(name, failures);
    }
}

using Application.Queries.User.Campaign.History.ListCampaignHistory;

namespace Tests;

public class CampaignHistoryKindTests
{
    private static readonly ListCampaignHistoryQueryValidator Validator = new();

    // Literals copied from App\Enums\HistoryKind on the campaign service: reading HistoryKinds.All here
    // would let the gateway's list fall behind again unnoticed.
    [Theory]
    [InlineData("card-attached")]
    [InlineData("card-detached")]
    [InlineData("item-found")]
    [InlineData("item-given")]
    [InlineData("item-returned")]
    [InlineData("item-taken-back")]
    [InlineData("item-delivered")]
    [InlineData("item-identified")]
    [InlineData("curse-revealed")]
    [InlineData("item-dropped")]
    [InlineData("purchase")]
    [InlineData("sale")]
    [InlineData("deal")]
    [InlineData("service-done")]
    [InlineData("haggle")]
    [InlineData("hero-transfer")]
    [InlineData("coins-added")]
    [InlineData("coins-spent")]
    [InlineData("revealed")]
    [InlineData("approval-requested")]
    [InlineData("approval-granted")]
    [InlineData("approval-rejected")]
    [InlineData("transfer-pending")]
    [InlineData("transfer-failed")]
    [InlineData("transfer-done")]
    [InlineData("level-granted")]
    [InlineData("character-released")]
    [InlineData("character-admitted")]
    [InlineData("character-rejected")]
    [InlineData("chapter-opened")]
    [InlineData("quest-opened")]
    [InlineData("quest-done")]
    [InlineData("quest-failed")]
    [InlineData("quest-declined")]
    [InlineData("npc-died")]
    [InlineData("npc-revived")]
    [InlineData("game-scheduled")]
    [InlineData("game-moved")]
    [InlineData("game-cancelled")]
    [InlineData("member-joined")]
    [InlineData("master-entry")]
    public void Every_kind_the_campaign_service_writes_filters_the_chronicle(string kind)
        => Assert.True(Validator.Validate(Query(kind)).IsValid);

    [Fact]
    public void No_kind_is_every_kind_and_an_unknown_one_is_refused()
    {
        Assert.True(Validator.Validate(Query(null)).IsValid);
        Assert.False(Validator.Validate(Query("unknown")).IsValid);
    }

    private static ListCampaignHistoryQuery Query(string? kind) => new() { CampaignId = Guid.NewGuid(), Kind = kind };
}

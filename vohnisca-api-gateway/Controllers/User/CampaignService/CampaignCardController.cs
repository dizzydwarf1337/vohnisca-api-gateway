using Application.Commands.User.Campaign.Card.CreateItemCard;
using Application.Commands.User.Campaign.Card.CreateNpcCard;
using Application.Commands.User.Campaign.Card.DestroyItemCard;
using Application.Commands.User.Campaign.Card.CopyNpcCard;
using Application.Commands.User.Campaign.Card.GiveItemCardToCharacter;
using Application.Commands.User.Campaign.Card.ResolveItemCard;
using Application.Commands.User.Campaign.Card.ReturnItemCardToStash;
using Application.Commands.User.Campaign.Card.GrantCampaignCardAccess;
using Application.Commands.User.Campaign.Card.MoveItemCard;
using Application.Commands.User.Campaign.Card.PickItemCard;
using Application.Commands.User.Campaign.Card.ReorderCampaignCards;
using Application.Commands.User.Campaign.Card.RevokeCampaignCardAccess;
using Application.Commands.User.Campaign.Card.SaveCardStatBlock;
using Application.Commands.User.Campaign.Card.SetCampaignCardChapter;
using Application.Commands.User.Campaign.Card.SetCampaignCardVisibility;
using Application.Commands.User.Campaign.Card.SetCardSource;
using Application.Commands.User.Campaign.Card.SetItemPickable;
using Application.Commands.User.Campaign.Card.UpdateCampaignCard;
using Application.Queries.User.Campaign.Card.GetCampaignCard;
using Application.Queries.User.Campaign.Card.GetCardStatBlock;
using Application.Queries.User.Campaign.Card.ListCampaignCards;
using Application.Queries.User.Campaign.Card.ListItemCards;
using Application.Queries.User.Campaign.Card.ListSourceUses;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.CampaignService;

// The cards of a campaign: notes that carry a kind (note, npc, item, shop, stash, scene), an optional
// reference to a workshop entry and kind-specific meta.
[Route("campaign-cards")]
public class CampaignCardController : BaseController
{
    [HttpGet]
    [Route("/campaigns/{id:guid}/cards")]
    public async Task<IActionResult> ListCampaignCards(Guid id, [FromQuery] string? kind, [FromQuery] Guid? chapterId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 50, [FromQuery] bool paged = false,
        [FromQuery] string? search = null, [FromQuery] string? visibility = null,
        [FromQuery(Name = "roles[]")] string[]? roles = null,
        [FromQuery(Name = "creatureTypes[]")] string[]? creatureTypes = null,
        [FromQuery(Name = "challengeRatings[]")] double[]? challengeRatings = null,
        [FromQuery] string? itemMode = null, [FromQuery] Guid? containerId = null)
    {
        if (id == Guid.Empty)
            return BadRequest();

        // The query key tells a chapter filter given as null (the campaign's own cards) from no filter
        // at all (every card of the campaign), so it cannot be derived from the bound value alone.
        return await HandleResponse(new ListCampaignCardsQuery
        {
            CampaignId = id, Kind = kind, ChapterId = chapterId,
            AllChapters = !Request.Query.ContainsKey("chapterId"), Page = page, PageSize = pageSize,
            Paged = paged, Search = search, Locale = Locale, Visibility = visibility, Roles = roles,
            CreatureTypes = creatureTypes, ChallengeRatings = challengeRatings, ItemMode = itemMode,
            ContainerId = containerId, FilterContainer = Request.Query.ContainsKey("containerId")
        });
    }

    // A card that points at a workshop NPC (the entity is the workshop's, the card is the campaign's).
    [HttpPost]
    [Route("/campaigns/{id:guid}/npc-cards")]
    public async Task<IActionResult> CreateNpcCard(Guid id, CreateNpcCardCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.CampaignId = id;

        return await HandleResponse(command);
    }

    [HttpPost]
    [Route("/campaign-npc-cards/{id:guid}/copy")]
    public async Task<IActionResult> CopyNpcCard(Guid id, CopyNpcCardCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.CardId = id;

        return await HandleResponse(command);
    }

    // The item cards as a tree: a container (bag, sack, chest, loot) carries its contents in Children.
    [HttpGet]
    [Route("/campaigns/{id:guid}/item-cards")]
    public async Task<IActionResult> ListItemCards(Guid id, [FromQuery] Guid? chapterId, [FromQuery] Guid? containerId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        if (id == Guid.Empty)
            return BadRequest();

        return await HandleResponse(new ListItemCardsQuery
        { CampaignId = id, ChapterId = chapterId, ContainerId = containerId, Page = page, PageSize = pageSize });
    }

    // An instance of a workshop item type: the type is the workshop's, the instance is the campaign's.
    [HttpPost]
    [Route("/campaigns/{id:guid}/item-cards")]
    public async Task<IActionResult> CreateItemCard(Guid id, CreateItemCardCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.CampaignId = id;

        return await HandleResponse(command);
    }

    [HttpPut("{id:guid}/source")]
    public Task<IActionResult> SetCardSource(Guid id, SetCardSourceCommand command)
    {
        command.CardId = id;
        return HandleResponse(command);
    }

    // The stat block of an NPC card, edited from the card: saving somebody else's creature makes a copy of one's own.
    [HttpGet("{id:guid}/stat-block")]
    public Task<IActionResult> GetStatBlock(Guid id) => HandleResponse(new GetCardStatBlockQuery { CardId = id, Locale = Locale });

    [HttpPut("{id:guid}/stat-block")]
    public Task<IActionResult> SaveStatBlock(Guid id, SaveCardStatBlockCommand command)
    {
        command.CardId = id;
        command.Locale = Locale;
        return HandleResponse(command);
    }

    // The cards of a workshop entry the user may see, and how many others there are.
    [HttpGet("/sources/{refId:guid}/uses")]
    public Task<IActionResult> ListSourceUses(Guid refId) => HandleResponse(new ListSourceUsesQuery { RefId = refId });

    [HttpPost]
    [Route("/campaign-item-cards/{id:guid}/move")]
    public async Task<IActionResult> MoveItemCard(Guid id, MoveItemCardCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.CardId = id;

        return await HandleResponse(command);
    }

    // The game master hands an item to a character; the pick closes for everybody.
    [HttpPost]
    [Route("/campaign-item-cards/{id:guid}/give")]
    public async Task<IActionResult> GiveItemCardToCharacter(Guid id, GiveItemCardToCharacterCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.CardId = id;

        if (command.Targets is { } targets)
            return await HandleResponse(new Application.Commands.User.Campaign.Item.SendItem.SendItemCommand
            { Method = "GiveItem", Answer = "card", Parameters = new() { ["cardId"] = id, ["targets"] = targets } });
        return await HandleResponse(command);
    }

    // I-03: a card of a tracked item from before instances made into its instances.
    [HttpPost]
    [Route("/campaign-item-cards/{id:guid}/resolve")]
    public async Task<IActionResult> ResolveItemCard(Guid id, ResolveItemCardCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.CardId = id;

        return await HandleResponse(command);
    }

    // An item a character holds goes back to its stash: the holder's player or the campaign's master.
    [HttpPost]
    [Route("/campaign-item-cards/{id:guid}/return")]
    public async Task<IActionResult> ReturnItemCardToStash(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest();

        return await HandleResponse(new ReturnItemCardToStashCommand { CardId = id });
    }

    // I-03: the item in the card destroyed (the card itself isn't deleted).
    [HttpPost]
    [Route("/campaign-item-cards/{id:guid}/destroy")]
    public async Task<IActionResult> DestroyItemCard(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest();

        return await HandleResponse(new DestroyItemCardCommand { CardId = id });
    }

    // Who the master leaves the item open to; an empty list closes the pick.
    [HttpPut]
    [Route("/campaign-item-cards/{id:guid}/pickable")]
    public async Task<IActionResult> SetItemPickable(Guid id, SetItemPickableCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.CardId = id;

        return await HandleResponse(command);
    }

    // A player picks the item for their own character: the gateway checks the ownership (the campaign
    // service cannot see characters) and hands it the checked characterId.
    [HttpPost]
    [Route("/campaign-item-cards/{id:guid}/pick")]
    public async Task<IActionResult> PickItemCard(Guid id, PickItemCardCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.CardId = id;

        return await HandleResponse(command);
    }

    [HttpGet]
    [Route("{id:guid}")]
    public async Task<IActionResult> GetCampaignCard(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest();

        return await HandleResponse(new GetCampaignCardQuery { CardId = id });
    }

    [HttpPut]
    [Route("{id:guid}")]
    public async Task<IActionResult> UpdateCampaignCard(Guid id, UpdateCampaignCardCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.CardId = id;

        return await HandleResponse(command);
    }

    [HttpPut]
    [Route("{id:guid}/visibility")]
    public async Task<IActionResult> SetCampaignCardVisibility(Guid id, SetCampaignCardVisibilityCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.CardId = id;

        return await HandleResponse(command);
    }

    // Filing a card under a chapter or taking it back to the campaign itself (a null chapterId unbinds).
    [HttpPut]
    [Route("{id:guid}/chapter")]
    public async Task<IActionResult> SetCampaignCardChapter(Guid id, SetCampaignCardChapterCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.CardId = id;

        return await HandleResponse(command);
    }

    [HttpPost]
    [Route("{id:guid}/access")]
    public async Task<IActionResult> GrantCampaignCardAccess(Guid id, GrantCampaignCardAccessCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.CardId = id;

        return await HandleResponse(command);
    }

    [HttpDelete]
    [Route("{id:guid}/access/{userId:guid}")]
    public async Task<IActionResult> RevokeCampaignCardAccess(Guid id, Guid userId)
    {
        if (id == Guid.Empty || userId == Guid.Empty)
            return BadRequest();

        return await HandleResponse(new RevokeCampaignCardAccessCommand { CardId = id, TargetUserId = userId });
    }

    [HttpPut]
    [Route("/campaigns/{id:guid}/cards/reorder")]
    public async Task<IActionResult> ReorderCampaignCards(Guid id, ReorderCampaignCardsCommand command)
    {
        if (id == Guid.Empty || command is null)
            return BadRequest();

        command.CampaignId = id;

        return await HandleResponse(command);
    }
}

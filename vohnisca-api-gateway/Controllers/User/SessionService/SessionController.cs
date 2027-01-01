using Application.Commands.User.Session.SetHeroicOnFailure;
using Application.Commands.User.Session.SetManySlotsATurn;
using Application.Commands.User.Session.SetPlayersDraw;
using Application.Commands.User.Session.SetNeeds;
using Application.Commands.User.Session.SetPortions;
using Application.Commands.User.Session.GiveTurn;
using Application.Commands.User.Session.RestoreTurn;
using System.Text.Json;
using Application.Queries.User.Campaign.Card.GetCampaignCard;
using Application.Queries.User.Campaign.Image.GetCampaignImage;
using Application.Queries.User.Workshop;
using vohnisca_api_gateway.Core.Requests;
using Application.Commands.User.Session.SetBreakableWalls;
using Application.Commands.User.Session.SetWallPiece;
using Application.Commands.User.Session.SetObjectToughness;
using Application.Commands.User.Session.SetTimeScale;
using Application.Commands.User.Session.PassTime;
using Application.Commands.User.Session.TimeCondition;
using Application.Commands.User.Session.CancelTimer;
using Application.Commands.User.Session.SetSceneVision;
using Application.Commands.User.Session.SetVisionGroups;
using Application.Commands.User.Session.SetTokenLight;
using Application.Commands.User.Session.PlaceSceneDoor;
using Application.Commands.User.Session.SetSceneLock;
using Application.Commands.User.Session.SetContainerContents;
using Application.Commands.User.Session.UseDoor;
using Application.Commands.User.Session.OpenContainer;
using Application.Commands.User.Session.TakeFromContainer;
using Application.Commands.User.Session.PutIntoContainer;
using Application.Commands.User.Session.UnlockLock;
using Application.Commands.User.Session.GatherSpill;
using Application.Commands.User.Session.IgniteSceneTerrain;
using Application.Commands.User.Session.SetSceneWalls;
using Application.Queries.User.Session.GetEffectInfo;
using Application.Queries.User.Session.GetPartySheet;
using Application.Queries.User.Session.GetSpellInfo;
using Application.Queries.User.Session.GetItemInfo;
using Application.Commands.User.Session.SetLongRest;
using Application.Commands.User.Session.EquipSessionItem;
using Application.Commands.User.Session.UnequipSessionItem;
using Application.Commands.User.Session.DropItem;
using Application.Commands.User.Session.UseItemCharges;
using Application.Commands.User.Session.ResolveLastCharge;
using Application.Commands.User.Session.PickUpItem;
using Application.Commands.User.Session.UseItem;
using Application.Commands.User.Session.ThrowItem;
using Application.Commands.User.Session.AddSceneTerrain;
using Application.Commands.User.Session.UpdateSceneTerrain;
using Application.Commands.User.Session.RemoveSceneTerrain;
using Application.Queries.User.Session.GetEncounter;
using Application.Commands.User.Session.StartCombat;
using Application.Commands.User.Session.JoinCombat;
using Application.Commands.User.Session.RemoveCombatant;
using Application.Commands.User.Session.SetInitiative;
using Application.Commands.User.Session.EndTurn;
using Application.Commands.User.Session.EndCombat;
using Application.Commands.User.Session.SetSpent;
using Application.Commands.User.Session.Dash;
using Application.Commands.User.Session.GiveCondition;
using Application.Commands.User.Session.SetHeroicInspiration;
using Application.Commands.User.Session.GiveHeroicInspiration;
using Application.Commands.User.Session.DecideHeroicInspiration;
using Application.Commands.User.Session.AnswerReaction;
using Application.Commands.User.Session.StopMove;
using Application.Commands.User.Session.RecoverAmmunition;
using Application.Commands.User.Session.GiveAway;
using Application.Commands.User.Session.ReadyAction;
using Application.Commands.User.Session.TriggerReady;
using Application.Commands.User.Session.ReadySpell;
using Application.Commands.User.Session.Search;
using Application.Commands.User.Session.Study;
using Application.Commands.User.Session.Utilize;
using Application.Commands.User.Session.Influence;
using Application.Commands.User.Session.ResolveInfluence;
using Application.Commands.User.Session.AnnounceSpell;
using Application.Commands.User.Session.Attack;
using Application.Commands.User.Session.CastSpell;
using Application.Commands.User.Session.PreviewAim;
using Application.Commands.User.Session.PreviewCast;
using Application.Commands.User.Session.UseFeature;
using Application.Commands.User.Session.UseOngoingAction;
using Application.Commands.User.Session.EndNpcConcentration;
using Application.Commands.User.Session.UseNpcAction;
using Application.Commands.User.Session.UseItemCapability;
using Application.Commands.User.Session.SetRestChoices;
using Application.Commands.User.Session.DismissEntity;
using Application.Commands.User.Session.SubmergeSceneToken;
using Application.Commands.User.Session.TouchMarker;
using Application.Commands.User.Session.UseRemedy;
using Application.Commands.User.Session.UseAid;
using Application.Commands.User.Session.AttackOdds;
using Application.Queries.User.Session.ListConditions;
using Application.Commands.User.Session.RevertForm;
using Application.Queries.User.Session.ListActionTemplates;
using Application.Queries.User.Session.ListTemplates;
using Application.Commands.User.Session.SetShortRest;
using Application.Commands.User.Session.TakeLongRest;
using Application.Queries.User.Session.GetDiceRolls;
using Application.Commands.User.Session.RollDice;
using Application.Commands.User.Session.RollCheck;
using Application.Queries.User.Session.GetScene;
using Application.Queries.User.Session.GetDrawing;
using Application.Queries.User.Session.GetLeftLevels;
using Application.Commands.User.Session.SetScene;
using Application.Commands.User.Session.SetSceneFog;
using Application.Commands.User.Session.SetSceneFreePlacement;
using Application.Commands.User.Session.AssignNpcController;
using Application.Commands.User.Session.ResolveGmChoice;
using Application.Commands.User.Session.LoadMapLevel;
using Application.Commands.User.Session.ReturnToScene;
using Application.Commands.User.Session.RemoveLeftScene;
using Application.Commands.User.Session.SaveSceneToMap;
using Application.Commands.User.Session.PlaceWorkshopNpc;
using Application.Commands.User.Session.RevealSceneCells;
using Application.Commands.User.Session.AddSceneToken;
using Application.Commands.User.Session.UpdateSceneToken;
using Application.Commands.User.Session.DestroySceneItem;
using Application.Commands.User.Session.RemoveSceneToken;
using Application.Commands.User.Session.RemoveSceneArea;
using Application.Commands.User.Session.AddScenePicture;
using Application.Commands.User.Session.UpdateScenePicture;
using Application.Commands.User.Session.RemoveScenePicture;
using Application.Commands.User.Session.CopyScenePicture;
using Application.Commands.User.Session.AddSceneDecor;
using Application.Commands.User.Session.UpdateSceneDecor;
using Application.Commands.User.Session.RemoveSceneDecor;
using Application.Commands.User.Session.SearchDecor;
using Application.Commands.User.Session.SettleDecor;
using Application.Commands.User.Session.LightDecor;
using Application.Commands.User.Session.TakeCombatAction;
using Application.Commands.User.Session.MoveSceneToken;
using Application.Commands.User.Session.PlaceReturn;
using Application.Commands.User.Session.ApplySessionAction;
using Application.Commands.User.Session.EndSession;
using Application.Commands.User.Session.JoinSession;
using Application.Commands.User.Session.LeaveSession;
using Application.Commands.User.Session.RemoveSessionPlayer;
using Application.Commands.User.Session.PlaceHero;
using Application.Commands.User.Session.OpenSession;
using Application.Commands.User.Session.SetSessionReady;
using Application.Commands.User.Session.StartSession;
using Application.Commands.User.Session.SetSessionJoinable;
using Application.Queries.User.Session.GetCampaignSession;
using Application.Queries.User.Session.GetSession;
using Application.Queries.User.Session.ListMySessions;
using Application.Queries.User.Session.GetSessionDashboard;
using Application.Queries.User.Session.GetCampaignHistory;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.SessionService;

// Game sessions of a campaign. Live updates come over the session hub (/hubs/session,
// proxied to the session service).
[Route("")]
public class SessionController : BaseController
{
    [HttpGet]
    [Route("campaigns/{campaignId:guid}/session")]
    public Task<IActionResult> GetCampaignSession(Guid campaignId)
        => HandleResponse(new GetCampaignSessionQuery { CampaignId = campaignId });

    [HttpGet]
    [Route("campaigns/{campaignId:guid}/sessions")]
    public Task<IActionResult> GetCampaignHistory(Guid campaignId, [FromQuery] int? take, [FromQuery] int? skip)
        => HandleResponse(new GetCampaignHistoryQuery { CampaignId = campaignId, Take = take, Skip = skip });

    [HttpPost]
    [Route("campaigns/{campaignId:guid}/session")]
    public Task<IActionResult> OpenSession(Guid campaignId)
        => HandleResponse(new OpenSessionCommand { CampaignId = campaignId });

    [HttpGet]
    [Route("sessions/my")]
    public Task<IActionResult> ListMySessions()
        => HandleResponse(new ListMySessionsQuery());

    [HttpGet]
    [Route("sessions/dashboard")]
    public Task<IActionResult> GetSessionDashboard()
        => HandleResponse(new GetSessionDashboardQuery());

    [HttpGet]
    [Route("sessions/{id:guid}")]
    public Task<IActionResult> GetSession(Guid id)
        => HandleResponse(new GetSessionQuery { SessionId = id });

    [HttpGet]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/sheet")]
    public Task<IActionResult> GetPartySheet(Guid id, Guid characterId)
        => HandleResponse(new GetPartySheetQuery { SessionId = id, CharacterId = characterId });

    [HttpPost]
    [Route("sessions/{id:guid}/join")]
    public Task<IActionResult> JoinSession(Guid id, JoinSessionCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/leave")]
    public Task<IActionResult> LeaveSession(Guid id)
        => HandleResponse(new LeaveSessionCommand { SessionId = id });

    [HttpDelete]
    [Route("sessions/{id:guid}/players/{characterId:guid}")]
    public Task<IActionResult> RemoveSessionPlayer(Guid id, Guid characterId)
        => HandleResponse(new RemoveSessionPlayerCommand { SessionId = id, CharacterId = characterId });

    // Taken off again as any other: DELETE sessions/{id}/players/{characterId}.
    [HttpPost]
    [Route("sessions/{id:guid}/heroes")]
    public Task<IActionResult> PlaceHero(Guid id, PlaceHeroCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/ready")]
    public Task<IActionResult> SetSessionReady(Guid id, SetSessionReadyCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    // anyway: without waiting on the players who aren't ready (the GM may start alone).
    [HttpPost]
    [Route("sessions/{id:guid}/start")]
    public Task<IActionResult> StartSession(Guid id, [FromQuery] bool anyway = false)
        => HandleResponse(new StartSessionCommand { SessionId = id, Anyway = anyway });

    [HttpPost]
    [Route("sessions/{id:guid}/joinable")]
    public Task<IActionResult> SetSessionJoinable(Guid id, SetSessionJoinableCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    // I-12: Carrying Capacity Affects Movement (the GM's).
    [HttpPost]
    [Route("sessions/{id:guid}/carrying-affects-movement")]
    public Task<IActionResult> SetCarryingAffectsMovement(Guid id, Application.Commands.User.Session.SetCarryingAffectsMovement.SetCarryingAffectsMovementCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    // F-02: Require Spell Components (the GM's).
    [HttpPost]
    [Route("sessions/{id:guid}/require-spell-components")]
    public Task<IActionResult> SetRequireSpellComponents(Guid id, Application.Commands.User.Session.SetRequireSpellComponents.SetRequireSpellComponentsCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    // When Heroic Inspiration is offered (the GM's).
    [HttpPost]
    [Route("sessions/{id:guid}/heroic-on-failure")]
    public Task<IActionResult> SetHeroicOnFailure(Guid id, SetHeroicOnFailureCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    // How many spell slots a turn (the GM's).
    [HttpPost]
    [Route("sessions/{id:guid}/many-slots-a-turn")]
    public Task<IActionResult> SetManySlotsATurn(Guid id, SetManySlotsATurnCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    // Whether players may draw on the table (the GM's).
    [HttpPost]
    [Route("sessions/{id:guid}/players-draw")]
    public Task<IActionResult> SetPlayersDraw(Guid id, SetPlayersDrawCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    // Hunger and thirst, and plenty of food or water around (the GM's).
    [HttpPost]
    [Route("sessions/{id:guid}/needs")]
    public Task<IActionResult> SetNeeds(Guid id, SetNeedsCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    // What a hero eats and drinks of its own each day.
    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/portions")]
    public Task<IActionResult> SetPortions(Guid id, Guid characterId, SetPortionsCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    // When legendary actions may be taken (the GM's).
    [HttpPost]
    [Route("sessions/{id:guid}/legendary-by-gm")]
    public Task<IActionResult> SetLegendaryByGm(Guid id, Application.Commands.User.Session.SetLegendaryByGm.SetLegendaryByGmCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/actions")]
    public Task<IActionResult> ApplySessionAction(Guid id, Guid characterId, ApplySessionActionCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/end")]
    public Task<IActionResult> EndSession(Guid id, EndSessionCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    // ---- Scene (the map) ----

    [HttpGet]
    [Route("sessions/{id:guid}/scene")]
    public Task<IActionResult> GetScene(Guid id)
        => HandleResponse(new GetSceneQuery { SessionId = id });

    [HttpGet]
    [Route("sessions/{id:guid}/scene/left-levels")]
    public Task<IActionResult> GetLeftLevels(Guid id)
        => HandleResponse(new GetLeftLevelsQuery { SessionId = id });

    [HttpDelete]
    [Route("sessions/{id:guid}/scene/left-levels/{sceneId:guid}")]
    public Task<IActionResult> RemoveLeftScene(Guid id, Guid sceneId)
        => HandleResponse(new RemoveLeftSceneCommand { SessionId = id, SceneId = sceneId });

    // The workshop's maps and NPCs: a map level as the scene, the scene into a map level, a
    // workshop NPC on the map.
    [HttpPost]
    [Route("sessions/{id:guid}/scene/map-level")]
    public Task<IActionResult> LoadMapLevel(Guid id, LoadMapLevelCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/scene/return")]
    public Task<IActionResult> ReturnToScene(Guid id, ReturnToSceneCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/scene/save-to-map")]
    public Task<IActionResult> SaveSceneToMap(Guid id, SaveSceneToMapCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/scene/workshop-npcs")]
    public async Task<IActionResult> PlaceWorkshopNpc(Guid id, PlaceWorkshopNpcCommand command)
    {
        command.SessionId = id;
        (command.Image, command.ImageContentType, command.LibraryImageUrl) = command.CardId is { } card ? await CardPictureAsync(card) : default;
        return await HandleResponse(command);
    }

    // The picture the campaign gave its card. None, or one that can't be had: the creature is placed with its own.
    private async Task<(byte[]? Data, string? Mime, string? Url)> CardPictureAsync(Guid cardId)
    {
        try
        {
            var card = await Send(new GetCampaignCardQuery { CardId = cardId });
            if (card.Value?.Meta is not { ValueKind: JsonValueKind.Object } meta || !meta.TryGetProperty("imageId", out var given)
                || given.ValueKind != JsonValueKind.String || !given.TryGetGuid(out var imageId)) return default;
            var image = await Send(new GetCampaignImageQuery { ImageId = imageId });
            if (image.Value is not { } picture) return default;
            var data = Convert.FromBase64String(picture.Data);
            if (picture.MimeType != "application/vnd.vohnisca.artwork")
            {
                using var stream = new MemoryStream(data);
                return (await GetFileContent.CompressAsync(stream, picture.MimeType, HttpContext.RequestAborted), "image/webp", null);
            }
            if (data.Length != 16) return default;
            var art = await Send(new ResolveImage { ImageId = new Guid(data), Purpose = "reference" });
            return art.Value is { Url: { Length: > 0 } url, Data: null } ? (null, null, url) : default;
        }
        catch (Exception e) when (e is PictureException or FormatException)
        {
            return default;
        }
    }

    [HttpPut]
    [Route("sessions/{id:guid}/scene/walls")]
    public Task<IActionResult> SetSceneWalls(Guid id, SetSceneWallsCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    // ---- Details for the table: a spell, an item ----

    [HttpGet]
    [Route("sessions/{id:guid}/spells/{spellId:guid}")]
    public Task<IActionResult> GetSpellInfo(Guid id, Guid spellId, [FromQuery] Guid? characterId)
        => HandleResponse(new GetSpellInfoQuery { SessionId = id, SpellId = spellId, CharacterId = characterId });

    [HttpGet]
    [Route("sessions/{id:guid}/effects/{sourceId:guid}")]
    public Task<IActionResult> GetEffectInfo(Guid id, Guid sourceId)
        => HandleResponse(new GetEffectInfoQuery { SessionId = id, SourceId = sourceId });

    [HttpGet]
    [Route("sessions/{id:guid}/items/{itemId:guid}")]
    public Task<IActionResult> GetItemInfo(Guid id, Guid itemId)
        => HandleResponse(new GetItemInfoQuery { SessionId = id, ItemId = itemId });

    // Multipart: name, cols, rows, fog, and optionally "file" (the background image).
    [HttpPut]
    [Route("sessions/{id:guid}/scene")]
    public async Task<IActionResult> SetScene(Guid id, [FromForm] string? name, [FromForm] int cols, [FromForm] int rows,
        [FromForm] bool fog, [FromForm] IFormFile? file, [FromForm] bool keepImage = false, [FromForm] Guid? cardId = null,
        [FromForm] bool fresh = false)
    {
        var (bytes, contentType, url) = await PictureAsync(file, "reference");

        return await HandleResponse(new SetSceneCommand
        {
            SessionId = id,
            Name = name ?? string.Empty,
            Cols = cols,
            Rows = rows,
            Fog = fog,
            Image = bytes,
            ImageContentType = contentType,
            LibraryImageUrl = url,
            KeepImage = keepImage,
            CardId = cardId,
            Fresh = fresh,
        });
    }

    [HttpPut]
    [Route("sessions/{id:guid}/scene/fog")]
    public Task<IActionResult> SetSceneFog(Guid id, SetSceneFogCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPut]
    [Route("sessions/{id:guid}/scene/free-placement")]
    public Task<IActionResult> SetSceneFreePlacement(Guid id, SetSceneFreePlacementCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/scene/reveal")]
    public Task<IActionResult> RevealSceneCells(Guid id, RevealSceneCellsCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/scene/tokens")]
    public Task<IActionResult> AddSceneToken(Guid id, AddSceneTokenCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPut]
    [Route("sessions/{id:guid}/scene/tokens/{tokenId:guid}")]
    public Task<IActionResult> UpdateSceneToken(Guid id, Guid tokenId, UpdateSceneTokenCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    // Step 12 (1b): the GM gives an NPC to a character (characterId null: takes it back).
    [HttpPut]
    [Route("sessions/{id:guid}/scene/tokens/{tokenId:guid}/controller")]
    public Task<IActionResult> AssignNpcController(Guid id, Guid tokenId, AssignNpcControllerCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    [HttpDelete]
    [Route("sessions/{id:guid}/scene/tokens/{tokenId:guid}")]
    public Task<IActionResult> RemoveSceneToken(Guid id, Guid tokenId)
        => HandleResponse(new RemoveSceneTokenCommand { SessionId = id, TokenId = tokenId });

    // I-03: a tracked item at the table destroyed, by its instance (token or container content).
    [HttpPost]
    [Route("sessions/{id:guid}/scene/items/{instanceId:guid}/destroy")]
    public Task<IActionResult> DestroySceneItem(Guid id, Guid instanceId)
        => HandleResponse(new DestroySceneItemCommand { SessionId = id, InstanceId = instanceId });

    [HttpDelete]
    [Route("sessions/{id:guid}/scene/areas/{areaId:guid}")]
    public Task<IActionResult> RemoveSceneArea(Guid id, Guid areaId)
        => HandleResponse(new RemoveSceneAreaCommand { SessionId = id, AreaId = areaId });

    [HttpPost]
    [Route("sessions/{id:guid}/scene/tokens/{tokenId:guid}/move")]
    public Task<IActionResult> MoveSceneToken(Guid id, Guid tokenId, MoveSceneTokenCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/scene/tokens/{tokenId:guid}/return")]
    public Task<IActionResult> PlaceReturn(Guid id, Guid tokenId, PlaceReturnCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    // ---- Pictures, decor and lines on the table ----

    // Multipart: "file" or "imageId", x, y, width, height, hidden.
    [HttpPost]
    [Route("sessions/{id:guid}/scene/pictures")]
    public async Task<IActionResult> AddScenePicture(Guid id, [FromForm] double x, [FromForm] double y, [FromForm] double width,
        [FromForm] double height, [FromForm] IFormFile? file, [FromForm] bool hidden = false)
    {
        var (bytes, contentType, url) = await PictureAsync(file, "reference");

        return await HandleResponse(new AddScenePictureCommand
        {
            SessionId = id,
            X = x,
            Y = y,
            Width = width,
            Height = height,
            Hidden = hidden,
            Image = bytes,
            ImageContentType = contentType,
            LibraryImageUrl = url,
        });
    }

    [HttpPut]
    [Route("sessions/{id:guid}/scene/pictures/{pictureId:guid}")]
    public Task<IActionResult> UpdateScenePicture(Guid id, Guid pictureId, UpdateScenePictureCommand command)
    {
        command.SessionId = id;
        command.PictureId = pictureId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/scene/pictures/{pictureId:guid}/copy")]
    public Task<IActionResult> CopyScenePicture(Guid id, Guid pictureId)
        => HandleResponse(new CopyScenePictureCommand { SessionId = id, PictureId = pictureId });

    [HttpDelete]
    [Route("sessions/{id:guid}/scene/pictures/{pictureId:guid}")]
    public Task<IActionResult> RemoveScenePicture(Guid id, Guid pictureId)
        => HandleResponse(new RemoveScenePictureCommand { SessionId = id, PictureId = pictureId });

    [HttpPost]
    [Route("sessions/{id:guid}/scene/decor")]
    public Task<IActionResult> AddSceneDecor(Guid id, AddSceneDecorCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPut]
    [Route("sessions/{id:guid}/scene/decor/{decorId:guid}")]
    public Task<IActionResult> UpdateSceneDecor(Guid id, Guid decorId, UpdateSceneDecorCommand command)
    {
        command.SessionId = id;
        command.DecorId = decorId;
        return HandleResponse(command);
    }

    [HttpDelete]
    [Route("sessions/{id:guid}/scene/decor/{decorId:guid}")]
    public Task<IActionResult> RemoveSceneDecor(Guid id, Guid decorId)
        => HandleResponse(new RemoveSceneDecorCommand { SessionId = id, DecorId = decorId });

    [HttpPost]
    [Route("sessions/{id:guid}/scene/decor/{decorId:guid}/settle")]
    public Task<IActionResult> SettleDecor(Guid id, Guid decorId, SettleDecorCommand command)
    {
        command.SessionId = id;
        command.DecorId = decorId;
        return HandleResponse(command);
    }

    [HttpGet]
    [Route("sessions/{id:guid}/drawing")]
    public Task<IActionResult> GetDrawing(Guid id)
        => HandleResponse(new GetDrawingQuery { SessionId = id });

    // ---- Dice ----

    [HttpGet]
    [Route("sessions/{id:guid}/dice")]
    public Task<IActionResult> GetDiceRolls(Guid id)
        => HandleResponse(new GetDiceRollsQuery { SessionId = id });

    [HttpPost]
    [Route("sessions/{id:guid}/dice")]
    public Task<IActionResult> RollDice(Guid id, RollDiceCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/cast")]
    public Task<IActionResult> CastSpell(Guid id, Guid characterId, CastSpellCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/features/{featureId:guid}/use")]
    public Task<IActionResult> UseFeature(Guid id, Guid characterId, Guid featureId, UseFeatureCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        command.FeatureId = featureId;
        return HandleResponse(command);
    }

    // Step 11: an action a lasting effect gives (Hunter's Mark: move the mark), by the effect's cast.
    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/ongoing/{castId:guid}/actions/{actionId:guid}/use")]
    public Task<IActionResult> UseOngoingAction(Guid id, Guid characterId, Guid castId, Guid actionId, UseOngoingActionCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        command.CastId = castId;
        command.ActionId = actionId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/tokens/{tokenId:guid}/actions/{actionId:guid}/use")]
    public Task<IActionResult> UseNpcAction(Guid id, Guid tokenId, Guid actionId, UseNpcActionCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        command.ActionId = actionId;
        return HandleResponse(command);
    }

    [HttpDelete]
    [Route("sessions/{id:guid}/tokens/{tokenId:guid}/concentration")]
    public Task<IActionResult> EndNpcConcentration(Guid id, Guid tokenId)
        => HandleResponse(new EndNpcConcentrationCommand { SessionId = id, TokenId = tokenId });

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/items/{instanceId:guid}/capabilities/{capabilityId:guid}/use")]
    public Task<IActionResult> UseItemCapability(Guid id, Guid characterId, Guid instanceId, Guid capabilityId, UseItemCapabilityCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        command.InstanceId = instanceId;
        command.CapabilityId = capabilityId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/aim-preview")]
    public Task<IActionResult> PreviewAim(Guid id, Guid characterId, PreviewAimCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/cast-preview")]
    public Task<IActionResult> PreviewCast(Guid id, Guid characterId, PreviewCastCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    [HttpPut]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/rest-choices")]
    public Task<IActionResult> SetRestChoices(Guid id, Guid characterId, SetRestChoicesCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    [HttpGet]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/templates")]
    public Task<IActionResult> ListTemplates(Guid id, Guid characterId, [FromQuery] Guid sourceId, [FromQuery] Guid key,
        [FromQuery] Guid? targetTokenId, [FromQuery] string? search)
        => HandleResponse(new ListTemplatesQuery
        {
            SessionId = id, CharacterId = characterId, SourceId = sourceId, Key = key,
            TargetTokenId = targetTokenId, Search = search, Locale = Locale,
        });

    [HttpGet]
    [Route("sessions/{id:guid}/tokens/{tokenId:guid}/actions/{actionId:guid}/templates")]
    public Task<IActionResult> ListActionTemplates(Guid id, Guid tokenId, Guid actionId, [FromQuery] Guid key,
        [FromQuery] Guid? targetTokenId, [FromQuery] string? search)
        => HandleResponse(new ListActionTemplatesQuery
        {
            SessionId = id, TokenId = tokenId, ActionId = actionId, Key = key, TargetTokenId = targetTokenId, Search = search,
            Locale = Locale,
        });

    [HttpPost]
    [Route("sessions/{id:guid}/tokens/{tokenId:guid}/dismiss")]
    public Task<IActionResult> DismissEntity(Guid id, Guid tokenId)
        => HandleResponse(new DismissEntityCommand { SessionId = id, TokenId = tokenId });

    // bead-touch: a character touches a marker (Delayed Blast Fireball's bead), throwing it at the aim on a success.
    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/tokens/{tokenId:guid}/touch")]
    public Task<IActionResult> TouchMarker(Guid id, Guid characterId, Guid tokenId, TouchMarkerCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        command.MarkerTokenId = tokenId;
        return HandleResponse(command);
    }

    [HttpGet]
    [Route("sessions/{id:guid}/conditions")]
    public Task<IActionResult> ListConditions(Guid id) => HandleResponse(new ListConditionsQuery { SessionId = id });

    [HttpPost]
    [Route("sessions/{id:guid}/tokens/{tokenId:guid}/remedies/{remedyId}")]
    public Task<IActionResult> UseRemedy(Guid id, Guid tokenId, string remedyId)
        => HandleResponse(new UseRemedyCommand { SessionId = id, TokenId = tokenId, RemedyId = remedyId });

    [HttpPost]
    [Route("sessions/{id:guid}/tokens/{actorTokenId:guid}/aid/{aidId}")]
    public Task<IActionResult> UseAid(Guid id, Guid actorTokenId, string aidId, UseAidCommand command)
    {
        command.SessionId = id;
        command.ActorTokenId = actorTokenId;
        command.AidId = aidId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/tokens/{attackerTokenId:guid}/odds")]
    public Task<IActionResult> AttackOdds(Guid id, Guid attackerTokenId, AttackOddsCommand command)
    {
        command.SessionId = id;
        command.AttackerTokenId = attackerTokenId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/form/revert")]
    public Task<IActionResult> RevertForm(Guid id, Guid characterId)
        => HandleResponse(new RevertFormCommand { SessionId = id, CharacterId = characterId });

    [HttpPut]
    [Route("sessions/{id:guid}/rest/short")]
    public Task<IActionResult> SetShortRest(Guid id, SetShortRestCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPut]
    [Route("sessions/{id:guid}/rest/long")]
    public Task<IActionResult> SetLongRest(Guid id, SetLongRestCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    // ---- Gear: what a character wears, carries, drops, picks up, uses, throws ----

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/gear/equip")]
    public Task<IActionResult> EquipSessionItem(Guid id, Guid characterId, EquipSessionItemCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/gear/unequip")]
    public Task<IActionResult> UnequipSessionItem(Guid id, Guid characterId, UnequipSessionItemCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/gear/drop")]
    public Task<IActionResult> DropItem(Guid id, Guid characterId, DropItemCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    // I-08: a magic item's charges spent at the table.
    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/gear/charges")]
    public Task<IActionResult> UseItemCharges(Guid id, Guid characterId, UseItemChargesCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    // I-08: the GM's decision on a last charge left to the table.
    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/gear/charges/decide")]
    public Task<IActionResult> ResolveLastCharge(Guid id, Guid characterId, ResolveLastChargeCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/servants/{servantId:guid}/carry")]
    public Task<IActionResult> CarryServantItem(Guid id, Guid characterId, Guid servantId, PickUpItemCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        command.ServantTokenId = servantId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/gear/pick-up")]
    public Task<IActionResult> PickUpItem(Guid id, Guid characterId, PickUpItemCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/gear/use")]
    public Task<IActionResult> UseItem(Guid id, Guid characterId, UseItemCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/gear/throw")]
    public Task<IActionResult> ThrowItem(Guid id, Guid characterId, ThrowItemCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    // ---- Terrain the GM paints ----

    [HttpPost]
    [Route("sessions/{id:guid}/scene/terrain")]
    public Task<IActionResult> AddSceneTerrain(Guid id, AddSceneTerrainCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPut]
    [Route("sessions/{id:guid}/scene/terrain/{terrainId:guid}")]
    public Task<IActionResult> UpdateSceneTerrain(Guid id, Guid terrainId, UpdateSceneTerrainCommand command)
    {
        command.SessionId = id;
        command.TerrainId = terrainId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/scene/terrain/{terrainId:guid}/ignite")]
    public Task<IActionResult> IgniteSceneTerrain(Guid id, Guid terrainId)
        => HandleResponse(new IgniteSceneTerrainCommand { SessionId = id, TerrainId = terrainId });

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/gear/gather")]
    public Task<IActionResult> GatherSpill(Guid id, Guid characterId, GatherSpillCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    [HttpDelete]
    [Route("sessions/{id:guid}/scene/terrain/{terrainId:guid}")]
    public Task<IActionResult> RemoveSceneTerrain(Guid id, Guid terrainId)
        => HandleResponse(new RemoveSceneTerrainCommand { SessionId = id, TerrainId = terrainId });

    [HttpPost]
    [Route("sessions/{id:guid}/rest/long")]
    public Task<IActionResult> TakeLongRest(Guid id)
        => HandleResponse(new TakeLongRestCommand { SessionId = id });

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/checks")]
    public Task<IActionResult> RollCheck(Guid id, Guid characterId, RollCheckCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    // ---- Combat ----

    [HttpGet]
    [Route("sessions/{id:guid}/combat")]
    public Task<IActionResult> GetEncounter(Guid id)
        => HandleResponse(new GetEncounterQuery { SessionId = id });

    [HttpPost]
    [Route("sessions/{id:guid}/combat")]
    public Task<IActionResult> StartCombat(Guid id, StartCombatCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpDelete]
    [Route("sessions/{id:guid}/combat")]
    public Task<IActionResult> EndCombat(Guid id)
        => HandleResponse(new EndCombatCommand { SessionId = id });

    [HttpPost]
    [Route("sessions/{id:guid}/combat/join")]
    public Task<IActionResult> JoinCombat(Guid id, JoinCombatCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/combat/end-turn")]
    public Task<IActionResult> EndTurn(Guid id, EndTurnCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    // The turn to a combatant out of the order (the GM's).
    [HttpPost]
    [Route("sessions/{id:guid}/combat/give-turn")]
    public Task<IActionResult> GiveTurn(Guid id, GiveTurnCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    // What a combatant has spent of its turn, back (the GM's).
    [HttpPost]
    [Route("sessions/{id:guid}/combat/restore-turn")]
    public Task<IActionResult> RestoreTurn(Guid id, RestoreTurnCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/combat/attack")]
    public Task<IActionResult> Attack(Guid id, AttackCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    // A reaction on offer: taken (OptionId: how) or let pass (no OptionId).
    [HttpPost]
    [Route("sessions/{id:guid}/combat/reactions/{offerId:guid}")]
    public Task<IActionResult> AnswerReaction(Guid id, Guid offerId, AnswerReactionCommand command)
    {
        command.SessionId = id;
        command.OfferId = offerId;
        return HandleResponse(command);
    }

    // The GM, after a fight: half the ammunition fired comes back (Idempotency-Key passes on).
    [HttpPost]
    [Route("sessions/{id:guid}/ammunition/recover")]
    public Task<IActionResult> RecoverAmmunition(Guid id)
        => HandleResponse(new RecoverAmmunitionCommand { SessionId = id });

    // Ready (SRD 5.2): the action spent on a trigger and an attack, a move or another action ("attack" | "move" | "other").
    [HttpPost]
    [Route("sessions/{id:guid}/combat/{tokenId:guid}/ready")]
    public Task<IActionResult> ReadyAction(Guid id, Guid tokenId, ReadyActionCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    // The GM: the trigger a creature readied for happens (TriggerTokenId: the creature that set it off).
    [HttpPost]
    [Route("sessions/{id:guid}/combat/{tokenId:guid}/ready/trigger")]
    public Task<IActionResult> TriggerReady(Guid id, Guid tokenId, TriggerReadyCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    // A spell readied: its slot spent now, held with concentration until the reaction releases it.
    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/ready-spell")]
    public Task<IActionResult> ReadySpell(Guid id, Guid characterId, ReadySpellCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    // Search: a Wisdom check (Insight, Medicine, Perception, Survival); Dc and an NPC's Bonus are the GM's.
    [HttpPost]
    [Route("sessions/{id:guid}/tokens/{tokenId:guid}/search")]
    public Task<IActionResult> Search(Guid id, Guid tokenId, SearchCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    // Study: an Intelligence check (Arcana, History, Investigation, Nature, Religion); Dc and an NPC's Bonus are the GM's.
    [HttpPost]
    [Route("sessions/{id:guid}/tokens/{tokenId:guid}/study")]
    public Task<IActionResult> Study(Guid id, Guid tokenId, StudyCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    // Utilize: an object used, as the player says.
    [HttpPost]
    [Route("sessions/{id:guid}/tokens/{tokenId:guid}/utilize")]
    public Task<IActionResult> Utilize(Guid id, Guid tokenId, UtilizeCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    // Influence: a request to a creature; the GM answers by its attitude (ResolveInfluence).
    [HttpPost]
    [Route("sessions/{id:guid}/tokens/{tokenId:guid}/influence")]
    public Task<IActionResult> Influence(Guid id, Guid tokenId, InfluenceCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    // The GM's answer to an Influence: "willing" | "unwilling" | "hesitant" (the check: DC 15 or the creature's Intelligence).
    // Step 12 (1a): the GM's answer to a cast's choice (templateId null: declines).
    [HttpPost]
    [Route("sessions/{id:guid}/gm-choices/{choiceId:guid}")]
    public Task<IActionResult> ResolveGmChoice(Guid id, Guid choiceId, ResolveGmChoiceCommand command)
    {
        command.SessionId = id;
        command.ChoiceId = choiceId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/influences/{attemptId:guid}")]
    public Task<IActionResult> ResolveInfluence(Guid id, Guid attemptId, ResolveInfluenceCommand command)
    {
        command.SessionId = id;
        command.AttemptId = attemptId;
        return HandleResponse(command);
    }

    // The GM: a hider is heard (a sound louder than a whisper) — no longer hidden.
    [HttpPost]
    [Route("sessions/{id:guid}/tokens/{tokenId:guid}/give-away")]
    public Task<IActionResult> GiveAway(Guid id, Guid tokenId)
        => HandleResponse(new GiveAwayCommand { SessionId = id, TokenId = tokenId });

    // A move waiting on reactions to it: its mover gives up the rest of the way.
    [HttpPost]
    [Route("sessions/{id:guid}/combat/{tokenId:guid}/stop-move")]
    public Task<IActionResult> StopMove(Guid id, Guid tokenId)
        => HandleResponse(new StopMoveCommand { SessionId = id, TokenId = tokenId });

    [HttpDelete]
    [Route("sessions/{id:guid}/combat/{tokenId:guid}")]
    public Task<IActionResult> RemoveCombatant(Guid id, Guid tokenId)
        => HandleResponse(new RemoveCombatantCommand { SessionId = id, TokenId = tokenId });

    [HttpPut]
    [Route("sessions/{id:guid}/combat/{tokenId:guid}/initiative")]
    public Task<IActionResult> SetInitiative(Guid id, Guid tokenId, SetInitiativeCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    [HttpPut]
    [Route("sessions/{id:guid}/combat/{tokenId:guid}/spent")]
    public Task<IActionResult> SetSpent(Guid id, Guid tokenId, SetSpentCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    // The GM says an NPC begins to cast a spell: who may Counterspell it is offered to.
    [HttpPost]
    [Route("sessions/{id:guid}/combat/{tokenId:guid}/announce-spell")]
    public Task<IActionResult> AnnounceSpell(Guid id, Guid tokenId, AnnounceSpellCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/combat/{tokenId:guid}/dash")]
    public Task<IActionResult> Dash(Guid id, Guid tokenId)
        => HandleResponse(new DashCommand { SessionId = id, TokenId = tokenId });

    // F-06, 1.17: the GM gives a creature a condition by hand, by its definition's id; of whom, when it needs a source.
    [HttpPost]
    [Route("sessions/{id:guid}/scene/tokens/{tokenId:guid}/condition")]
    public Task<IActionResult> GiveCondition(Guid id, Guid tokenId, GiveConditionCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    // F-12: the GM gives or takes Heroic Inspiration; a spare one goes to a party member or is let go.
    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/inspiration")]
    public Task<IActionResult> SetHeroicInspiration(Guid id, Guid characterId, SetHeroicInspirationCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/inspiration/give")]
    public Task<IActionResult> GiveHeroicInspiration(Guid id, Guid characterId, GiveHeroicInspirationCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        return HandleResponse(command);
    }

    // F-12: keep the held roll or reroll one of its dice with Heroic Inspiration.
    [HttpPost]
    [Route("sessions/{id:guid}/heroic-inspiration/decide")]
    public Task<IActionResult> DecideHeroicInspiration(Guid id, DecideHeroicInspirationCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/combat/{tokenId:guid}/action")]
    public Task<IActionResult> TakeCombatAction(Guid id, Guid tokenId, TakeCombatActionCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    // ---- Doors, containers, locks ----

    [HttpPut]
    [Route("sessions/{id:guid}/scene/doors")]
    public Task<IActionResult> PlaceSceneDoor(Guid id, PlaceSceneDoorCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPut]
    [Route("sessions/{id:guid}/scene/locks/{targetId:guid}")]
    public Task<IActionResult> SetSceneLock(Guid id, Guid targetId, SetSceneLockCommand command)
    {
        command.SessionId = id;
        command.TargetId = targetId;
        return HandleResponse(command);
    }

    [HttpPut]
    [Route("sessions/{id:guid}/scene/tokens/{tokenId:guid}/contents")]
    public Task<IActionResult> SetContainerContents(Guid id, Guid tokenId, SetContainerContentsCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/scene/doors/{doorId:guid}/use")]
    public Task<IActionResult> UseDoor(Guid id, Guid doorId, UseDoorCommand command)
    {
        command.SessionId = id;
        command.DoorId = doorId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/containers/{tokenId:guid}/open")]
    public Task<IActionResult> OpenContainer(Guid id, Guid characterId, Guid tokenId)
        => HandleResponse(new OpenContainerCommand { SessionId = id, CharacterId = characterId, TokenId = tokenId });

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/containers/{tokenId:guid}/take")]
    public Task<IActionResult> TakeFromContainer(Guid id, Guid characterId, Guid tokenId, TakeFromContainerCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/containers/{tokenId:guid}/put")]
    public Task<IActionResult> PutIntoContainer(Guid id, Guid characterId, Guid tokenId, PutIntoContainerCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/decor/{decorId:guid}/search")]
    public Task<IActionResult> SearchDecor(Guid id, Guid characterId, Guid decorId)
        => HandleResponse(new SearchDecorCommand { SessionId = id, CharacterId = characterId, DecorId = decorId });

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/decor/{decorId:guid}/light")]
    public Task<IActionResult> LightDecor(Guid id, Guid characterId, Guid decorId, LightDecorCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        command.DecorId = decorId;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/characters/{characterId:guid}/unlock/{targetId:guid}")]
    public Task<IActionResult> UnlockLock(Guid id, Guid characterId, Guid targetId, UnlockLockCommand command)
    {
        command.SessionId = id;
        command.CharacterId = characterId;
        command.TargetId = targetId;
        return HandleResponse(command);
    }

    // ---- Sight ----

    [HttpPut]
    [Route("sessions/{id:guid}/scene/vision")]
    public Task<IActionResult> SetSceneVision(Guid id, SetSceneVisionCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPut]
    [Route("sessions/{id:guid}/vision-groups")]
    public Task<IActionResult> SetVisionGroups(Guid id, SetVisionGroupsCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPut]
    [Route("sessions/{id:guid}/scene/tokens/{tokenId:guid}/light")]
    public Task<IActionResult> SetTokenLight(Guid id, Guid tokenId, SetTokenLightCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    // ---- Game time ----

    [HttpPut]
    [Route("sessions/{id:guid}/clock/scale")]
    public Task<IActionResult> SetTimeScale(Guid id, SetTimeScaleCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPost]
    [Route("sessions/{id:guid}/clock/pass")]
    public Task<IActionResult> PassTime(Guid id, PassTimeCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    [HttpPut]
    [Route("sessions/{id:guid}/scene/tokens/{tokenId:guid}/condition-timer")]
    public Task<IActionResult> TimeCondition(Guid id, Guid tokenId, TimeConditionCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    [HttpDelete]
    [Route("sessions/{id:guid}/clock/timers/{timerId:guid}")]
    public Task<IActionResult> CancelTimer(Guid id, Guid timerId)
        => HandleResponse(new CancelTimerCommand { SessionId = id, TimerId = timerId });

    [HttpPut]
    [Route("sessions/{id:guid}/scene/objects/{targetId:guid}/toughness")]
    public Task<IActionResult> SetObjectToughness(Guid id, Guid targetId, SetObjectToughnessCommand command)
    {
        command.SessionId = id;
        command.TargetId = targetId;
        return HandleResponse(command);
    }

    [HttpPut]
    [Route("sessions/{id:guid}/scene/walls/breakable")]
    public Task<IActionResult> SetBreakableWalls(Guid id, SetBreakableWallsCommand command)
    {
        command.SessionId = id;
        return HandleResponse(command);
    }

    // Under deep water, or up to its surface (its player, or the GM).
    [HttpPut]
    [Route("sessions/{id:guid}/scene/tokens/{tokenId:guid}/submerged")]
    public Task<IActionResult> SubmergeSceneToken(Guid id, Guid tokenId, SubmergeSceneTokenCommand command)
    {
        command.SessionId = id;
        command.TokenId = tokenId;
        return HandleResponse(command);
    }

    [HttpPut]
    [Route("sessions/{id:guid}/scene/walls/pieces/{pieceId:guid}")]
    public Task<IActionResult> SetWallPiece(Guid id, Guid pieceId, SetWallPieceCommand command)
    {
        command.SessionId = id;
        command.PieceId = pieceId;
        return HandleResponse(command);
    }
}

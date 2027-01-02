# Agents — vohnisca-api-gateway

## Identity
Единственная точка входа со стороны фронтенда. Принимает REST, транслирует в **JSON-RPC 2.0**
(EdjCase) к downstream-сервисам: auth, user, mail, campaign, character, session, workshop. Здесь источник
правды по контракту ответа `ApiResponse<T>` и по RPC-клиентам к сервисам. Хабы сессии
(`/hubs/session`) и пользователя (`/hubs/user`, SignalR) проксируются в session и user service как есть (YARP).

## Stack
- C# **.NET 9**, Clean Architecture, CQRS через **MediatR**.
- JSON-RPC клиент — **EdjCase.JsonRpc.Client**; прокси хаба — **YARP**.
- Слои: `vohnisca-api-gateway/` (Web API, Controllers, DI) · `Application/` (Commands/Queries, интерфейсы RPC + DTO) · `Infrastructure/` (реализации RPC-клиентов).

## Read order
1. В мета-репо: `.claude/rules/dotnet-preflight.md` — общие .NET-конвенции.
2. Этот файл.
3. Подробный разбор правил (архив): `workspace/drafts/API-GATEWAY-AGENTS.md` в мета-репо.

## Verification
- Сборка: `dotnet build vohnisca-api-gateway/vohnisca-api-gateway.sln`
- Тесты: `dotnet test Tests/Tests.csproj` из корня репозитория. «Зелёно» = чистая сборка и тесты; CI
  нет, прогонять то и другое самому перед мержем.
- Меняя контракт с сервисом (DTO, `*RpcClient`), прогнать тесты и сборку того сервиса
  (`dotnet test` в character-service и workshop-service) и `npm test && npm run build` во фронте:
  их тесты ловят, что сломалось по ту сторону.

## Эталон
- Команда целиком: `vohnisca-api-gateway/Application/Commands/Public/Auth/Login/` (Command + Handler + Validator).
- RPC-клиент к сервису: `vohnisca-api-gateway/Infrastructure/RpcClients/AuthRpcClient.cs`.
- Контроллер: `vohnisca-api-gateway/vohnisca-api-gateway/Controllers/Public/Auth/AuthController.cs`.
- Команда сессии (без валидатора, проверки — в session service): `vohnisca-api-gateway/Application/Commands/User/Session/SetTimeScale/`;
  её клиент — `vohnisca-api-gateway/Infrastructure/RpcClients/SessionRpcClient.cs`, контроллер —
  `vohnisca-api-gateway/vohnisca-api-gateway/Controllers/User/SessionService/SessionController.cs`.
  RPC session service и маршруты gateway описаны в `vohnisca-character-service/docs/SESSION-SERVICE.md`.
- Новую команду/клиент/контроллер делать по образцу этих.

## Локальные конвенции
- **Иерархия Request** задаёт авторизацию (не `[Authorize]`): `PublicRequest` (login/sign-up),
  `UserRequest` (`IUserRequest`), `AdminRequest`/`SuperadminRequest`. Pipeline: Validation →
  Authorization → ExceptionHandling → Handler.
- **`Token`/`UserId` — `[JsonIgnore]`** на авторизованных Request (защита от подмены через body).
- **Выбор базового RPC-клиента:** `LaravelRpcClient` (плоские params, для auth и campaign) vs
  `DotnetRpcClient` (params обёрнуты в `request`, для user, mail, character, session, workshop). RPC-методы —
  PascalCase без точек.
- **Раскладка по сервисам:** `Commands|Queries/<Public|User|Admin>/<Сервис>/<Действие>/`,
  контроллеры пользователя — `Controllers/User/<Сервис>Service/` (`Public/Auth`, `Admin/Mail` — свои).
- Поле массива в RPC-DTO называется `Data`. `RpcResult<T>` → `ApiResponse<T>` только через `.ToApiResponse(...)`.
- **`ApiResponse<T>` (isSuccess/value/error/statusCode/errorCode/args/fieldErrors) не менять без синхронизации с фронтом.**
- **Коды ошибок.** Код, args и ошибки полей сервиса едут одним значением `ApiError` (`RpcResult.Error`): отказ сервиса
  отдавать через `.ToApiResponse(...)` или `ApiResponse<T>.From(result)`, не собирать заново из текста. Свои отказы
  gateway - только из `Application/Core/ApiResponse/Errors.cs`; выпущенный код и имена args не меняются. Текст исключения и
  адрес сервиса в ответ не попадают, они в журнале (`BaseRpcClient`).
- **Сообщения рядом со строками.** `<имя>Message` и `event` журнала - `MessageData`: args сервиса уходят как пришли, что в них
  можно показать игроку, решает сервис. Новое поле сервиса добавить в запись здесь; потерянное назовёт `SessionWireTests` по спискам
  `Tests/Data/{session,character}-wire.json`, их пишет `GatewayWireTests` character-service (`VOHNISCA_WRITE_WIRE=1`, репозитории рядом).
- Порты downstream — в `appsettings.Development.json` (`RpcServices`): Mail 5001, Auth 8876, User 8877,
  Campaign 8878, Character 5040, Session 5060, Workshop 5070. CORS — только `localhost`.
- **Каталог правил — workshop service** (`WorkshopRpcClient`, `Controllers/User/WorkshopService`):
  списки и карточки рас, классов, предысторий, фич, предметов, заклинаний и свои заклинания и
  предметы; карты (`maps`, уровни — сцены стола) и NPC (`npcs`) — `WorkshopContentController`.
  Character service — персонажи и `/info` (как заклинание у персонажа); его копия каталога
  обновляется из воркшопа сама (RabbitMQ). Сервисы между собой говорят только через RabbitMQ —
  gateway в эти связи не вмешивается.
- **Язык каталога** — параметр `?locale=` из `SupportedLocale` (`en ru es fr de pl`; `BaseController.Locale`, любое другое
  значение — как без него):
  словарь `GET /workshop/catalog/names`, описания `GET /workshop/catalog/texts?keys=…&keys=…` (до 50 `catalogKey`), поиск и копии каталога, поиск карточек кампании. Названия сервисы отдают
  по-английски с ключом рядом (`catalogKey`), переводит клиент. Id совпадений (`CatalogMatches`) уходят только в сервис
  кампаний: клиенту их не отдавать и источник переименованной карточки (`refId: null`) не восстанавливать.
  Описание такой карточки приходит с ключом текста (`refData.descriptionKey`) только для gateway: `CampaignRpcClient.Received` вынимает
  его из каждого ответа campaign-service, а при любом `?locale=`, кроме en, подставляет перевод (`CardDescriptions`). Наружу ключ не отдавать.
- **Адрес клиента** - `ICurrentUserService.Address`: его берут из `X-Forwarded-For`, который дописали наши прокси (`UseClientAddress`,
  свои сети - `OwnNetworks`), а сервису auth дают параметром `clientIp` методов `Login` и `SignUp`. Виден только внутренний адрес - `null`.
- Форматирование: `dotnet format whitespace vohnisca-api-gateway/vohnisca-api-gateway.sln`.
- Известный долг: авторизация `AdminRequest`/`SuperadminRequest` в `AuthorizationBehavior` не полна.
- Библиотека изображений (`ImagesController`, `/workshop/images`): `?locale=` у списка - подписи на языке (`label` у картинки, `labels` по
  тегам) и поиск; `PUT {id}/tags`, `PUT {id}/name` `{name}`, `DELETE {id}` - своё изображение, всё остальное мастерская зовёт ненайденным.

## Пользователь

- `UserController`: `GET /user/{get-me,settings,blocked,search?search=,{id},{id}/stats}`, `PUT /user/settings` (поле, которого нет,
  не меняется), `PUT|DELETE /user/{id}/block`. Там же то, что хранит auth: `PUT /user/password` (в ответе новые токены),
  `PUT /user/email` (адрес сменится по ссылке из письма), `POST /user/delete`; все три спрашивают пароль. Неверный пароль - 403:
  401 клиент понимает как просроченный токен. Слишком много неверных паролей или писем - 429. `?locale=` у `POST /public/auth/sign-up` и `PUT /user/email` - язык письма.
- `PUT /user/{id}/rating` `{role: "gm"|"player", value: 1|-1|0}` - оценить человека, с которым играл; `ratings` приходят в `GET /user/{id}` и
  `/user/get-me` (роль закрытого профиля - `null`).
- `NotificationsController`: `GET /notifications?page=&pageSize=`, `PUT /notifications/{id}/read`, `PUT /notifications/read-all`;
  виды и письма: `GET|PUT /notifications/settings`, `POST /notifications/unsubscribe` (по ключу из письма, без входа).
- `ChatsController`: `GET /chats`, `PUT /chats/with/{userId}` (открыть чат, повтор безопасен), `GET /chats/{id}/messages?before=&take=`,
  `POST /chats/{id}/messages` (id сообщения даёт клиент), `PUT /chats/{id}/read`, `DELETE /chats/messages/{id}`.

- `ScheduleController` (`/schedule`): `GET ?from=&to=` (кампании, сессии, открытые голосования, своя занятость), `GET upcoming?campaignId=&take=`,
  `GET campaigns/{id}/availability?from=&to=`; сессии `POST sessions`, `GET|PUT sessions/{id}`, `PUT sessions/{id}/{plan,cancel,restore,answer}`,
  `POST sessions/{id}/nudge`; голосования `POST polls`, `GET|DELETE polls/{id}`, `PUT polls/{id}/{votes,settle}`; `POST busy`,
  `DELETE busy/{id}`; `GET|PUT calendar-key`. Права решает user-service.
- `GET /schedule/games?from=&to=` - игры кампаний, где состоит вызывающий: отвечает campaign-service (`ListMyGames`), маршрут в
  `CampaignPageController`.
- `POST /campaigns/ready?locale=` - кампания с готовым приключением (`CreateReadyCampaign`), ответ как у создания кампании; повтор с тем же
  `Idempotency-Key` её не удваивает.
- `CalendarController`: `GET /public/calendar/{key}.ics` — подписка для Google/Apple/Outlook, без токена, ответ не в конверте.

## Сообщество

- `CommunityController` (`/community`): опубликованное людьми, каждое в своём сервисе. `GET content?kind=` (мастерская, `ListCommunity`),
  `GET characters`, `GET campaigns[/{id}]` - у всех `search`, `sort=top|new|name`, `ownerId`, `page`, `pageSize`; голос `PUT .../{id}/vote`
  `{value}`; взять себе - `POST characters|campaigns/{id}/copy` (`Idempotency-Key`). Тела и ответы - слова сервисов, проходят как есть.
- Что добавится в мастерскую взявшего, говорит `GET` того же адреса, ничего не делая: у персонажа - `PreviewCharacterCopy`,
  `{added,left}` из `{kind,name}` (хозяину - что будет на версии, опубликуй он её сейчас; `left` приходит и ответом на публикацию), у кампании - `PreviewCampaignCopy` мастерской, `{counts:{npc,map,worldMap,item,spell,class,subclass,feature}}`: имена выдали бы секреты мастера.
- Публикуют своими маршрутами: `PUT /characters/{id}/published`, `PUT /campaigns/{id}/published` `{isPublished}`, в мастерской - `visibility`.
  Персонаж и кампания попадают в сообщество такими, какие они сейчас, и там не меняются; каждый `isPublished: true` - новая версия вместо прежней.
- Версия кампании (`PublishCampaignCommandHandler`): `GetCampaignSources` с `toPublish` → `FreezeCampaign` мастерской → `PublishCampaign`, `version` одна на
  все шаги: campaign-service узнаёт её первым и велит мастерской убрать сделанное, если публикация оборвалась. Мастерскую зовёт только этот
  маршрут; нечего замораживать - её не спрашивают. `campaign.copy-incomplete` и здесь 503.
- Что стало с рисунками карт мира, мастерская отвечает рядом с `copies` и `levels`: `worlds: [{from,to,layers,objects}]`, новые id слоёв и
  объектов по старым. В `PublishCampaign` и `CopyCampaign` они уходят как есть: по ним campaign-service переносит свой слой над миром.
- `GET /characters/{id}?published=true` - версия из сообщества и тому, кто видит самого персонажа. Хозяину на его листе: `publishedAt`, `publishedLevel`.
- `isTaken` у персонажа, кампании и вещей мастерской - взято у другого автора: опубликовать нельзя, отказ - `community.taken-not-published`.
  Предмет или NPC карточки, которых мастерская уже не показывает (автор скрыл или удалил), пересоздаются с `isTaken: true`: чьё это, говорит `ownerId`
  из `Get{Item,Npc}CardSource`.
- `value` и `isPublished` в теле обязательны (`JsonRequired`, 400): пропущенные, они сняли бы голос или публикацию.
- Имена авторов кампаний даёт user-service одним `GetPeople` на страницу (`CommunityCampaignsHandler`); удалённый автор - пустое имя.
- `GET /community/campaigns/{id}` создателю, и до публикации, говорит ещё `leftOut` - что не опубликовано и в копию не попадёт, своё и чужое,
  строки `{kind,id,name,isMine,isTaken}`; остальным - `null`. Кампания называет то, на чём стоит сама, остальное своё (списки заклинаний классов, карты
  регионов) добавляет `ListUnpublishedOfCampaign` мастерской. Мастерская не ответила - отказ: неполный список приняли бы за полный.
- Копия кампании (`CopyCampaignCommandHandler`): `GetCampaignSources` → `CopyForCampaign` мастерской → `CopyCampaign`, ключ один на все шаги.
  Повтор с тем же ключом доделывает ту же копию; с новым мастерская делает второй набор, а первый остаётся у взявшего - его никто не убирает. То же,
  если автор опубликовал новую версию раньше, чем кампания создана: мастерская копирует уже её.
  Поэтому `campaign.copy-incomplete` (кампании ещё не знают о правке в мастерской) отдаётся как 503: клиент держит ключ и повторяет.
  Запрос с `Idempotency-Key` начинается с `CopyCampaign` с пустыми списками: готовая копия этого нажатия отдаётся сразу, даже если исходную
  кампанию уже сняли с публикации или заменили новой версией. Нет её - отказ, и дальше обычным порядком.

## Кампании: карточки и виды

- Карточки: `CampaignCardController` — `GET /campaigns/{id}/cards?kind=&chapterId=` (без `paged` список приходит целиком; нет параметра — вся кампания,
  `chapterId=` — только кампанийные, с id — одна глава), `GET|PUT /campaign-cards/{id}`, видимость, доступ,
  `PUT /campaign-cards/{id}/chapter`, `POST /campaign-item-cards/{id}/{move,give,pickable,pick}`,
  `POST /campaigns/{id}/{npc,item,scene,shop}-cards`.
- Герой отсутствующего игрока: `PUT /campaigns/{id}/characters/{characterId}/master-may-play` `{ allowed }` - игрок разрешает мастеру вести его без себя
  (чей герой, решает campaign-service); `POST /sessions/{id}/heroes` `{ characterId }` - мастер ставит его на стол, снимает как всех.
- История: `GET /campaigns/{id}/history`. Общаки: `StashController` (`/campaigns/{id}/stashes`, `/stashes/{id}`,
  заявки, казна). Магазины: `ShopController`. Сцены: `SceneController`. Форум: `DiscussionController`
  (`/campaigns/{id}/threads`, `/chapters/{id}/threads`, `/threads/{id}`, `/posts/{id}`, pin/lock/hide/read).
- NPC одним документом: `GET|PUT /npcs/{id}/stat-block`, `POST /npcs/stat-block[/preview]`, `POST /npcs/drafts/{class,random}`,
  `POST /npcs/parts`, `GET /npcs/cr-guide`, `GET /npcs/{id}/similar` - тело и ответ проходят как есть (`WorkshopBuilderRequest`).
- Стат-блок карточки NPC: `GET|PUT /campaign-cards/{id}/stat-block` — два сервиса, порядок шагов и уборка лишней копии в
  `SaveCardStatBlockCommandHandler`. Где стоит запись мастерской: `GET /sources/{refId}/uses`.
- Путь вещи: `CampaignItemController` - `/campaign-item-cards/{id}/{take-back,requests,unidentified,identify,curse,curse/reveal}`,
  `/campaign-cards/{id}/{hidden-contents,open}`, `/campaigns/{id}/{loot,item-requests}`, `/item-requests/{id}/cancel`,
  `/item-instances/{id}/identify`. Параметры и ответ - campaign-service, здесь только проверка, что персонаж свой (`SendItemCommand`).
- Торговля и общая касса: `CampaignTradeController` - корзина `/campaign-shop-cards/{id}/deals`, `/shop-deals/{id}/{decisions,cancel}`, прилавок
  (`goods/batch`, `restock`, `cash`, `offers`, `services`, `haggle`), `/campaigns/{id}/{ready-shops,decisions,hero-transfers}`, монеты хранилищ. Тела и
  ответы - campaign-service; из листа персонажа берутся рюкзак (`bag-quote`), отметка, что вещь нельзя продать, и бонус торга: клиенту в них не верить.
- НПС: `CampaignNpcController` - `/campaign-cards/{id}/{dialogues,talks,social,attitude,relations/{aboutId},fate}`, `/npc-dialogues/{id}[/talk[/restart|/replies]]`,
  `/npc-talks/{id}`. Бонус проверки в реплике `SayNpcReplyCommand` берёт из листа (`GetCheckBonus`), бросает campaign-service.
- Бросок проверки из текста главы вне стола: `POST /campaigns/{id}/check-rolls` - бонус из листа (`RollChapterCheckCommand`,
  `GetCheckBonus` шлёт `ability` для шести характеристик, иначе `skill`), бросает и пишет в Летопись campaign-service.
  Свои записи по материалам кампании: `GET /campaigns/{id}/my-notes`.
- Предмет карточки: `GET|PUT /campaign-cards/{id}/item` (multipart, `payload` + `file`) — порядок шагов в `SaveCardItemCommandHandler`.
- Предметы мастерской: `GET /items/options?itemId=` (что разрешено форме), `POST /items/loot` (добыча, не сохраняется) - как есть;
  поля `weapon`, `armor`, `requirements` в `POST|PUT /items` уходят непрочитанными, их проверяет мастерская.
- Конструкторы воркшопа из кампании: `POST /workshop/npcs/{bestiary,character,draft}`, `POST /workshop/items`,
  `POST /workshop/maps`, `POST /workshop/maps/{id}/levels`.
- Валидаторы написаны и зарегистрированы, но отказ проверки проглатывается конвейером (предсуществующий дефект,
  воспроизводится и на старых маршрутах) — не считать их защитой.
- Карта мира (`workspace/2026-12-31-map/05-contract.md` §8 в мета-репо): рисунок - `WorldMapController` (`/workshop/world-maps`,
  тела и ответы воркшопа как есть через `WorkshopBuilderRequest`), карточка кампании - `CampaignMapController`
  (`/campaign-map-cards/{id}`, `/campaigns/{id}/{map-cards,map-places,map-objects,map-objects/resolve}`, а также `/workshop/world-maps/{id}/{usage,pinned}` - это
  campaign-service). Все чтения - GET (предпросмотр). `GET /workshop/world-maps/{id}/overview` - из чего нарисовать маленькую картинку мира: рельеф и подложка без имён и меток. Дельта - `changes?world=&layer=&visibleKey=` (без прошлого `visibleKey`
  игрок получает `full: true` на каждом опросе). `rect` в запросе - `cx0,cy0,cx1,cy1`, `refs` - `cardId:objectId,…` (нечитаемый - 422, не отбрасывается). Тайлы - multipart `payload`
  `{layerId, tiles:[{z,x,y}]}` + `files` в том же порядке, без пережатия (`WorldMapInput`). Новая карта с `newWorld`: сначала
  `CreateWorldMap`, паспорт для `CreateMapCard` - из ответа воркшопа (`CreateMapCardCommandHandler`).
- Владельца персонажа проверяет гейтвей (`ICharacterRpcClient.GetCharacterById`) перед вызовами, где сервис
  кампании не знает о персонажах (заявки на предмет, pick, покупка).

## Коммит-граница
Репозиторий `dizzydwarf1337/vohnisca-api-gateway`, дефолтная ветка `main`. Коммиты уходят сюда, не
в мета-корень. Схема ветвей: `campaign/<что делаем>` от актуального `main`.

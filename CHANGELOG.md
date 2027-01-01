# Changelog — vohnisca-api-gateway

Формат — [Keep a Changelog](https://keepachangelog.com/ru/1.1.0/), версии — [SemVer](https://semver.org/lang/ru/).
Правится при нарезке релиза, а не в каждом feature-PR.

## [Unreleased]
### Added
- Сообщество: `GET community/{content,characters,campaigns}`, голоса `PUT community/.../{id}/vote`, `POST community/{characters,campaigns}/{id}/copy`,
  `PUT characters/{id}/published`, `PUT campaigns/{id}/published`; `isPublished` и `rating` у листа персонажа, `isPublished` у кампании.
- Персонаж и кампания публикуются версией: `PUT .../{id}/published` с `true` кладёт в сообщество то, что есть сейчас, вместо прежнего;
  `publishedAt` у обоих, `publishedLevel` у персонажа, `GET characters/{id}?published=true` - версия из сообщества.
- `isTaken` у персонажа, кампании и вещей мастерской: взятое у другого автора опубликовать нельзя.
- Карты мира в сообществе: `kind=worldMap` в `GET community/content` и голосах, `counts.worldMap` у копии кампании; миры уходят вместе с
  кампанией. `isTaken` у мира, `GET workshop/world-maps/{id}/overview` - из чего нарисовать его маленькой картинкой.
- `GET community/{characters,campaigns}/{id}/copy` - что добавится в мастерскую того, кто возьмёт персонажа или кампанию.
- `GET community/campaigns/{id}`: создателю `leftOut` - неопубликованное, которое в копию не попадёт, `isMine` отличает своё от чужого. Заклинания из
  списков классов и карты регионов в нём тоже есть.
- Стол: `seenFaintly` и `seenClearly` у сцены - что персонажи игрока видят без света: как в тусклом свете и как днём.
- Стол: `rotation` у сундука и в `sessions/{id}/scene/tokens`, `scene/tokens/{tokenId}` - как он повёрнут, в градусах.
- `PUT user/{id}/rating` и `ratings` в `GET user/{id}`, `GET user/get-me` - оценки человека как мастера и как игрока.
- `DELETE workshop/images/{id}` и `PUT workshop/images/{id}/name` - удалить и переименовать своё изображение.
- `?locale=ru` у `GET workshop/images` - русские подписи (`label`, `labels`) и поиск по-русски.
- `GET schedule/games?from=&to=` - игры всех кампаний человека для общего расписания.
- `?locale=ru|en` у `POST public/auth/sign-up` и `PUT user/email` - на каком языке прийти письму.
- Стол: `reachOnTurn` у атаки - на сколько футов дальше она достаёт в свой ход.
- Стол: `featureId` и `featureCatalogKey` у запроса влияния - умение ждёт согласия цели, ответ `willing` или `unwilling`.
- `POST characters/{id}/undo-level` (`level` - какой уровень отменяется, последний) и `undoableLevel` на листе персонажа.
- `waterPints` у предмета мастерской - сколько пинт воды он вмещает; `0` в форме убирает.
- Стол: голод и жажда - `POST sessions/{id}/needs`, `POST sessions/{id}/characters/{cid}/portions`, `needs` у сессии и участника.
- Стол: `threshold` у дверей, стен и сундуков и в `scene/objects/{targetId}/toughness` - порог урона.
- Стол: `riding`, `space`, `reined` у токена и действия `mount`, `dismount` - верховая езда.
- Уровень персонажа: выборы `swap:…:out` и `swap:…:in` - сменить боевой стиль, арканум или заговор умения.
- Стол: `exhaustion` у токена и в `PUT sessions/{id}/scene/tokens/{tokenId}` - уровни истощения НПС; `spares` у участника боя и
  действие `spare` - атаки не убивают; `proficiencies` у персонажа - чем он владеет, `choice` у `help` - с чем помогает.
- НПС как персонаж: `POST npcs/drafts/character` собирает стат-блок по выборам создания и уровням,
  `POST npcs/drafts/character/level-options` - выборы следующего уровня. Оба принимают `npcId` и `cardId`: сохранённый NPC растёт и на
  классе, подклассе и черте, которые их автор скрыл или удалил, а что это за записи, шлюз спрашивает у воркшопа. Имена таких классов
  приходят в `classes` стат-блока.
- Стол: `loot` у токена НПС - что на нём лежит; `containers/{tokenId}/open`, `take` и `contents` принимают и НПС.
- Стол: `keepImage` в `PUT sessions/{id}/scene` оставляет прежний фон, без него новая сцена без картинки - пустая; `newAttack` в
  `PUT sessions/{id}/scene/tokens/{tokenId}` добавляет НПС атаку; `viewer.watches` - видит ли человек игру.
- НПС из карточки кампании встаёт на стол с картинкой карточки.
- `PUT campaigns/{id}/session-settings`: `heroicOnFailure` и `manySlotsATurn` - с чем откроется следующая сессия.
- Стол: `POST sessions/{id}/heroic-on-failure` и `many-slots-a-turn` - настройки сессии, `combat/give-turn` и
  `combat/restore-turn` - мастер передаёт ход и возвращает потраченное, `GET sessions/{id}/characters/{characterId}/sheet` -
  лист сопартийца для просмотра, `GET sessions/{id}/effects/{sourceId}` - что написано об эффекте.
- `POST workshop/maps/{id}/picture`: фон сцены для редактора карт мастерской.
- Стол: `checkModifiers` у персонажа - модификатор каждой проверки, навыка и спасброска; `mode` у «Поиска» и «Изучения» -
  преимущество или помеха.
- Свои черты: `workshop/feats` - список с поиском, чтение, создание, правка, видимость, удаление.
- Отдых с листа меняет выбранное: `GET characters/{id}/rest/swaps` - что можно сменить, `swaps` в `POST characters/{id}/rest` - смена.
- Расписание сессий (`/schedule`) и подписка на календарь (`/public/calendar/{key}.ics`).
- User service: настройки, поиск людей, чёрный список, статистика сыгранного, уведомления и личные сообщения; прокси хаба
  `/hubs/user`. Смена пароля и почты, удаление аккаунта (auth).
- Уровень карты воркшопа со сценой: `GET maps/{id}/levels/{levelId}` (и `/workshop/maps/...`) —
  редактор карт открывает сохранённый уровень.
- Тонкие двери: у двери сцены `side` и `material`; `PUT sessions/{id}/scene/doors` принимает
  `side` (`n|e|s|w`) и `material`.
- CI на GitHub Actions: сборка решения на каждый PR и пуш в `main`.
- `AGENTS.md` — роутер репозитория для воркспейса Vohnisca.
- `ARCHITECTURE.md` — слои, поток запроса, RPC-клиенты, контракт `ApiResponse<T>`.
- Character service (`CharacterRpcClient`, `Controllers/User/CharacterService`): персонажи
  (создание по SRD 5.2 с выбором опций, level-up и мультикласс, ASI, подкласс, характеристики,
  заклинания, предметы, деньги, портрет, шаринг), каталог SRD 5.2, освобождение персонажа из
  зависшей сессии.
- Session service (`SessionRpcClient`, `Controllers/User/SessionService`): лобби и живая сессия,
  панель сессий, сцена (токены, туман, стены, двери, контейнеры и замки, местность, обзор и свет),
  кубы, бой (инициатива, атаки, заклинания, реакции, действия классов, снаряжение, броски
  предметов), отдых, игровое время и таймеры, прочность объектов и разрушаемые стены, материалы
  местности (вода, лёд, кустарник, масло).
- Сведения о заклинании и предмете вне сессии: `GET spells/{id}/info?characterId=`, `GET items/{id}/info`;
  варианты выбора при создании и level-up несут `spellId` / `itemId`.
- Каст заклинания с выбором бафа (`choice`); у эффектов заклинаний `choose`/`chooseFrom`, у листов — `effectChoices`.
- Прокси хаба `/hubs/session` в session service (YARP).
- `SetNoteColor`, доступы заметки и перенос главы в корень (campaign).

- Workshop service (`WorkshopRpcClient`, `Controllers/User/WorkshopService`, `RpcServices:WorkshopService`):
  свои заклинания и предметы — `POST spells`, `PUT spells/{id}`, `PUT spells/{id}/visibility`,
  `DELETE spells/{id}` и то же для `items` (multipart: `payload` + `file` для иконки).
- Карты воркшопа: `GET maps?mine=`, `GET maps/{id}`, `POST maps`, `PUT maps/{id}`,
  `PUT maps/{id}/visibility`, `DELETE maps/{id}`, `PUT maps/{id}/levels/{levelId}` (имя),
  `PUT maps/{id}/levels/{levelId}/position`, `DELETE maps/{id}/levels/{levelId}`.
- NPC воркшопа: `GET npcs?mine=`, `GET npcs/{id}`, `POST npcs`, `PUT npcs/{id}`,
  `PUT npcs/{id}/abilities`, `PUT npcs/{id}/profile`, `PUT npcs/{id}/image` (multipart `file` /
  `remove`), `POST npcs/{id}/actions`, `DELETE npcs/{id}/actions/{actionId}`, `POST npcs/{id}/traits`,
  `DELETE npcs/{id}/traits/{traitId}`, `PUT npcs/{id}/visibility`, `DELETE npcs/{id}`.
- Стол и воркшоп (session service): `POST sessions/{id}/scene/map-level` (уровень карты на стол),
  `POST sessions/{id}/scene/save-to-map` (сцена в уровень своей карты),
  `POST sessions/{id}/scene/workshop-npcs` (NPC воркшопа на клетку); у сцены — `source`
  (карта и уровень, только мастеру).
- Объявление заклинания NPC для Counterspell: `POST sessions/{id}/combat/{tokenId}/announce-spell`
  (`spellName`, `level`; мастер, в бою).
- Боевые действия: `grapple`, `shoveProne`, `shoveAway`, `release`, `bardicInspiration`,
  `turnUndead`, `fontToPoints` / `fontToSlot`; в `TakeCombatActionCommand` — `dc` (КС мастера
  для захвата NPC) и `level` (Font of Magic). `CastSpellCommand.metamagic`, `AttackCommand.brutal`.
- В виде персонажа — `metamagic`, `brutalStrike`, `brutalEffects`, у атак — `usesStrength`; у листа NPC — `creatureType`,
  `UpdateSceneTokenCommand.creatureType`.
- `GET campaigns/{campaignId}/sessions` — прошлые сессии кампании и итоги (участникам кампании).
- `POST sessions/{id}/start?anyway=true` — старт без ожидания неготовых (и один, без игроков);
  `POST sessions/{id}/joinable` `{ joinable }` — мастер открывает и закрывает сессию для новых
  игроков; у сессии — `joinable`.
- `DELETE sessions/{id}/players/{characterId}` — мастер убирает персонажа из сессии; `POST sessions/{id}/leave` работает и в
  идущей игре; у ресурса персонажа — `byHand`, у персонажа — `traits`
  (языки, чувства, дыхание под водой, постоянные особенности), у выбора стороны стены — `side`.

### Changed
- Отказ campaign-service в токене приходит как 401, а не 500: сайт обновляет истёкший токен только по 401.
- `?locale=ru` переводит описание переименованной карточки (`refData.description`), мастерская не ответила - остаётся английское.
- Каталог правил (`races`, `classes`, `backgrounds`, `features`, `items`, `spells` — списки и
  карточки) читается из workshop service; маршруты и ответы прежние. `spells/{id}/info` и
  `items/{id}/info` остались в character service.
- Ошибки character service отображаются в корректные HTTP-статусы; в ответе видна причина
  ошибки RPC-транспорта.
- Session service локально на порту 5060 (5050 занят pgAdmin).

# Round Flow — Project Strike

Техническое описание по коду `GameMode`, `Core` и `UI`. Недели 19–22.

## 1. Состояния RoundState и переходы

`RoundState` (`Core/RoundState.cs`): `Waiting`, `FreezeTime`, `Playing`,
`BombPlanted`, `RoundOver`.

Фактические переходы:

| Из | В | Условие в коде |
|---|---|---|
| — | `FreezeTime` | `RoundManager.Awake()` — стартовое состояние |
| `FreezeTime` | `Playing` | `freezeRemaining <= 0` в `Update()`; запускается `roundTimer.Start()` |
| `Playing` | `BombPlanted` | `OnBombPlanted()`, только если `State == Playing` |
| `Playing` | `RoundOver` | истёк таймер (`time expired`) или умер игрок (`attackers eliminated`) |
| `BombPlanted` | `RoundOver` | только `OnBombExploded()` или `OnBombDefused()`; смерть атакующего после установки раунд не завершает |
| `RoundOver` | `FreezeTime` | через перезагрузку сцены после `restartDelay` или кнопки «Следующий раунд» |

Особенности:

- `Waiting` объявлен, но нигде не устанавливается.
- Обратных переходов нет; `EndRound` защищён ранним выходом при
  `State == RoundOver`.
- Таймер раунда останавливается при plant и при завершении раунда.
- `Result` заполняется только в `EndRound`; до этого `null`.

## 2. Кто владеет решением об исходе

Единственный источник истины — `RoundManager`:

- `State` и `Result` имеют `private set`, меняются только внутри менеджера;
- все исходы проходят через `EndRound(Team winner, string reason)`;
- `Bomb` лишь вызывает `OnBombPlanted` / `OnBombExploded` / `OnBombDefused`;
- `HealthComponent.Died` игрока подписан на `OnPlayerDied` в `Start()`.

`RoundTimer` только считает время и не знает о победителе.
`GameRules.GetRoundResult(...)` — статический helper с собственной таблицей
приоритетов; в рантайм-потоке `RoundManager` он **не используется**
(вызывается только в `Exercises/ConditionsExercise.cs`).

## 3. Приоритет условий победы

Побеждает первый вызов `EndRound`, пришедший до `RoundOver`:

1. `BombPlanted`: обезвреживание (`Defenders`, `bomb defused`) или взрыв
   (`Attackers`, `bomb exploded`) — что случится раньше.
2. `Playing`: истечение времени (`Defenders`, `time expired`).
3. Только `Playing`: смерть игрока (`Defenders`, `attackers eliminated`).
4. После plant смерть атакующего раунд не завершает; таймер раунда остановлен.

Порядок внутри одного кадра зависит от порядка выполнения `Update`/корутин:
например, plant и истечение времени в одном кадре решает тот обработчик, который
сработал первым.

## 4. Plant / defuse

Plant:

1. Подбор: `Bomb.OnTriggerEnter` / `OnTriggerStay` при `!carried`,
   `state == Carried` и теге `Player`. Подбор разрешён в `FreezeTime` и `Playing`.
2. Удержание `PlantHeld` внутри `BombSite` накапливает
   `plantProgress += Time.deltaTime`.
3. При отпускании/выходе из сайта прогресс сбрасывается в `0` сразу.
4. При `plantProgress >= plantDuration` (3 с) вызывается `Plant()`: состояние
   `Planted`, `remaining = bombTimer` (40 с), бомба переносится в
   `site + Vector3.up * 0.35f`, вызывается `RoundManager.OnBombPlanted()`.

Defuse:

- `Bomb` запоминает команду игрока, подобравшего бомбу (`planterTeam`).
- Игрок может обезвредить только бомбу противоположной команды; в single-player
  игрок по умолчанию атакующий, поэтому его defuse заблокирован.
- `BombDefuser` вызывает `Bomb.Defuse()` напрямую и представляет защитников.
- `BombDefuser` ждёт `reactionDelay` (8 с), затем через `defuseDuration` (5 с)
  вызывает `bomb.Defuse()`.

Взрыв:

- `Bomb.Update` уменьшает `remaining`; при `<= 0` — `Explode()`, только из
  `Planted`.
- `Explode()` наносит 100 урона в радиусе 6 м через `IDamageable`, затем
  вызывает `RoundManager.OnBombExploded()`.

Отмена/защита:

- plant и player-defuse отменяются сбросом прогресса при отпускании клавиши,
  выходе из зоны, смерти или разблокировке курсора;
- `Plant()` и `Defuse()`/`Explode()` проверяют текущий `BombState` и игнорируют
  повторный вызов;
- корутина обезвреживания не отменяется при взрыве, но `IsPlanted` уже `false`,
  поэтому `Defuse()` — no-op.

## 5. Счёт, результат и HUD

- `MatchScore` (`Core/MatchScore.cs`) хранит победы атакующих и защитников.
- `RoundManager.EndRound` начисляет победу один раз и запускает перезагрузку
  сцены; `MatchScore` переживает reload.
- Счёт сбрасывается при старте Play Mode (`RuntimeInitializeOnLoadMethod`) и при
  входе в игру из `MenuController`.
- `HUDController` показывает:
  - таймер freeze/раунда;
  - таймер бомбы;
  - счёт;
  - состояние бомбы;
  - экран результата с причиной, счётом и кнопкой следующего раунда.
- При `RoundOver` курсор освобождается в `PlayerLook`, чтобы кнопка была
  доступна.

## 6. Spawn и команда

- `RoundManager.playerTeam` — единственный источник выбранной стороны.
- `PlayerTeam.Team` читает `RoundManager.PlayerTeam` (fallback — собственное
  сериализованное поле для сцен без RoundManager).
- `RoundManager.GetPlayerSpawn()` выбирает `attackersSpawn` или
  `defendersSpawn`; его используют старт раунда и `PlayerRespawn`.
- В single-player по умолчанию выбрана сторона атакующих.

## 7. Ограничения single-player прототипа

- Обезвреживание доступно боту `BombDefuser`; игрок-атакующий обезвредить свою
  бомбу не может. Для теста defuse бот ускоряется вручную.
- Бот проверяет расстояние (`maxDistance = 8`), но не видимость.
- Сеть отсутствует: всё состояние локальное, `RoundManager.Instance` —
  статический синглтон, при перезагрузке сцены создаётся заново.
- Отслеживается смерть только одного объекта с тегом `Player`; нет проверки
  команды и нет ботов-атакующих. Смерть в `Playing` трактуется как
  `attackers eliminated`; после plant смерть раунд не завершает.
- Один `Bomb`, один сериализованный `BombSite` (HUD упоминает «site A»); массив
  сайтов не поддерживается.
- `RoundTimer.Expired` объявлен, но `RoundManager` его не подписывает —
  используется опрос `IsExpired`.
- `K` — debug-урон для проверки смерти/respawn; не является игровой механикой.
- Дублирование правил: `GameRules.GetRoundResult` не связано с фактическим
  `EndRound`.

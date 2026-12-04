# Round Flow — Project Strike

Техническое описание по коду `GameMode` и `Core`. Недели 19–20.

## 1. Состояния RoundState и переходы

`RoundState` (`Core/RoundState.cs`): `Waiting`, `FreezeTime`, `Playing`, `BombPlanted`, `RoundOver`.

Фактические переходы:

| Из | В | Условие в коде |
|---|---|---|
| — | `FreezeTime` | `RoundManager.Awake()` — стартовое состояние |
| `FreezeTime` | `Playing` | `freezeRemaining <= 0` в `Update()`; запускается `roundTimer.Start()` |
| `Playing` | `BombPlanted` | `OnBombPlanted()`, только если `State == Playing` |
| `Playing` | `RoundOver` | истёк таймер (`time expired`) или умер игрок (`attackers eliminated`) |
| `BombPlanted` | `RoundOver` | только `OnBombExploded()` или `OnBombDefused()`; смерть атакующего после установки раунд не завершает |
| `RoundOver` | `FreezeTime` | только через перезагрузку сцены (`SceneManager.LoadScene`) |

Особенности:
- `Waiting` объявлен, но нигде не устанавливается.
- Обратных переходов нет; `EndRound` защищён ранним выходом при `State == RoundOver`.
- Таймер раунда останавливается при plant и при завершении раунда (`roundTimer.Stop()`).
- `Result` заполняется только в `EndRound`; до этого `null`.

## 2. Кто владеет решением об исходе

Единственный источник истины — `RoundManager`:
- `State` и `Result` имеют `private set`, меняются только внутри менеджера;
- все исходы проходят через `EndRound(Team winner, string reason)`;
- `Bomb` лишь вызывает `OnBombPlanted` / `OnBombExploded` / `OnBombDefused`;
- `HealthComponent.Died` игрока подписан на `OnPlayerDied` в `Start()`.

`RoundTimer` только считает время и не знает о победителе. `GameRules.GetRoundResult(...)` — статический helper с собственной таблицей приоритетов; в рантайм-потоке `RoundManager` он **не используется** (вызывается только в `Exercises/ConditionsExercise.cs`).

## 3. Приоритет условий победы

В `RoundManager` нет единой функции приоритета: побеждает первый вызов `EndRound`, пришедший до `RoundOver`. Практический порядок:

1. `BombPlanted`: обезвреживание (`Defenders`, `bomb defused`) или взрыв (`Attackers`, `bomb exploded`) — что случится раньше.
2. `Playing`: истечение времени (`Defenders`, `time expired`).
3. Только `Playing`: смерть игрока (`Defenders`, `attackers eliminated`). После plant смерть атакующего раунд не завершает.
4. После plant таймер раунда остановлен, поэтому `time expired` больше не наступает.

Порядок внутри одного кадра зависит от порядка выполнения `Update`/корутин: например, plant и истечение времени в одном кадре решает тот обработчик, который сработал первым.

Для сравнения, `GameRules.GetRoundResult` задаёт приоритет: `bombDefused` → `bombExploded` → `timeRemaining <= 0` → `attackersAlive <= 0` → `defendersAlive <= 0` → `"Round in progress"`.

## 4. Plant / defuse

Plant:
1. Подбор: `Bomb.OnTriggerEnter` при `!carried`, `state == Carried` и теге `Player` → `PickUp` (скрывает рендеры и коллайдеры).
2. Удержание `PlantHeld` внутри `BombSite` (`site.ContainsPlayer`) накапливает `plantProgress += Time.deltaTime`.
3. При отпускании/выходе из сайта прогресс сбрасывается в `0` сразу.
4. При `plantProgress >= plantDuration` (3 с) вызывается `Plant()`: состояние `Planted`, `remaining = bombTimer` (40 с), бомба переносится в `site + Vector3.up * 0.35f`, вызывается `RoundManager.OnBombPlanted()`.

Defuse:
- `BombDefuser` ждёт `reactionDelay` (8 с) от момента, когда увидел `bomb.IsPlanted`, затем запускает корутину.
- Через `defuseDuration` (5 с) повторно проверяет `bomb.IsPlanted` и вызывает `bomb.Defuse()`.
- `Bomb.Defuse()` срабатывает только из `Planted`, вызывает `OnBombDefused()`.

Взрыв: `Bomb.Update` уменьшает `remaining`; при `<= 0` — `Explode()`, только из `Planted`, затем `OnBombExploded()`.

Отмена/защита:
- plant отменяется только убыванием прогресса; отдельного «cancel» нет;
- `Plant()` и `Defuse()`/`Explode()` проверяют текущий `BombState` и игнорируют повторный вызов;
- корутина обезвреживания не отменяется при взрыве, но `IsPlanted` уже `false`, поэтому `Defuse()` — no-op;
- `BombDefuser.OnDestroy` вызывает `StopAllCoroutines()`.

## 5. Ограничения single-player прототипа

- Обезвреживание выполняет бот `BombDefuser` по таймеру, с проверкой расстояния до бомбы (`maxDistance = 8`) и состояния `BombPlanted`, но без видимости и участия игрока. При значениях по умолчанию 8 + 5 = 13 с < 40 с, поэтому если бота не убить, обезвреживание успевает раньше взрыва.
- Сеть отсутствует: всё состояние локальное, `RoundManager.Instance` — статический синглтон, при перезагрузке сцены создаётся заново.
- Отслеживается смерть только одного объекта с тегом `Player`; нет проверки, что это атакующий, и нет ботов-атакующих. Любая смерть игрока трактуется как `attackers eliminated`, в том числе после plant.
- `Bomb.PickUp` и plant разрешены только в `RoundState.Playing`; во время `FreezeTime` и `RoundOver` прогресс установки сбрасывается.
- Один `Bomb`, один сериализованный `BombSite` (HUD упоминает «site A»); массив сайтов не поддерживается.
- `RoundTimer.Expired` объявлен, но `RoundManager` его не подписывает — используется опрос `IsExpired`.
- Нет экономики, респавна и счёта раундов; рестарт — полная перезагрузка активной сцены через `restartDelay` (5 с).
- Дублирование правил: `GameRules.GetRoundResult` не связано с фактическим `EndRound`.

# Faceless — документация проекта

2D narrative adventure про Анну: квартира → офис → больница. Материал для защиты дипломного проекта: технологии, архитектура кода, назначение файлов, ключевые потоки и типичные вопросы комиссии.

**Unity:** 6000.3.5f1 (Unity 6)  
**Студент:** Басов А.А.

---

## Содержание

1. [Технологии](#1-технологии)
2. [Архитектура кода (ООП)](#2-архитектура-кода-ооп)
3. [Структура проекта](#3-структура-проекта)
4. [Файлы по назначению](#4-файлы-по-назначению)
5. [Ключевые потоки](#5-ключевые-потоки)
6. [Типичные вопросы на защите](#6-типичные-вопросы-на-защите)
7. [Устный доклад (1–2 минуты)](#7-устный-доклад-12-минуты)
8. [Сборка и запуск](#8-сборка-и-запуск)
9. [Что ещё не доделано](#9-что-ещё-не-доделано)

---

## 1. Технологии

### Движок и язык

| Технология | Версия / роль |
|---|---|
| **Unity** | 6000.3.5f1 (Unity 6) |
| **C#** | Основной язык логики игры |
| **URP** (Universal Render Pipeline) | 2D-рендер, освещение, постобработка |
| **Unity 2D** | Sprite, Tilemap, Physics2D, Animation 2D |

### Unity-пакеты (`Packages/manifest.json`)

- **TextMesh Pro (TMP)** — весь UI-текст (мысли, квесты, диалоги, меню)
- **Unity UI (uGUI)** — Canvas, Button, Slider, Image
- **Input System** — поддержка Esc в паузе (совместно с legacy Input)
- **Physics2D** — движение игрока, коллайдеры объектов
- **2D Animation / Aseprite / PSD Importer** — работа со спрайтами
- **Timeline** — подключён; основная логика катсцен через корутины, не через Timeline

### Вспомогательные инструменты

- **PlayerPrefs** — сохранение громкости (`GameSettings`)
- **Editor-скрипты** — сборка EXE, подготовка сцен (`Assets/Editor/`)

### Формулировка для защиты

> Игра — 2D narrative adventure на Unity 6 с URP, логика на C#, UI на TextMesh Pro и uGUI, физика через Physics2D, настройки сохраняются в PlayerPrefs, сборка — standalone Windows EXE через Editor-меню.

---

## 2. Архитектура кода (ООП)

### Общая идея

Проект построен как **сцено-ориентированная игра** с **компонентной архитектурой Unity** (каждый `MonoBehaviour` — компонент на GameObject) + **слой общих сервисов** (статические классы и синглтоны).

```
┌─────────────────────────────────────────────────────────────┐
│  Сцены: 00_MainMenu → 01_Office → 02_Office → 03_Hospital   │
└─────────────────────────────────────────────────────────────┘
                              │
        ┌─────────────────────┼─────────────────────┐
        ▼                     ▼                     ▼
   GameFlow              GameScenes            GameSettings
   SceneFadeTransition   HospitalChapter1State  OfficePlayerLock
        │                     │
        ▼                     ▼
   GameManager ──► QuestManager ──► UIManager
   PauseMenuController
        │
        ▼
   PlayerController + PlayerInteraction ──► IInteractable
        │
        ▼
   *LocationBootstrap ──► *Sequence (катсцены)
```

### Принципы ООП в проекте

#### 1. Инкапсуляция

- Настройки звука скрыты в `GameSettings`; наружу — только `SetMasterVolume`, `GetEffectiveSfxVolume`
- Состояние больницы — в `HospitalChapter1State` (флаги сцен 1.1/1.2, выбранная ветка)
- Блокировка игрока — в `OfficePlayerLock` (счётчик `lockCount`, не один bool)

#### 2. Абстракция (интерфейсы)

```csharp
// IInteractable — контракт «можно нажать E»
public interface IInteractable {
    string GetPrompt();
    void Interact();
    float GetInteractionRange();
}

// IInteractionAvailability — можно ли сейчас взаимодействовать
public interface IInteractionAvailability {
    bool IsInteractionAvailable();
}
```

`PlayerInteraction` знает только интерфейс — не знает, будильник это или дверь.

#### 3. Полиморфизм

- `AlarmClock`, `Fridge`, `HospitalDoorInteractable`, `OfficeComputerInteractable` — все реализуют `IInteractable`, но `Interact()` у каждого свой
- `InteractableObject` — базовый класс для простых объектов «осмотреть → показать мысль»

#### 4. Наследование (ограниченно)

- Unity-стиль: наследование от `MonoBehaviour`, без глубоких иерархий
- Базовый `InteractableObject` для однотипных объектов; сложные сценарии — отдельные классы

#### 5. Композиция (главный подход Unity)

- Логика разбита на компоненты на GameObject или на «менеджере локации»
- `HospitalLocationBootstrap` **добавляет** нужные sequence-компоненты, а не наследует их

### Паттерны проектирования

| Паттерн | Где используется |
|---|---|
| **Singleton** | `GameManager`, `QuestManager`, `UIManager`, `PauseMenuController` |
| **Static Service / Facade** | `GameFlow`, `GameSettings`, `GameScenes`, `OfficeUiHelper` |
| **Strategy (enum + ветки)** | `HospitalPlayerPath`: Investigation / Therapy |
| **State (статические флаги)** | `HospitalChapter1State` |
| **Observer (события)** | `GameSettings.VolumeChanged` → `AlarmClock` обновляет громкость |
| **Template Method (корутины)** | `HospitalScene11Sequence`, `OfficeFinaleSequence` — пошаговые сцены |
| **Factory-like (UI)** | `OfficeUiHelper.CreateButton`, `GameMenuUi.CreateMenuCanvas` |

---

## 3. Структура проекта

```
Faceless_URP/
├── Assets/
│   ├── 00_Scenes/          — сцены игры
│   ├── 01_Scripts/         — вся игровая логика (61 файл)
│   ├── 02_Sprites/         — графика (квартира, офис, больница)
│   ├── Editor/             — инструменты Unity Editor
│   └── Resources/          — спрайты для runtime-загрузки
├── ProjectSettings/
├── Packages/manifest.json
└── README.md
```

### Сцены и порядок в Build Settings

| Сцена | Файл | Содержание |
|---|---|---|
| Главное меню | `00_MainMenu` | Старт, настройки, выход |
| Квартира | `01_Office` | Пролог: будильник, чай, выход |
| Офис | `02_Office` | Звонки, номенклатура, синкопа |
| Больница | `03_Hospital` | Глава 1: пробуждение, выбор, палата 214 |

> **Важно:** сцена квартиры называется `01_Office` — историческое имя, по сюжету это **квартира Анны**.

---

## 4. Файлы по назначению

### Ядро и навигация

| Файл | Назначение |
|---|---|
| `GameScenes.cs` | Константы имён сцен, проверка «это геймплей?» |
| `GameFlow.cs` | Старт игры, возврат в меню, выход, сброс состояния перед сменой сцены |
| `SceneFadeTransition.cs` | Плавная загрузка с чёрным экраном (`AsyncOperation`) |
| `GameManager.cs` | Синглтон между сценами; запуск пролога и первого квеста |
| `GameSettings.cs` | Громкость Master/Music/SFX → PlayerPrefs + событие `VolumeChanged` |

### Игрок

| Файл | Назначение |
|---|---|
| `PlayerController.cs` | WASD/стрелки → `Rigidbody2D.linearVelocity` |
| `PlayerInteraction.cs` | `OverlapCircleAll` → ближайший `IInteractable` → [E] |
| `PlayerAnimator.cs` | Анимация ходьбы |
| `OfficePlayerLock.cs` | Блокировка движения/взаимодействия во время катсцен (ref-count) |

### UI

| Файл | Назначение |
|---|---|
| `UIManager.cs` | Мысли персонажа + подсказка [E] |
| `TypewriterEffect.cs` | Эффект «печатающегося» текста |
| `GameMenuUi.cs` | Общие элементы меню (кнопки, слайдеры) |
| `OfficeUiHelper.cs` | Программное создание overlay-UI для катсцен |
| `MainMenuController.cs` | Главное меню |
| `PauseMenuController.cs` | Esc: пауза, настройки, меню, выход |
| `FinaleMenuUi.cs` | Кнопки «Главное меню» и «Выход» на экранах концовок |

### Квесты

| Файл | Назначение |
|---|---|
| `QuestManager.cs` | Показ/завершение квеста на панели UI |
| `QuestAreaTrigger.cs` | Триггер зоны для смены квеста |

### Квартира (пролог)

| Файл | Назначение |
|---|---|
| `AlarmClock.cs` | Первый квест: выключить будильник |
| `Fridge.cs`, `Sink.cs`, `Mirror.cs` | Бытовые интерактивы |
| `KitchenCabinet.cs`, `KitchenTrigger.cs` | Кухня, чай |
| `TeaPreparation.cs` | Мини-сценарий приготовления чая |
| `BathroomTrigger.cs` | Ванная |
| `SceneTransitionInteractable.cs` | Выход из квартиры → офис + катсцена автобуса |
| `SceneLightingManager.cs` | Освещение по зонам |

### Офис

| Файл | Назначение |
|---|---|
| `OfficeLocationBootstrap.cs` | Инициализация офиса: пауза, коллайдеры, системы |
| `OfficePhoneSystem.cs` | Цепочка звонков + мини-игра «ЗАПИСАТЬ» |
| `OfficeDeskPhoneInteractable.cs` | Точка входа в звонки |
| `OfficeComputerInteractable.cs` | Включение компьютера |
| `OfficePrinterInteractable.cs` | Принтер |
| `OfficeNomenclatureMinigame.cs` | Мини-игра номенклатуры |
| `OfficeNomenclatureDeskInteractable.cs` | Запуск мини-игры |
| `OfficeFinaleSequence.cs` | Синкопа → переход в больницу |
| `OfficeAmbienceZone.cs` | Звуковые зоны |
| `OfficeSpriteBank.cs`, `OfficeSprites.cs` | Загрузка спрайтов офиса |

### Больница

| Файл | Назначение |
|---|---|
| `HospitalLocationBootstrap.cs` | Старт локации: spawn, коллайдеры, sequence-компоненты |
| `HospitalChapter1State.cs` | Enum ветки + флаги прогресса главы 1 |
| `HospitalScene11Sequence.cs` | Сцена 1.1: белый шум, врач, «моргни» |
| `HospitalScene11DoctorActor.cs` | Показ/скрытие спрайта врача |
| `HospitalScene12Choice.cs` | Сцена 1.2: выбор А/Б за 15 сек |
| `HospitalInvestigationPathSequence.cs` | Ветка А — расследование |
| `HospitalTherapyPathSequence.cs` | Ветка Б — терапия, титр «ДОБРОВОЛЬНЫЙ ПАЗЛ» |
| `HospitalWardController.cs` | Включение палаты 214, квесты ветки А |
| `HospitalFinaleSequence.cs` | Финал ветки А (дверь палаты) |
| `HospitalBedSitUpInteractable.cs` | Подняться с кровати |
| `HospitalPillowInteractable.cs` | Подушка |
| `HospitalChartInteractable.cs` | Карта/история болезни |
| `HospitalChartFocusInteractable.cs` | Фокус на карте |
| `HospitalDoorInteractable.cs` | Дверь палаты |
| `HospitalDoctorInteractable.cs` | Диалог с врачом |
| `HospitalThoughtInteractable.cs` | Объекты с мыслями |
| `HospitalMinigameUi.cs` | UI мини-игр больницы |

### Общие утилиты

| Файл | Назначение |
|---|---|
| `IInteractable.cs` | Интерфейсы взаимодействия |
| `InteractableObject.cs` | Универсальный «осмотреть объект» |
| `SolidSpriteCollider.cs` | Авто BoxCollider2D по спрайту |
| `PixelSpriteLibrary.cs` | Кэш спрайтов из Resources |
| `MenuSprites.cs` | Спрайты главного меню |

### Editor (не в билде, только в Unity)

| Файл | Назначение |
|---|---|
| `BuildGameMenu.cs` | **Faceless → Собрать игру (Windows EXE)** |
| `PrepareMainMenuSceneMenu.cs` | Создание сцены меню |
| `PrepareOfficeSceneMenu.cs` | Подготовка офиса |
| `PrepareHospitalSceneMenu.cs` | Подготовка больницы |
| `HospitalLevelBuilder.cs` | Сборка уровня больницы в редакторе |
| `HospitalSpriteMakeTransparent.cs` | Обработка спрайтов |
| `OfficeSpriteBankMenu.cs` | Меню спрайтов офиса |

---

## 5. Ключевые потоки

### Старт игры

1. `MainMenuController` → кнопка «Играть»
2. `GameFlow.StartNewGame()` → сброс состояния → `SceneFadeTransition` → `01_Office`
3. `GameManager.Start()` → `PauseMenuController.EnsureForGameplay()` → квест «Выключить будильник»

### Взаимодействие с объектом

1. `PlayerInteraction.Update()` — `Physics2D.OverlapCircleAll`
2. Поиск ближайшего объекта с `IInteractable`
3. Проверка `IInteractionAvailability` (например, дверь только при нужном квесте)
4. `UIManager.ShowInteractionPrompt("[E] ...")`
5. По нажатию E → `Interact()`

### Квестовая цепочка (квартира → офис)

Примерно: будильник → чай/зеркало → выход из квартиры → «Включить компьютер» → звонки → номенклатура → синкопа → больница.

`QuestManager.CompleteAndShowQuest(old, new)` — завершить старый (зачёркнуть) и показать новый.

### Больница — сюжетная развилка

```
HospitalLocationBootstrap.Start()
    → HospitalScene11Sequence.Play()          // 1.1 пробуждение
        → HospitalScene12Choice               // 1.2 выбор 15 сек
            ├─ А Investigation → HospitalInvestigationPathSequence → палата 214
            └─ Б Therapy       → HospitalTherapyPathSequence → титр концовки
```

Состояние хранится в **статическом** `HospitalChapter1State` (живёт в одной игровой сессии; сбрасывается в `GameFlow.PrepareForSceneChange`).

| Ветка | Enum | Сюжет |
|---|---|---|
| А | `HospitalPlayerPath.Investigation` | «Кто я? Не помню...» → расследование, палата 214 |
| Б | `HospitalPlayerPath.Therapy` | «Помню падение. Внутри пусто» → терапия, диспансер |

Если игрок не выбрал за 15 секунд — по умолчанию ветка Б.

### Пауза (Esc)

- `PauseMenuController` — `DontDestroyOnLoad`, пересоздаётся/сбрасывается при смене сцены
- `Time.timeScale = 0` при открытии меню
- Работает во всех геймплей-сценах через `EnsureForGameplay()`

### Блокировка игрока в катсценах

- `OfficePlayerLock.Lock()` / `LockAt(position)` — отключает `PlayerController` и `PlayerInteraction`, замораживает `Rigidbody2D`
- Счётчик `lockCount` — вложенные катсцены не разблокируют игрока раньше времени
- `ForceUnlock()` / `ResetAll()` — при смене сцены или выходе в меню

### Переход между сценами

- `SceneFadeTransition.BeginLoadScene()` — чёрный экран → `LoadSceneAsync` → снятие затемнения
- `GameFlow.PrepareForSceneChange()` — сброс `timeScale`, lock, `HospitalChapter1State`, уничтожение `GameManager`

---

## 6. Типичные вопросы на защите

**Почему Unity, а не другой движок?**  
2D narrative с UI, физикой, катсценами и быстрой сборкой EXE; URP даёт контроль над 2D-графикой; большая документация и экосистема.

**Почему синглтоны (`Instance`)?**  
QuestManager и UIManager привязаны к Canvas сцены; GameManager и PauseMenu — между сценами. Это стандартный Unity-подход для глобального доступа без DI-фреймворка.

**Почему интерфейс `IInteractable`, а не один большой switch?**  
Open/Closed: новый объект = новый компонент с `Interact()`, без правки `PlayerInteraction`.

**Как реализован выбор в больнице?**  
UI с двумя кнопками + таймер 15 сек; результат в `HospitalChapter1State.Path`; если не выбрал — по умолчанию ветка Б (терапия).

**Как блокируется игрок в катсцене?**  
`OfficePlayerLock.Lock()` отключает контроллер и взаимодействие, замораживает Rigidbody2D. Ref-count не даёт разблокировать раньше времени.

**Где хранятся настройки?**  
`PlayerPrefs` — ключи `Faceless_MasterVolume` и т.д.; при старте `[RuntimeInitializeOnLoadMethod]` загружает и применяет.

**Как собирается EXE?**  
Editor-меню `Faceless → Собрать игру (Windows EXE)` → `BuildPipeline.BuildPlayer` → сцены из `EditorBuildSettings`, первой всегда `00_MainMenu`.

**Почему UI катсцен создаётся кодом (`OfficeUiHelper`), а не префабами?**  
Гибкость для narrative: длинные тексты, таймеры, кнопки выбора без дублирования десятков префабов; единый стиль overlay.

**Что такое Bootstrap (`*LocationBootstrap`)?**  
Точка входа локации: сброс lock, пауза, коллайдеры, подключение sequence-систем. Отделяет «настройку сцены» от логики объектов.

**Как работает коллизия интерактивов?**  
`SolidSpriteCollider` создаёт `BoxCollider2D` по размеру спрайта в **локальных** координатах; вызывается из bootstrap при старте локации.

**Как работает звук будильника при изменении громкости?**  
`GameSettings.VolumeChanged` — событие; `AlarmClock` подписан и обновляет громкость `AudioSource` на лету.

---

## 7. Устный доклад (1–2 минуты)

> Проект **Faceless** — 2D narrative adventure на **Unity 6 + URP**, язык **C#**. Игра состоит из четырёх сцен: главное меню, квартира-пролог, офис и больница.
>
> Архитектура **компонентная**: игрок (`PlayerController`, `PlayerInteraction`) взаимодействует с объектами через интерфейс **`IInteractable`**. Квесты ведёт **`QuestManager`**, UI мыслей — **`UIManager`**. Переходы между сценами — **`GameFlow`** и **`SceneFadeTransition`**.
>
> В больнице реализована **сюжетная развилка** (enum `HospitalPlayerPath`): расследование или терапия; состояние главы — **`HospitalChapter1State`**. Катсены — **корутины** с блокировкой игрока через **`OfficePlayerLock`**.
>
> Настройки звука — **`GameSettings`** + PlayerPrefs. Сборка — standalone **Windows EXE** через Editor-скрипт.
>
> Применены принципы ООП: **инкапсуляция** сервисов, **полиморфизм** через интерфейсы взаимодействия, **композиция** MonoBehaviour-компонентов на сценах.

---

## 8. Сборка и запуск

### В Unity Editor

1. Открыть проект в Unity 6000.3.5f1
2. Запустить сцену `Assets/00_Scenes/00_MainMenu.unity` (Play)

### Сборка Windows EXE

1. Меню **Faceless → Собрать игру (Windows EXE)**
2. Выбрать папку для билда (по умолчанию `Builds/Windows/`)
3. Запустить `Faceless.exe`

### Управление

| Действие | Клавиши |
|---|---|
| Движение | WASD / стрелки |
| Взаимодействие | E |
| Пауза / меню | Esc |
| Продолжить катсцену | ЛКМ / Пробел |

---

## 9. Что ещё не доделано

По сценарию главы 1 (`Assets/02_Sprites/Hospital/CHAPTER1_STRUCTURE.txt`):

| Раздел | Статус |
|---|---|
| Сцена 1.1 — пробуждение | Готово |
| Сцена 1.2 — выбор А/Б | Готово |
| Глава 2А — палата 214 | Частично (подъём, тумбочка, окно, дверь) |
| Глава 2А.2 — коридор | Не сделано |
| Глава 2А.3 — головоломка заколки | Не сделано |
| Глава 2Б — палата №7 | Не сделано (есть только титр после 1.2) |

---

## Перед защитой — чеклист

1. Открыть в Unity сцены по порядку и проговорить, какой скрипт на каком объекте висит
2. Показать `PlayerInteraction.cs` + любой `*Interactable.cs` — пример ООП
3. Показать `HospitalScene12Choice.cs` — UI + таймер + развилка
4. Не путать `01_Office` (квартира) и `02_Office` (офис)
5. Прогнать EXE: Esc в офисе/больнице, кнопки на концовках, коллизии

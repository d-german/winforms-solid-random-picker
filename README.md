# RandomPicker

A modern Windows Forms (.NET 8) teaching application that randomly picks one item from a fully configurable list. Change `appsettings.json` to pick students, restaurants, raffle winners, or anything else — **zero code changes required**. Built as a classroom example of SOLID design, Dependency Injection, MVP architecture, the Strategy pattern (twice), async/await, immutable records, and railway-oriented programming with `Result<T>`.

---

## Architecture

### Project Dependencies

```mermaid
graph TD
    App["<b>RandomPicker.App</b><br/>WinForms · net8.0-windows<br/>MainForm · Program.cs"]
    Core["<b>RandomPicker.Core</b><br/>net8.0 · no WinForms reference<br/>Abstractions · Models · Services<br/>Strategies · Presenter"]
    Infra["<b>RandomPicker.Infrastructure</b><br/>net8.0<br/>JsonItemRepository<br/>SystemRandomProvider · SystemClock"]
    Tests["<b>RandomPicker.Tests</b><br/>xUnit · NSubstitute<br/>26 deterministic unit tests"]

    App -->|depends on| Core
    App -->|depends on| Infra
    Infra -->|depends on| Core
    Tests -->|tests| Core
    Tests -->|tests| Infra

    style Core fill:#1e3a5f,color:#fff,stroke:#4a90d9
    style App fill:#2d5a27,color:#fff,stroke:#6abf69
    style Infra fill:#5a3a1e,color:#fff,stroke:#d9944a
    style Tests fill:#3a1e5a,color:#fff,stroke:#9a4ad9
```

### Key Abstractions (Core)

```mermaid
classDiagram
    direction LR

    class ISelectionStrategy {
        <<interface>>
        +string Name
        +PickItem Pick(items)
    }
    class IAnimationStrategy {
        <<interface>>
        +string Name
        +RunAsync(canvas, items, winner, ct)
    }
    class IStrategySelector~T~ {
        <<interface>>
        +T Current
        +Select(name)
        +IReadOnlyList AvailableNames
    }
    class IPickerService {
        <<interface>>
        +PickAsync(ct) Result~PickResult~
        +IReadOnlyList History
    }
    class IPickerView {
        <<interface>>
        +SetTitle(title)
        +SetBusy(busy)
        +SetAvailableStrategies(...)
        +SpinClicked event
        +AnimationStrategyChanged event
    }
    class IAnimationCanvas {
        <<interface>>
        +SetItems(items)
        +HighlightItem(index)
        +UpdateItemLabel(index, label)
        +ShowWinner(name)
    }
    class IItemRepository {
        <<interface>>
        +GetItemsAsync(ct) Result~list~
    }

    IStrategySelector~T~ --> ISelectionStrategy : T = ISelectionStrategy
    IStrategySelector~T~ --> IAnimationStrategy : T = IAnimationStrategy
    IPickerService ..> ISelectionStrategy : uses via selector
    IPickerView --> IAnimationCanvas : Canvas property
```

### Runtime Strategy Switching Flow

```mermaid
sequenceDiagram
    actor User
    participant Form as MainForm
    participant Presenter as PickerPresenter
    participant Selector as IStrategySelector&lt;T&gt;
    participant Strategy as ISelectionStrategy

    User->>Form: Changes ComboBox to "RoundRobin"
    Form->>Presenter: SelectionStrategyChanged("RoundRobin")
    Presenter->>Selector: Select("RoundRobin")

    User->>Form: Clicks Spin
    Form->>Presenter: SpinClicked
    Presenter->>Selector: Current
    Selector-->>Presenter: RoundRobinSelectionStrategy
    Presenter->>Strategy: Pick(items)
    Strategy-->>Presenter: PickItem("Carol")
    Presenter->>Form: AnimateLandingOn("Carol")
```

---

## Quick Start

```bash
# Build all projects
dotnet build

# Run the app
dotnet run --project RandomPicker.App

# Run all tests
dotnet test
```

---

## How to Customize

Edit `RandomPicker.App/appsettings.json`:

```json
{
  "App": {
    "Title":             "Who's Next?",       // Window title and header label
    "SpinButtonLabel":   "Spin!",             // Text on the Spin button
    "SelectionStrategy": "Random",            // "Random" | "RoundRobin"
    "AnimationStrategy": "SlotMachine",       // "SlotMachine" | "Race"
    "Items": [ "Alice", "Bob", "Carol", "Dave", "Eve" ]
  }
}
```

The file is watched for changes (`reloadOnChange: true`). Restart the app to apply strategy changes; the title and items hot-reload instantly.

---

## Patterns Demonstrated

| Pattern | Where | Teaching point |
|---------|-------|----------------|
| **Strategy** (selection) | `ISelectionStrategy` + `RandomSelectionStrategy`, `RoundRobinSelectionStrategy` | Same interface, two algorithms, swapped at runtime from config |
| **Strategy** (animation) | `IAnimationStrategy` + `SlotMachineAnimationStrategy`, `RaceAnimationStrategy` | Two orthogonal Strategy hierarchies in the same app |
| **Factory / Keyed DI** | `Program.cs` `AddKeyedSingleton` | .NET 8 native keyed services; no switch statements |
| **Observer / Events** | `IPickerView.SpinClicked`, `StopClicked` | Presenter subscribes; Form raises; zero coupling |
| **Options pattern** | `IOptions<AppSettings>` + `IOptionsMonitor<AppSettings>` | Config binding + hot-reload |
| **Repository** | `IItemRepository` → `JsonItemRepository` | Hides data source; swap to DB/REST without touching the service |
| **MVP (Passive View)** | `PickerPresenter` + `IPickerView` | All logic in testable presenter; Form is a dumb adapter |
| **Railway-Oriented** | `Result<T>` in `PickerService`, `JsonItemRepository`, `AppSettingsValidator` | `CSharpFunctionalExtensions`; Ensure/Map/Tap replace try/catch |
| **Immutability** | `PickItem`, `PickResult` (sealed records), `ImmutableList<PickResult>` | Value equality, thread-safe history |

---

## Six-Lecture Teaching Arc

| Lecture | Topic | Commit tag |
|---------|-------|-----------|
| 1 | WinForms + Generic Host + DI wiring | `lecture/01-host-wiring` |
| 2 | `appsettings.json` + Options pattern + repository | `lecture/02-config-options` |
| 3 | MVP: extract `IPickerView` + `PickerPresenter`; first presenter test | `lecture/03-mvp-presenter` |
| 4 | Strategy pattern + keyed DI + live dropdown | `lecture/04-strategy-keyed-di` |
| 5 | `async/await` + `CancellationToken` for animation | `lecture/05-async-animation` |
| 6 | `Result<T>` railway; remove all `try/catch` from business logic | `lecture/06-result-railway` |

---

## Testing

Every abstraction exists to make a class unit-testable without infrastructure. The test suite is itself documentation:

| Abstraction | Why it exists | Fake used in tests |
|-------------|--------------|-------------------|
| `IRandomProvider` | `Random.Next()` is non-deterministic | `NSubstitute.For<IRandomProvider>()` returns scripted values |
| `IClock` | `DateTimeOffset.UtcNow` changes every call | Returns a fixed `DateTimeOffset` |
| `IItemRepository` | File/DB access is slow and side-effectful | Returns an in-memory list |
| `IPickerView` | WinForms forms can't be instantiated in a unit test | NSubstitute substitute; assert `Received()` calls |
| `IAnimationStrategy` | Animation involves `Task.Delay` (slow) | Returns `Task.CompletedTask` immediately |

Run the tests:

```bash
dotnet test --logger "console;verbosity=normal"
```

---

## Extending — Add a New Strategy (OCP demo)

Adding a third selection strategy touches **zero existing files**:

### 1. Create the class (5 minutes)

```csharp
// RandomPicker.Core/Strategies/Selection/LeastRecentlyPickedStrategy.cs
using RandomPicker.Core.Abstractions;
using RandomPicker.Core.Models;

public sealed class LeastRecentlyPickedStrategy(IPickerService service) : ISelectionStrategy
{
    public string Name => "LeastRecent";

    public PickItem Pick(IReadOnlyList<PickItem> items)
    {
        var recentNames = service.History.Select(r => r.Winner.Name).ToHashSet();
        var notRecent = items.Where(i => !recentNames.Contains(i.Name)).ToList();
        return notRecent.Count > 0 ? notRecent[0] : items[0];
    }
}
```

### 2. Register in Program.cs (1 line)

```csharp
services.AddKeyedSingleton<ISelectionStrategy, LeastRecentlyPickedStrategy>("LeastRecent");
```

Also add `"LeastRecent"` to the `KnownSelectionStrategies` set.

### 3. Select it via config (0 code changes)

```json
"SelectionStrategy": "LeastRecent"
```

The same recipe applies to adding a new `IAnimationStrategy`.

---

## .NET 10 Upgrade Path

This project targets `net8.0` / `net8.0-windows`. To upgrade to .NET 10:

1. Change `<TargetFramework>net8.0</TargetFramework>` → `net10.0` in Core, Infrastructure, Tests.
2. Change `<TargetFramework>net8.0-windows</TargetFramework>` → `net10.0-windows` in App.
3. Run `dotnet restore`. All packages resolve automatically.
4. No API breaking changes affect this codebase. See `task notes` for full compatibility report.
   - **.NET 10 bonus**: Dark mode (`Application.SetColorMode`) and async forms (`Form.ShowAsync`) are now stable.

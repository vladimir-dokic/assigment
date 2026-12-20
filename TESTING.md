# Testing

## Approach

Three levels, each in its own project so they can be built and run separately:

| Project | What it checks | Speed / dependencies |
|---|---|---|
| `Assignment.Tests.Unit` | Pure logic: progress and total progress, random duration range, To-Do ordering, colour mapping, submit form, shell navigation | Milliseconds. No real threads, timers or `Thread.Sleep` - workers are driven by setting `Duration` / `Elapsed` directly, the runner is a fake |
| `Assignment.Tests.Integration` | Components together: `LoadersViewModel` + real `TaskWorkerRunner` + real background tasks; real submit form + real list | ~1 s. Tick interval is shortened (20 ms per "second") |
| `Assignment.Tests.UI` | The real `Assignment.exe` driven like a user (click, type, pick from the dropdown) | Slowest. Needs an interactive Windows desktop |

Design choices that make this testable (see the note in the assignment):

* `ThreadWorker` is a plain model with `Duration`, `Elapsed`, `Progress`, `Cancel()` and `Tick()`. It owns no timer or thread.
* `IWorkerRunner` / `TaskWorkerRunner` is the only part that ticks workers on background tasks. Its interval is a constructor argument.
* `IDurationProvider` hides the randomness (10-50 s), so the range and the boundaries are testable.
* Loaders start when the screen is activated and stop when it is closed (switching to To-Do), so no threads leak.
* Test categories (`Unit`, `Integration`, `UI`) are also set, so `--filter TestCategory=...` works across the whole solution.

Tests start from a clean state each time (new view model per test; a new application process per UI test) and do not depend on each other.

## Tools and why

* **MSTest 2** - already used by the provided skeleton tests, so they are filled in rather than ported. `[DataTestMethod]` / `[DataRow]` give data-driven tests.
* **Hand-written fakes** (`FakeWorkerRunner`, `FixedDurationProvider`) instead of a mocking library: the seams are two tiny interfaces, a fake is clearer than a mock set-up and adds no dependency.
* **FlaUI (UIA3)** - maintained, works directly with WPF through UI Automation, no separate driver service (unlike WinAppDriver). Lookups use `AutomationProperties.AutomationId`.
* **coverlet.collector** - code coverage for the unit tests.
* Projects were converted to **SDK-style** `net48` so `dotnet build` / `dotnet test` work from the command line.

## Running

```
dotnet test Assignment.Tests.Unit
dotnet test Assignment.Tests.Integration
dotnet test Assignment.Tests.UI # opens the app; do not touch the mouse/keyboard meanwhile
dotnet test Assignment.sln --filter TestCategory=Unit

dotnet test Assignment.Tests.Unit --collect:"XPlat Code Coverage"     # coverage report (Cobertura XML)
```

* UI tests need a Windows desktop session (not a locked screen or a service session). When a UI test fails, a screenshot and a UI-tree dump are saved in the test results directory (`TestResults/`).
* Verified locally on Windows [Version 10.0.19045.6466] with Visual Studio 2026 18.13.12: all unit, integration and UI tests pass.
* Unit-test coverage of the `Assignment` assembly is about 58 % of lines overall; the logic classes (`ThreadWorker`, To-Do ordering, view models) are at 85-100 %. The remainder is XAML and generated code, which only the UI tests exercise, and `TaskWorkerRunner`, which is covered by the integration tests.

## Assumptions

* A thread that **completed** (100 %) is still *active* - only a cancelled thread is excluded from Total progress. A completed thread cannot be cancelled any more (the button is disabled).
* Progress is `Elapsed / Duration * 100`, capped to 0-100; with a non-positive `Duration` it is 0. `Elapsed` counts whole seconds.
* The random duration is an integer in `[10, 50]`, both ends inclusive.
* Same-priority items keep their submit order; a new item goes after the last item with the same or higher priority (lower number).
* Submit requires a non-blank name (trimmed) and a chosen priority. After Submit the name is cleared and the priority is kept.
* The original `OneWayToSource` binding on the name box was changed to `TwoWay`, otherwise the box could not be cleared by the view model.
* Threads are initialised and started when the Loaders screen is opened (not at application start). Leaving the screen stops them; opening it again creates new threads with new random durations. Clicking "Loaders" while it is already shown does nothing.
* The To-Do list view model is created once, so entered items are kept when switching screens.
* The application starts with no screen selected; a screen appears only after a button click.

## Not covered

* **Colours in the UI tests.** The mapping 1 -> red, 2 -> yellow, 3 -> green is unit-tested (including the converter), but the UI tests do not read the rendered colour (UI Automation does not expose it reliably).
* **Real one-second timing.** Unit/integration tests use a short interval; the UI tests run with the real 1 s tick but never assert exact values - only states and relations (progress grows, a cancelled thread stays frozen, Total equals the average within rounding).
* **Thread scheduling / timing precision** (drift, behaviour under heavy load) - not asserted because it would make tests non-deterministic.
* **Visual layout, window resizing, accessibility, other DPI/themes.**
* `TaskWorkerRunner` is only tested through `LoadersViewModel` (integration), not in isolation.
* **Long text trimming** (`TextTrimming`) is purely visual, so no test checks it.

## Known limitations

* UI tests are inherently slower and more environment-dependent than the other two levels; they launch the application once per test (about 2-10 s each, as threads are random 10-50 s long).
* One UI test (`Cancel_StopsOnlyTheCancelledThread`) assumes the test finishes before the shortest possible thread (10 s) completes; on a very slow machine a thread could finish first.
* Dropdown items of the priority ComboBox are created lazily when it opens, so selecting an item right after expanding could fail intermittently with an index error. The UI tests therefore retry the selection (`SelectPriority`) until it succeeds.

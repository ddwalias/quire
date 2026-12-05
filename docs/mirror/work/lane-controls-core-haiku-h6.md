# Lane controls-core (haiku-h6) — checkpoint

- Owner: dispatched worker, Orca task `task_f5f29b77d279`; branch `feature/haiku-h6-ctrl` (worktree `haiku-h6-ctrl`, from `main`).
- Scope: `Quire.Controls.Core`, `Quire.Controls` (umbrella, the four recorded parks), `Quire.Controls.ExcelComponent`, `Quire.Controls.SolveBlock`.

## Landed

- `Quire.Controls.ExcelComponent` `ChartContainerModel.ClearTracesAndLimits` (87d7a79d0): exact. A block-scoped chart-object local and a block-scoped `ChartMinMax` keep Mathcad's local order.
- `Quire.Controls.Core` `RtfDocConstructor.PrepareRtf`: exact with a local receiver (`RtfDocConstructor constructor = new ...; return constructor.PopulateRtfTree(rtfTree);`). The chained `new(...).PopulateRtfTree(...)` form emits `call` where Mathcad emits `callvirt`; the local form emits `callvirt`. Gate PASS, 6033 checked (`release-il-515f2f7f5bd4`).

## Parks (each with 3 measured shapes)

| Member | Shapes measured | Result |
|---|---|---|
| `Quire.Controls.Core` `OleContainerModel_1.OleViewportSize` setter | 3: early-return with a reassigned named local; positive `||` with inline assignment; inline property reads | Mathcad re-reads the getter into slot 0 and loads `num` before the getter. Each shape differs in branch polarity, local slots, or a temporary. |
| `Quire.Controls.Core` `McdxSerializer.PackImage` | 3: method-scope lambdas; local functions; lambdas in a nested block | Mathcad keeps the display class in local 0 (`stloc`/`ldloc`); Roslyn emits `newobj; dup`. Local functions change the closure layout. |
| `Quire.Controls.ExcelComponent` `IChartAppOLE._VtblGap1_1/2_1/3_1` | 3: plain `extern`; `[SpecialName]`; `[MethodImpl((MethodImplOptions)3)]` (rejected, CS0591) | Mathcad: non-virtual `specialname rtspecialname runtime managed`. `extern` gives `newslot virtual cil managed`; `[SpecialName]` gives `abstract virtual`. |
| `Quire.Controls` `EngineeringDocument.SaveFileAndUpdateCWDState` | 3: inline `out var`; `extensionOut` declared first; early return on `ex != null` | Mathcad keeps the `SaveFile` result in local 2 and branches to one shared `ret`. Shapes 1 and 2 keep it on the stack (`dup`); shape 3 moves the local slots and the branch sense. |
| `Quire.Controls` `EngNoteContextData.KeyValuePairRegex` | 3: `[GeneratedRegex]` (gate FAIL, 11 rows: the generated nested `<RegexGenerator_g>` types have no Mathcad counterpart); static readonly `Regex` field; lazy `??=` static field | Mathcad's body is `ldsfld` of the generated nested type's `Instance`; no hand-written field matches that target, and the lazy form differs in body. |
| `Quire.Controls` `DimensionSelectorButton` `.ctor` | 4 placements: before the accessors (lambda `b__41_0`); after `_child` (`b__8_0`); after `SetIsSelected` (`b__46_0`); after fields, static accessors and events (IDENTICAL) | The body matches Mathcad in the final order, but it is parked: it creates `DimensionSelectorController`, whose `HandleMouseOverCell` writes `CommandParameter`, and that setter cannot match. Kept empty as on main. |
| `Quire.Controls` `DimensionSelectorButton.IDimensionSelectorView.CommandParameter` | 3: explicit get and set forwarders (extra explicit `get_CommandParameter`); public `new` property (public `get_`/`set_`, no explicit override); explicit property over the base DependencyProperty accessors (extra explicit `get_`) | Mathcad has only an explicit `set_` override; its base getter is virtual. Quire's base getter is non-virtual, so an explicit getter is required and adds a method. Stub kept as on main (throws). |

## Release IL

- Gate on the current state (`release-il-515f2f7f5bd4`): PASS, 6033 checked.

## Remaining

- `Quire.Controls.SolveBlock`: no stubs or parks.
- The parks above are the only open items in the assigned projects. The `DimensionSelectorButton` constructor and `CommandParameter` stubs are hand-written parks now (the generated stub lines were removed to match).

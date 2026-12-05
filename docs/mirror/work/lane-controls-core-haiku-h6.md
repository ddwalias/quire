# Lane controls-core (haiku-h6) — checkpoint

- Owner: dispatched worker, Orca task `task_f5f29b77d279`; branch `feature/haiku-h6-ctrl` (worktree `haiku-h6-ctrl`, from `main`).
- Scope: `Quire.Controls.Core`, `Quire.Controls` (umbrella, the four recorded parks), `Quire.Controls.ExcelComponent`, `Quire.Controls.SolveBlock`.

## Landed

- `Quire.Controls.ExcelComponent` `ChartContainerModel.ClearTracesAndLimits`: exact. The probe on the built DLL is identical to the original IL with a block-scoped chart-object local and a block-scoped `ChartMinMax`. The earlier park reason (call order and local slots) was wrong; the block keeps Mathcad's local order.

## Re-verified parks (measured)

| Member | Shapes measured | Result |
|---|---|---|
| `Quire.Controls.Core` `RtfDocConstructor.PrepareRtf` | 1: idiomatic body (gate) | Only difference: Mathcad `callvirt` on the private non-virtual `PopulateRtfTree`; Roslyn emits `call`. Shape 2 (local receiver) not measured. Parked, stub restored. |
| `Quire.Controls.Core` `OleContainerModel_1.OleViewportSize` setter | 3 (early-return with reassigned local; positive `||` with inline assignment; inline property reads) | Mathcad re-reads the getter into slot 0 and loads `num` before the getter. Each shape differs in branch polarity, local slot, or a temporary local. Parked. |
| `Quire.Controls.Core` `McdxSerializer.PackImage` | 3 (method-scope lambdas; local functions; lambdas in a nested block) | Mathcad keeps the display class in local 0; Roslyn emits `newobj; dup`. Local functions change the closure layout. Parked. |
| `Quire.Controls.ExcelComponent` `IChartAppOLE._VtblGap1_1` / `_2_1` / `_3_1` | 3 (plain `extern`; `[SpecialName]`; `[MethodImpl((MethodImplOptions)3)]`, rejected by CS0591) | Mathcad: non-virtual `specialname rtspecialname runtime managed`. `extern` gives `newslot virtual cil managed`; `[SpecialName]` gives `abstract virtual`. No C# spelling. Parked. |
| `Quire.Controls` `EngineeringDocument.SaveFileAndUpdateCWDState` | 2 (inline `out var`; `extensionOut` declared first) | Mathcad keeps the `SaveFile` result in local 2 (stloc/ldloc) and branches to one shared `ret`. Roslyn keeps it on the stack (`dup`) and emits `ret` at the exit. Only 2 shapes; third not measured. Parked. |
| `Quire.Controls` `EngNoteContextData.KeyValuePairRegex` | 1: `[GeneratedRegex]` (gate) | Gate FAIL, 11 rows: the nested `<RegexGenerator_g>...KeyValuePairRegex_0` (and `RunnerFactory`/`Runner`) have no Mathcad counterpart; the body `ldsfld` targets the Quire nested `Instance` field. Reverted to the park. Other shapes not measured. |
| `Quire.Controls` `DimensionSelectorButton` `.ctor` | 3 placements (before the accessors; after `_child`; after `SetIsSelected`) | Mathcad lambda `<.ctor>b__17_0`; Quire gives `b__41_0`, `b__8_0`, `b__46_0`. Field-initializer order matches; only the closure ordinal differs. Not landed; generated stub unchanged. Open. |
| `Quire.Controls` `DimensionSelectorButton.IDimensionSelectorView.CommandParameter` | 1: explicit get+set forwarders | Quire adds an explicit `get_CommandParameter` that Mathcad lacks: Mathcad's base `ButtonDropDown.get_CommandParameter` is `public final newslot virtual`, Quire's `ButtonDropDown.CommandParameter` is non-virtual (third-party DotNetBar, not owned here). Not landed; generated stub unchanged. Open. |

## Release IL

- Last full gate on the candidate (before reverting the regex park): `Release IL: FAIL; 6043 checked`, 11 failures, all in the `EngNoteContextData` regex rows (`release-il-769187a1defe`). The regex park is restored; the other changed members produced no failure rows.
- Earlier candidate (idiomatic `PrepareRtf` body, before it was parked): FAIL on that one member only, `6032 checked` (`release-il-868d1837ff90`).

## Remaining

- Open stubs in the assigned projects: `DimensionSelectorButton` constructor and `CommandParameter` (generated), plus the umbrella parks above.
- `Quire.Controls.SolveBlock`: no stubs or parks.
- `Quire.Controls.Core`: no open stubs; three parks above.
- `Quire.Controls.ExcelComponent`: `IChartAppOLE` gaps (3) parked.

# Lane: Quire.Calculation, EfiioCsharp, EfisixsigmaImpl, Componentsmgd, Controls.Worksheet (haiku, 20261204)

- Owner: Claude worker task_005bdef77bc2 (coordinator `orca_session_id:fdd6235e-0c22-404c-a221-3b766724035d`).
- Branch `feature/haiku-calc-20261203`; landed with `lane_merge.py` (main now at `c5ef66afd`).

## Landed (Release IL PASS for each project's batch)

| Project | Members | Commit on main | Release IL |
|---|---|---|---|
| Quire.EfiioCsharp | `Descriptor.Dimension` (get/set), `Descriptor(string,int,int)`, `Descriptor(int,int,int,int)`, `MakeA1Dimension`, `MakeR1C1Dimension`; `Properties.Resources` designer members | `6e8a57c93` | PASS, 100 checked |
| Quire.EfiioCsharp | `XL()` ctor, `updateStringTable`, `setXmlNodeValue`, `EstablishWorksheetContext` (5-arg) | `c26961a48`, `068ba57a5` | PASS |
| Quire.Componentsmgd | `VSDataValue` `GetSubmatrix`, `SetSubmatrix`, `Load(IStream)`, `Load(IStream,bool)`, `Save(IStream,bool)`, `Save(IStream,bool,bool)`; `McxComponent.FixInputs` | `74225f67b` | PASS, 109 checked |
| Quire.EfisixsigmaImpl | `DOE.FractFact.FractFact(string,bool)`, `Efi.Sixsigma.fractfact_`, `DOE.MonteCarlo.Sample_` parked (see below) | `7570ec315` | PASS, 207 checked |
| Quire.Controls.Worksheet | `PageBreakCommand` field declarations moved from generated stubs to the hand-written partial (no IL of their own) | `a95b04a06` | PASS, 3132 checked |
| Quire.Controls.Worksheet | `WorksheetViewModel.HandleItemAddedWithoutNotification` (exact, including its three closures) | `5e8d591cf` (rebased `c5ef66afd`) | PASS, 3132 checked |

Quire.Calculation: no open unblocked stubs; its 8 `MirrorBlocked` markers were not re-verified in this lane.

## Parks (recorded, with reasons in code)

- `DOE.FractFact.FractFact(string,bool)`: entry counts and branches match; Mathcad's loop index is in local slot 3 and the element in slot 5, while Roslyn's slot reuse puts the index in slot 5. Tried idiomatic `foreach`, an index loop over a copy, and an early `int` declaration.
- `Efi.Sixsigma.fractfact_`: Mathcad keeps the `uint` nfacts value on the evaluation stack across the `IsDimOf` check and the q computation. C# cannot express the stack-held value.
- `DOE.MonteCarlo.Sample_`: Mathcad loads `m_G` before storing `m_nomvals` into a local. Two extra instructions in Roslyn output.
- `EfiioCsharp.XL.GetWorksheetNodes`: Mathcad's row and cell scan lays out the blank-row exit differently; the first differing call is the BlankRows read at call 16.
- `EfiioCsharp.XL.SetWorksheetContents`: Mathcad keeps a loop int at local slot 7 ahead of the method-scope string; Roslyn allocates the string first.
- `EfiioCsharp.XL.writeExcelInIsolatedContext`: return inside try/finally; Roslyn spills V to a temporary before `leave`.
- `DOE.Anova.anovaTable(int)`: Mathcad's locals are the `-2` loop index (0), FactorAnova (1), row (2); Roslyn gives the method-scope row slot 0 whether declared late or hoisted.
- `DOE.Anova.l2rmap`: inner `for` with the `&&` condition; first `br.s` offset 23 in Mathcad vs 9 in Roslyn.
- `DOE.Anova.effect_ssb_subtotal`: runRows null/length check; Mathcad uses `brfalse` plus `beq`, Roslyn emits `bne.un` and two fewer instructions (217 vs 219).
- `DOE.Anova.anova_interactions(string[])`: array copy and index loop in place; loop body one byte shorter, so `br` targets are off by one (67 vs 68).
- `DOE.Anova.anova_interactions(int)`: bottom-tested enumerator loop; `br` targets one byte off (82 vs 83).
- `WorksheetViewModel.DirectionalMoveHandler(Direction, Vector)`: Mathcad allocates the closure display class for the foreach-body local before the collapsed-area test; Roslyn allocates it after. Second loop has one extra `ldloc` (223 vs 222 entries).

## Remaining (not attempted in this dispatch)

- Quire.EfisixsigmaImpl `DOE.Utils()` (about 8.5 KB of table-initializing IL).
- Quire.EfisixsigmaImpl `DOE.DoeAnlyz.BlocksInfo` and `FindDuplicates` (earlier parks: BlocksInfo duplicate at #30; FindDuplicates pattern-variable slots) — not re-verified.
- Quire.EfisixsigmaImpl `DOE.Effects.general_interaction_effect` (earlier park: `stloc.s` at #118) — not re-verified.
- Quire.EfisixsigmaImpl `DOE.Polyfit` `.ctor`, `Multidfit`, `getFitStatistics` (earlier parks: closure `b__29_0` vs `b__27_0`; try/catch leave off by one) — not re-verified.
- Quire.Controls.Worksheet `23` `MirrorBlocked` markers — not re-verified in this lane.
- Quire.EfiioCsharp three parks (`GetWorksheetNodes`, `SetWorksheetContents`, `writeExcelInIsolatedContext`) — not re-verified with alternate shapes.
- Quire.EfisixsigmaImpl FractFact, fractfact_, and Sample_ parks — not re-verified with alternate shapes.

## Notes

- The FractFact constructor's `foreach` over the copied array was rewritten as an index loop (same IL entry count, different local slot); the parked variant keeps that shape.
- Anova parks were committed as `c63e48abc` on main; the Anova `.g.cs` stubs were removed in the same commit, with `[MirrorStub]` kept on the hand-written parks.
- `MixedMode/*/x64` build intermediates from release gates are now ignored on main (`8be1ba14c`).
- Later landings on main: `Polyfit` constructor and `Multidfit` (`31ffc1379`), `DoeAnlyz.BlocksInfo` (`0849a17be`), `DOE.Utils()` (`8cf157e1b`), `Polyfit.getFitStatistics` (`88c7821a0`). Each passes Release IL for `Quire.EfisixsigmaImpl`.
- New parks this round: `DoeAnlyz.FindDuplicates` (Mathcad stores and reloads the right cell value; Roslyn emits `dup`) and `Effects.general_interaction_effect` (`callvirt` on a `new Permutations` receiver).
- Worker_done has not been sent. Not yet re-verified with `ildiff.py` and alternate shapes: Efisix `FractFact(string,bool)`, `Efi.Sixsigma.fractfact_`, `DOE.MonteCarlo.Sample_`, the five Anova parks, `DoeAnlyz.FindDuplicates`, `Effects.general_interaction_effect`; EfiioCsharp `GetWorksheetNodes`, `SetWorksheetContents`, `writeExcelInIsolatedContext`; the Worksheet `DirectionalMoveHandler(Direction, Vector)` park and its 23 `MirrorBlocked` markers; the 8 Calculation `MirrorBlocked` markers.

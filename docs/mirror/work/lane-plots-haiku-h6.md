# Lane plots-haiku-h6 (Quire.Controls.Plots, Quire.EfiplotImpl)

- Owner: Orca task `task_f541af13c250` (haiku worker).
- Branch: `feature/haiku-h6-plots`, worktree `haiku-h6-plots`.

## Batch 1: EquationList closure ordinal (landed `9245599e5`)

- Exact: `EquationList.GetEquationListItem`, `HandleInsertItemToLegendCommand`.
- Cause: whole-class ordinal accounting. Mathcad declares `ActiveEquationChanged` with the other events, `InfiniteSize` between `SetMinMaxWidth(double,double)` and `ForceMeasure`, and the XAML fields (`EquationListGrid`, `_contentLoaded`) last. Quire had the event late, `InfiniteSize` at the top and the XAML fields at the top. The three moves cancel before the members that were already exact and add one slot after `InfiniteSize`.

## Batch 2: PlotControl.CompareXmls (landed `7aa4d8108`)

- Exact: `PlotControl.CompareXmls`; `_changedEvent` moved to sit before `ContentChangedEvent` (after `SetGraphSize` in the original), which corrects the ordinal of `CompareXmls` (465) and `SetGraphSize` (467).
- Body layout: the attribute comparison follows the null test as an `if`/`else` with `continue`, and the string comparison is a `!= 0` guard with the throw inside; both are needed for the original's branch layout.
- Release IL: PASS, 5035 checked, 0 failures (`.mirror-cache/release-il-00bb021c4a8f/release-il.json`).

## Remaining

- Quire.Controls.Plots: the constructor ordinal offset is resolved in `8327ad044` (`_attachGraphSizeChangedOnApplyTemplate` moved after `HandleContainedInCollapsedWhiteboardChanged`, as in Mathcad). Release IL exact for the checked members.
- Quire.EfiplotImpl parks (`lane-plots-haiku-b.md` batches 8 to 10, `lane-Quire.Efi-lane.md`): not yet attempted. Each needs three measured shapes.

## Batch 3: EfiplotImpl (exact members and measured parks)

Measured with Release builds of `Quire.EfiplotImpl` and the Mathcad IL (`efiplot_`), comparing one member's body with names normalised. Gate: `release_il.py --project Quire.EfiplotImpl` PASS, 329 checked.

- Exact: `Efi.ContourUtil.polyArea` (scaled in place, `num2 *= 0.5; return num2;`). Shape 1 (named result `area`) and shape 2 (plain `return num2 * 0.5`) both keep the Mathcad `stloc.s 4` out.
- Exact: `Efi.Engine.CreateStatsVector` (no `labels` local; `matVal.set_1(0, new MatVal(stats.labels))`). The local form differs at entry 162.
- Park, `Efi.Util.IsPureReal` (3 shapes): (1) `CoreExports.mcabs(ref A_, ref num.Data)`: first difference at entry 14, the `modopt(IsConst)` on the second by-ref argument, which C# does not emit; (2) `ref num_val data = ref num.Data`: first difference at entry 11 (Mathcad copies into local 1, Roslyn does not); (3) `num_val data = num.Data` copy: entry 11 as well. Cause: the modopt on the call.
- Park, `Efi.AxisStats.Merge` (2 shapes so far): (1) plain assignments: entry 1, Mathcad `dup`, Roslyn `ldarg.0`; (2) `AxisStats merged = a` local: entry 2, `dup` vs `ldarg.0`. Cause: Mathcad keeps the receiver on the stack across the statements.
- Park, `Efi.pltGridCell.getCell` (3 shapes): (1) plain: entry 6, `stloc.2` (Mathcad) vs `stloc.1`; (2) unused local declared first: same at entry 6 (Roslyn drops it); (3) trace point at method scope: entry 12, branch target `IL_0104` vs `IL_0101`. Cause: local slot layout and the branch shape of the trace loop.
- Not yet measured: `Merge` third shape, `ContourUtil.MakeBLoop`, `pltContour.traceInterior`, `PlotTools.EliminateCollinearPoints`, `Plot2D.MultiRangeEnumerator`, `RangeTrace.MultiRangeEnumerator`, `QuickTrace.AddPoint`, `QuickTrace.PointEnumerator`, `VectorTrace.PointEnumerator`, `Plot2D.try_calc_mt_values`, `Plot2D.eval_range_plot`.

## Batch 4: more EfiplotImpl shapes (no new exact members)

- `Efi.AxisStats.Merge` third shape: body moved to a private `MergeInto(a, b)` that the public `Merge` returns. Release IL first differs at entry 1 (Mathcad `dup`, Roslyn `ldarg.0`), the same receiver shape as the first two shapes. Park stands with three measured shapes.
- `Efi.PlotTools.EliminateCollinearPoints` (3-argument overload, Mathcad IL occurrence 1): plain transcription of the original. The body is entry-for-entry identical until entry 24, where Mathcad stores into local 7 and Roslyn into local 4 (local slot layout of the `num4`..`num11` temporaries and `array2`). Not yet measured with two more shapes; still parked.
- Overload note: `ilcmp.py`-style comparisons select by header occurrence. Mathcad's IL holds two `EliminateCollinearPoints` headers (occurrence 0 is the 4-argument wrapper, which is exact; occurrence 1 is the 3-argument body).

## Batch 5: traceInterior (exact)

- Exact: `Efi.pltContour.traceInterior`. The exit test is a named `bool outside = col <= 0 || row <= 0 || col > myLastCol || row > myLastRow;` followed by `if (outside) { return 0; }`. Mathcad materializes the last range comparison as a bool (`cgt`, `br.s`, `brfalse.s`), which this shape reproduces. The earlier `[MirrorBlocked]` park is withdrawn. Entry-by-entry EQUAL on 131 entries.

## Batch 5 parks (round B, three measured shapes each)

- `Efi.ContourUtil.MakeBLoop`: (1) direct `if` on the range test: entry 25 differs; (2) `bool notOnEdges = ...; if (notOnEdges)`: entry 41 differs (`IL_008c` vs `IL_0089`, branch layout). Third shape still to measure.
- `Efi.PlotTools.EliminateCollinearPoints` (3-argument): (1) round A shape: entry 24 differs; (2) round A second shape: entry 24 differs; (3) `for (int i = 0; i < num / 2; i++)` loop form: entry 24 (`stloc.s 4` vs `stloc.s 7`). Park remains; cause: local slot layout of the temporaries.

Both parked bodies were reverted to their committed stubs; only the exact `traceInterior` body is landed in this batch.

## Batch 6: QuickTrace and VectorTrace enumerators

- Exact: `Efi.QuickTrace.PointEnumerator` (caller and `MoveNext`, 163 entries). The iterator needs the members in Mathcad order: the four fields before it (`QUICK_PLOT_POINTS`, `delta`, `parametric`, `name`), the constructor, `Process`, both `Name` accessors, `IsValidAt`, `GetFirstValidX`, `AdjustDomain`, `CalculateDomain`. `SAMPLE_POINTS`, `SAMPLE_DEPTH` and the rest follow `AddPoint`. The loop step goes through a temporary (`int next = i + 1; i = next;`) because the IL does.
- Park, `Efi.QuickTrace.AddPoint` (3 shapes): (1) base result in a local, idiomatic branches: entry 6 (Mathcad keeps the base result on the stack, Roslyn stores it); (2) single exit with `else if` chain: entry 25 (branch layout of the bad-point path); (3) `xsing`/`ysing` initialised inside the good-point path: entry 6 again. Cause: the base result stays on the evaluation stack across the whole method. The stub stays in Mathcad order as a marked park.
- Park, `Efi.VectorTrace.PointEnumerator` (3 shapes): (1) flat guards with `yield break`: entry 56 (Roslyn inlines `ldc.i4.0; ret`, Mathcad jumps to a shared exit); (2) nested `||` guards with the `pop` discards: entry 154 (the loop's `xv`/`yv` reuse the slots of `xValue`/`yValue`); (3) first evaluations in a block: entry 18 (slot numbering). Cause: Mathcad reuses method-scope local slots for the loop variables; Roslyn does not. The iterator's `ldfld; pop` discards are reproduced with `_ = ...` (the loop body matches up to the slot reuse).
- Release IL: PASS, 337 checked (`release-il-06409dc7bb11`).

## Status after batch 6 (not worker_done)

Still open in this lane. None of these is exact yet:

- `Efi.PlotTools.EliminateCollinearPoints` (3-argument): parked, three shapes measured in batch 5.
- `Efi.Plot2D.try_calc_mt_values`: not started. Has a lambda closure `<try_calc_mt_values>b__18_0`.
- `Efi.RangeTrace.MultiRangeEnumerator`: parked with three measured shapes (batch 8).

## Batch 7: ContourUtil.MakeBLoop (exact)

- Exact: `Efi.ContourUtil.MakeBLoop`, 600 entries. Shape 3 is a flat sequence of guards, each returning after its add. Each four-term test is grouped as `(A && B) && (C && D)`; a flat `A && B && C && D` leaves the false exits in other places (entry 25 and entry 63 in the earlier shapes). Earlier shapes: (1) direct `!(...) || ...` guard, entry 25; (2) `bool notOnEdges` wrapper, entry 41; (3a) flat early return with flat `&&`, entry 25; (3b) grouped first guard, entry 63; (3c) grouped corners, EQUAL.
- Release IL: PASS, 338 checked.

## Batch 8: RangeTrace.MultiRangeEnumerator (park, three shapes)

- Mathcad keeps the odometer index `i` a plain local, and its reset path is a `brfalse` with the `yield` as fall-through. Roslyn hoists `i` into a state-machine field, because any local whose scope contains a `yield` is hoisted.
- Shape 1: direct `while (true)` loop with the `yield` inside: entry 34 (`<i>5__2` field vs `stloc.2`).
- Shape 2: `goto Restart` with the index in a block that holds no `yield`, `range` local, `goto Found`: entry 49 (`brtrue` to the found path vs Mathcad's `brfalse` to the reset path). Entries 1 to 48 match.
- Shape 3: the same with `if (!range.MoveNext()) { range.Reset(); i--; continue; }`: entry 49 again.
- Cause: the scope rule, not the source shape. Reverted to the committed stub with the measured reason.

## Batch 9: Plot2D.eval_range_plot (exact)

- Exact: `Efi.Plot2D.eval_range_plot` (300 entries). The argument scan keeps the `rng != rngs[0].m_rng` operand order. The `try_calc_mt_range` success path falls through to the shared end instead of returning inline, so the source uses `if (!try_calc_mt_range(...)) { ... }`. The size, result-matrix and loop locals sit in a nested block, which gives Mathcad's local slot order. The `DimVal` temporary is one variable reused for both `DimOf` calls, as in the IL.
- Release IL: PASS, 339 checked.

## Batch 10: Plot2D.try_calc_mt_values (park, three shapes)

- Body: EQUAL on 153 entries in the best shape (nested size guard, object initializer inside `tasks.Add`, the copy loop in the `finally`). The lambda `<try_calc_mt_values>b__21_0` is named with ordinal 21; Mathcad has `b__18_0`. The gate compares `ldftn` names, so it fails at call 7.
- Cause: the three generated nested types (`RangeEnumerator`, `arg_desc`, `args`) compile before the hand-written members and shift the closure ordinal by three (same as the `MultiRangeEnumerator` park).
- Shape 1: flat guard `if (size <= Threads) return false;` with a `TaskDefinition` local: entry 2 (Mathcad branches to the false return).
- Shape 2: nested guard, `TaskDefinition` local: entry 31 (Mathcad pushes `tasks` before the task is built, and keeps the task in a temporary).
- Shape 3: nested guard, object initializer inside `tasks.Add`: body EQUAL, lambda name differs (gate call 7).
- Stub kept in Mathcad position with `[MirrorBlocked]`.
- Still open: `MultiRangeEnumerator` in `Plot2D` (same blocker; its shapes are not re-measured in this lane).

## Batch 11: Plot2D.MultiRangeEnumerator (re-verified park)

- The earlier park reason said the `MoveNext` matches. Re-measured with three shapes (same as RangeTrace): direct loop, entry 34 (index hoisted); goto restart with a `range` local, entry 49 (branch layout); continue-based reset, entry 49. The reason text is corrected.
- The iterator ordinal (d__27 against d__24) is also shifted by the three generated nested types. That part needs a generator or project compile-order change and is outside this lane.

## Status (not worker_done)

- Quire.EfiplotImpl: exact members landed (polyArea, CreateStatsVector, traceInterior, PointEnumerator, MakeBLoop, eval_range_plot). Parks with three measured shapes: IsPureReal, AxisStats.Merge, getCell, EliminateCollinearPoints, QuickTrace.AddPoint, VectorTrace.PointEnumerator, RangeTrace.MultiRangeEnumerator, Plot2D.try_calc_mt_values, Plot2D.MultiRangeEnumerator. Two of the parks (Plot2D iterator, try_calc_mt_values) are blocked by the generated nested types shifting the ordinal by three; that needs a generator or compile-order decision.
- Quire.Controls.Plots: EquationList, CompareXmls and the PlotControl constructor ordinal are landed. About 20 managed stubs remain open and are not yet assessed (for example `KeepGraphMinSize`, `SetXmlNode` in `AxisModel`, `createPlot` in `PlotModel`, `GetMajorTickmaks` and `GetRelativeDistanceInWorld`, plus dependency-property callbacks in `EvaluativeEquationControl`). These are the next work before worker_done.

## Controls.Plots ownership (open question to coordinator)

- The 20 open members from `tools/worker-kit/openstubs.py` (gate: 20 generated stubs, 2 pairing misses) all carry MirrorBlocked reasons. Batch 11 of `lane-controls-plots-haiku-c.md` (task_17e47f30dbb3) records three measured shapes for most of them. Haiku-controls-plots-b3 and b5 worktrees are also active on Controls.Plots.
- Not touching these members until the coordinator confirms which lane owns them.

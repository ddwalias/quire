# Lane plots-haiku-b (Quire.Controls.Plots, Quire.EfiplotImpl)

- Owner: Orca task `task_a187f7467e1a` (haiku worker).
- Branch: `feature/haiku-plots-20261203`, worktree `C:/Users/DuyDang/orca/workspaces/Quire/haiku-plots-20261203`.
- Baseline (`main` 99cc9f380): `release_il.py --base main --project Quire.Controls.Plots --project Quire.EfiplotImpl` PASS, 5186 checked; 94 generated stubs skipped, 16 pairing misses, 18 unchanged-unmatched.

## Batch 1 — Efi.Util (EfiplotImpl)

- Members: static fields `MARKER`, `NEG_MARKER`, `VAL_NEG_MARKER` with their initializers (so the `.cctor` exists), `ToDouble(object, int)`, `CheckDim`. Hand-written: `src/Quire.EfiplotImpl/Mirrored/Efi.Util.cs`; stubs removed from `Generated/Mirror/Efi.Util.g.cs`.
- Shapes: `ToDouble` uses `if (numVal == null || ((DimVal)numVal).IsReal != 1) { if (paramno >= 0) Raise; else return MARKER; } return numVal.Real;` (Mathcad shares one return block; the early-return form failed). The `(DimVal)` cast selects the `DimVal::get_IsReal` token.
- Release IL: PASS for EfiplotImpl (`--project Quire.EfiplotImpl`): 277 checked, 277 exact, 0 failures. Report: `.mirror-cache/release-il-09c43a1a8c27/release-il.json`.
- Parked (placeholder, `MirrorStub` + `MirrorBlocked`): `Util.IsPureReal`. Mathcad calls `CoreExports.mcabs` with its second `num_val&` argument carrying `modopt(IsConst)`, which C# cannot emit; the call target differs.
- Still open in Util: `FixOutliers` (5-argument `out` overload, calls `Median`, not attempted yet).

## Remaining mismatches / open work

- Quire.Controls.Plots: about 60 generated stubs open (PlotControl, VisualDataCollection, EquationList, TraceModel, PlotModel, PlotTrace/ViewModel static initializers, Plot3D axis helpers, Presenter.PlotPresenter.HandleEquationAdded). Not yet attempted in this lane.
- Quire.EfiplotImpl: remaining stubs listed in `docs/mirror/work/lane-Quire.Efi-lane.md` (parks re-verification pending).

## Attempt — PlotControl placeholders (re-verified parks)

- Four placeholders in `Mirrored/Controls.Plots.PlotControl.cs` were re-implemented from the decompile and checked with `--project Quire.Controls.Plots` (Release). None passed, so all were reverted and their `MirrorBlocked` parks kept:
  - `PlotControlLoaded`: first difference at #29 (`brfalse` 101 vs 100, Quire 163 entries, Mathcad 162). Mathcad keeps the `expressionsHidden` bool on the evaluation stack across the calls; a C# local is stored and reloaded. Park confirmed.
  - `ShowHidePseudoErrorFrame`: `bne.un.s` at #2 (Quire 57 entries, Mathcad 59). Park confirmed.
  - `PreserveGraphHeightAfterShowingBelowLegend`: `ble.s` at #25 (Quire 62, Mathcad 64); the early-return form differs from Mathcad's nested branch layout. Park confirmed.
  - `KeepGraphMinSize`: two shapes tried. Checking `PlotType` first fixed the field order, but the remaining difference is `callvirt` on `PlotTitle.get_ViewModel` where Mathcad emits `call` (PlotTitle is not sealed, and C# always emits `callvirt` for instance property calls). Park confirmed; this is a C#-emit limit.
- Release IL result for the candidate with these four members in place: FAIL, 4916 checked, 4 failures (all four above), so nothing from that attempt landed.

## Status at this checkpoint

- Landed: Efi.Util batch (`main` 1000dac6d).
- Re-verified parks: `Util.IsPureReal` (modopt IsConst on `mcabs`), and the four PlotControl members above.
- Not attempted yet: the remaining Quire.Controls.Plots stubs (VisualDataCollection, EquationList, TraceModel, PlotModel/PlotTrace/PlotViewModel static initializers, PlotAxis3D helpers, PlotPresenter.HandleEquationAdded, PlotControl members other than the four above, and the `FixOutliers` overload in EfiplotImpl.Util).
- Lane is incomplete; the remaining work continues in a follow-up batch.

## Batch 2 — EfiplotImpl (Plot, Plot2D.eval, ContourUtil)

- Exact: `Plot.validate_plot_limit`, `Plot2D.eval`, `ContourUtil.BGpoint`, `ContourUtil.get_nearest_in_vertex_value`.
- Shapes kept for Release IL: `validate_plot_limit` tests `IsNaN` as an if/else with the return in the else; `eval` stores into a local in the try block; `BGpoint` tests the sides with an if chain and declares `contour` after the four doubles; `get_nearest_in_vertex_value` declares the `out` locals before the probe.
- Release IL: PASS for EfiplotImpl (`--project Quire.EfiplotImpl`): 287 checked. Report: `.mirror-cache/release-il-cef4e2ad914e/release-il.json`.

## Batch 3 — EfiplotImpl (PlotTools smoothing)

- Exact: `PlotTools.adaptiveSmoothing` (both overloads).
- Shapes kept for Release IL: the delta parameters are copied into locals; `lastX`/`lastY`/`tailLength` are declared before the loop; the wrapper returns early when there are fewer than 3 rows.
- Parked: `PlotTools.EliminateCollinearPoints` (3-argument). Mathcad leaves the third `ys` value on the evaluation stack across the first `Math.Atan2` call; C# cannot emit that. The 4-argument public overload is exact.
- Release IL: PASS for EfiplotImpl: 289 checked. Report: `.mirror-cache/release-il-82641a2a7b24/release-il.json`.

## Batch 4 — EfiplotImpl (PlotTools parametric smoothing, Plot.eval_xy_plot, Plot2D.parametric_plot)

- Exact: `PlotTools.fill_center_pts`; `PlotTools.adaptiveParametricSmoothing` (3 overloads); `Plot.eval_xy_plot`; `Plot2D.parametric_plot`.
- Shapes kept for Release IL: delta parameters copied to locals (as in `adaptiveSmoothing`); tail locals declared before the loop; `eval_xy_plot` copies the `uint` tag into a local first; `parametric_plot` splits `Dim d = (a.m_dim = b.m_dim)` into a read and a store.
- Release IL: PASS for EfiplotImpl: 295 checked. Report: `.mirror-cache/release-il-0ecd54c8fc5b/release-il.json`.

## Batch 5 — EfiplotImpl (Plot2D.massageData, RangeTrace enumerators)

- Exact: `Plot2D.massageData`; `RangeTrace.PointEnumerator`; `RangeTrace.ArgumentEnumerator` (moved after `MultiRangeEnumerator` so its member ordinal matches Mathcad).
- `massageData` shapes kept for Release IL: `flags` and `inserted` are declared before the loops; the output `MatVal`s are inside `if (inserted > 0)`; the two early returns are separate `if`s.
- Parked (`MirrorStub` + `MirrorBlocked`): `RangeTrace.MultiRangeEnumerator` and `Plot2D.MultiRangeEnumerator`. Mathcad resumes inside its bottom-tested loop and jumps back to the outer loop head. The C# forms I tried emit a different state dispatch (`switch` targets and branch count). Plot2D's state-machine ordinal is also `d__34` against Mathcad's `d__24`, because unfinished generated stubs declared before it count toward the ordinal.
- Left as generated stubs (no body verified): `QuickTrace.PointEnumerator` (MoveNext hoisted-local/constant order differs) and `VectorTrace.PointEnumerator` (MoveNext field access order differs at #25). `QuickTrace.AddPoint`: Mathcad keeps the `bool result` on the evaluation stack through every branch and returns it with `ret`; C# cannot emit that.
- Release IL: PASS for EfiplotImpl: 303 checked. Report: `.mirror-cache/release-il-c64549472fc0/release-il.json`.

## Batch 6 — EfiplotImpl (ContourMain, CalculationAssistantAdHoc, Plot3D)

- Exact: `ContourMain.AddBGpoint`; `CalculationAssistantAdHoc.setup`, `calculateOverhead` (and its lambda), `startThreads` (and its lambda); `Plot3D.testSimpleFunction`, `Plot3D.verifyExpression`.
- Shapes kept for Release IL: `AddBGpoint` calls `BGpoint` through a local receiver (`callvirt`), tests the edge with an if chain, and declares the branch locals in a nested block; `setup` nests its checks instead of returning early and reads the registry literals through `const` fields (they count toward Mathcad's member ordinal, as does the thread-name constant); `calculateOverhead` wraps its body in `if (assistant != null)` and its lambda loop is a bottom-tested `while`; `verifyExpression` puts the rest of the method in an `else` after the early-return block; `testSimpleFunction` fills its argument array by element assignment.
- Parked (`MirrorStub` + `MirrorBlocked`): `pltContour.traceInterior`. Mathcad materializes the last range comparison of the exit test as a bool (`cgt`, `br.s`, `brfalse.s`); C# condition lowering emits a direct branch.
- Release IL: PASS for EfiplotImpl: 313 checked. Report: `.mirror-cache/release-il-1216c11cf033/release-il.json`.

## Batch 7 — EfiplotImpl (Plot3D explicit surface)

- Exact: `Plot3D.explicitSurfaceRangized_loop_function` (nested `for` loops with cancellation in the loop conditions); `Plot3D.explicitSurface` (grid counts declared before the doubles, NaN default branch first); `Plot3D.try_calc_mt_explicitSurface_range`.
- `try_calc_mt_explicitSurface_range` was exact only after the Plot3D hand-written members were reordered to Mathcad's member order (lambda `b__28_0`); the earlier order gave `b__37_0`.
- Release IL: PASS for EfiplotImpl: 317 checked. Report: `.mirror-cache/release-il-4aaf52d60f07/release-il.json`.

## Batch 8 — EfiplotImpl (ContourMain.try_calc_mt_vertices, Plot2D.try_calc_mt_range; re-verified parks)

- Exact: `ContourMain.try_calc_mt_vertices`. The retry check is written positively (`exception.GetType() == typeof(NeedToTryAgainException)` first, Release and rethrow in `else`), because Mathcad branches on equality, not on its negation.
- Exact: `Plot2D.try_calc_mt_range`, hand-written between `eval` and `BuildArguments` (Mathcad order). `Plot2D.parametric_plot` moved above `format_xy_plot` to Mathcad's member order. Its worker lambda's loops put the enumerator, cancellation and range checks in the `for` condition; a version with `break`s in the body passed the outer-method check but failed the full lambda comparison.
- Parked, stub kept: `Plot2D.try_calc_mt_values`. Lambda is `b__21_0` (or `b__22_0` after the `parametric_plot` move) against Mathcad's `b__18_0`. Generated declarations before the hand-written members (`eval_range_plot` stub and the nested `RangeEnumerator`/`arg_desc`/`args`) shift the ordinal, and the hand-written file cannot remove them. Shapes tried: body before `eval_parametric_plot` with and without `parametric_plot` moved.
- Parked, stub kept: `Plot2D.eval_range_plot`. The body was written and tried with two loop shapes (`is RngVal` pattern and `as` plus null test); both give the same local layout, where body-level locals (`count`, `xValues`, `yValues`) take slots 5 to 7 before the scan loop index. Mathcad keeps the loop index at slot 5.
- Still open as generated stubs: `Plot2D.try_calc_mt_values` (parked above), `QuickTrace.PointEnumerator`, `VectorTrace.PointEnumerator`, `QuickTrace.AddPoint` (see batch 5).
- Release IL: PASS for EfiplotImpl: 326 checked, 0 failures. The one missing counterpart is the `<try_calc_mt_values>b__18_0` closure of the parked stub; it has no Quire body because the method stays a stub. Report: `.mirror-cache/release-il-7d7891b190c1/release-il.json`.

## Batch 9 — EfiplotImpl (Engine.FixOutliers; park re-verification)

- Exact: `Engine.FixOutliers`. Two `foreach` loops over `traces`, with the point arrays filled by a valid-point count. The first shape (a `Trace[]` local cached before the first loop) mismatched on slot layout; the Release IL matches the two-`foreach` form.
- Re-verified parks (shape tried, still parked):
  - `AxisStats.Merge`: Mathcad keeps the receiver on the evaluation stack across statements (`dup` after each field store, one copy left for the return). C# statement form does not produce this.
  - `ContourUtil.polyArea`: the scaled area is stored to a local and reloaded before `ret` in Mathcad. With a named `area` local, Roslyn's Release IL drops it (`ret` directly).
  - `PlotTools.EliminateCollinearPoints` (3-arg): Mathcad loads the third `ys` value before the first `Math.Atan2`. No statement-level C# form keeps that value on the stack across the call.
- Not re-verified in this batch: `ContourUtil.MakeBLoop` (bool materialization in a 16-branch chain), `pltContour.traceInterior`, `pltGridCell.getCell` (four shapes recorded earlier), `Engine.CreateStatsVector`, `Util.IsPureReal`, `RangeTrace`/`Plot2D` `MultiRangeEnumerator`, `QuickTrace`/`VectorTrace` `PointEnumerator`, `QuickTrace.AddPoint`, `Plot2D.try_calc_mt_values`, `Plot2D.eval_range_plot`.
- Release IL: PASS for EfiplotImpl: 327 checked. Report: `.mirror-cache/release-il-a5c0158ceb84/release-il.json`.

## Batch 10 — EfiplotImpl park re-verification (no new exact members)

Each park below was re-run with a different code shape against Release IL. All stay parked; the stubs or parks are unchanged except for the reason text.

- `Plot2D.MultiRangeEnumerator`: outer method exact in the odometer shape with the yield inside the success branch. The state machine matches call for call, but it is `d__27` against Mathcad `d__24` (the generated nested types count toward the ordinal). Park reason updated.
- `RangeTrace.MultiRangeEnumerator`: outer method exact in the same shape. The state machine matches call for call only with the yield inside the success branch; then the `index` local is hoisted to a field (`<index>5__2`), because Roslyn hoists locals whose scope contains a yield. Two other shapes (a bottom-tested inner loop, and goto-scoped index) either hoist the local or change the call order. Park reason updated.
- `Plot2D.try_calc_mt_values`: the closure ordinal is 3 above Mathcad's (`b__21_0`/`b__22_0` against `b__18_0`). Stays a generated stub.
- `Plot2D.eval_range_plot`: stays a generated stub (see batch 8).
- `VectorTrace.PointEnumerator`: body reaches the same structure as Mathcad after the field names match (`mx`, `my`, `nCurrentPointsPerCol`), the outer loop is a bottom-tested `while` with `num` as a temp, and the `Size` loads and dead loads match. One difference remains: the yield-break guard `if ((numVal == null && mx == null) || (numVal2 == null && my == null)) yield break;` branches with the opposite polarity on `my`, and Mathcad shares the yield-break epilogue. Stays a generated stub.
- `QuickTrace.PointEnumerator`: outer method exact; the state machine differs in two places. Mathcad names the hoisted `NumVal` field `<num>5__4`, and the repo lint forbids a local called `num`. Mathcad also stores `xLowLog = 0.0` to a local that Roslyn's Release IL omits. Stays a generated stub.
- `QuickTrace.AddPoint`: Mathcad keeps `bool result` on the evaluation stack, reads `Points` before any store, and returns it directly; the first difference is at #6. Stays a generated forwarder.
- `Engine.CreateStatsVector`: Mathcad loads the matrix and index before the labels value and stores/reloads the labels inside the argument list. C# evaluates the labels first. Stays parked.
- `pltContour.traceInterior`: exit test materializes the last range comparison as a bool (`cgt`, `br.s`, `ldc.i4.1`, `brfalse.s`); the remaining body matches. Stays parked.
- `ContourUtil.MakeBLoop`: Mathcad materializes each `Math.Abs(...) < tolerance` operand of the `!(...) ||` chain as a bool value (`clt`, `br.s`, `ldc.i4.0`, `brfalse.s`). Stays parked.
- `ContourUtil.polyArea`: Mathcad keeps the scaled area in a local (`stloc.s 4`) before `ret`; Roslyn's Release IL drops a named single-use local. Stays parked.
- `AxisStats.Merge`: Mathcad keeps the receiver on the evaluation stack across statements (`dup` after each store). Stays parked.
- `PlotTools.EliminateCollinearPoints` (3-arg): Mathcad keeps the third `ys` value on the stack across the first `Math.Atan2`. Stays parked.
- `Util.IsPureReal`: Mathcad passes a `modopt(IsConst)` ref argument to `mcabs`; C# cannot emit that modifier. Stays parked.
- `pltGridCell.getCell`: four earlier shapes (batch 9 and earlier) recorded; not revisited here.

Engine.FixOutliers from batch 9 is the only new exact member on this branch.

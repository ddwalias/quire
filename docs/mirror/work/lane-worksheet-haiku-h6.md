# Lane Quire.Controls.Worksheet: closure-ordinal markers (haiku-h6)

- Owner: Orca worker task_806aa54287cf (haiku-h6)
- Branch: `feature/haiku-h6-ws`, child worktree of `main` (784c1c97a)
- Scope: the MirrorBlocked closure-ordinal markers in `src/Quire.Controls.Worksheet/Mirrored`

## Landed

- Nothing. No batch reached exact Release IL in this lane.

## Release IL

- `python tools/validation/release_il.py --base main --project Quire.Controls.Worksheet`: PASS, 3141 checked, 0 failures (run with the `CanDeleteVerticalSpace` edit in the working tree, which was later reverted).
- `--type Quire.Controls.Worksheet.WorksheetViewModel`: FAIL, 3156 checked, 10 failures. Nine are unfinished stubs that a type selection checks (`AddItemAtLocation`, `CanMoveInDirection`, `DirectionalMoveHandler`, `OnRequestMoveAndResize`, `Paste`, `ChangePageLayoutAndGridAreaIfNeeded`, `SetupDefaultPageLayout`, `HandlePageWideSizableHeightChanged`, `HandleHeaderFooterNavigation`); the full-project gate reports stubs as unfinished, not failures. The tenth, `CanDeleteVerticalSpace`, is a real mismatch when its body is written (see below).

## Re-verified parks

- `WorksheetViewModel.CanDeleteVerticalSpace` (closure ordinal 204 vs Mathcad 205). Body written idiomatically and measured twice with `il_diff.py`:
  - `bool flag` declared at the bottom: Roslyn allocates `Size` before `bool` (locals order differs); first difference at IL #17 (`ldarg.0` vs `ldloc.0`).
  - `bool flag = false` declared at the top: Roslyn drops the initial `ldc.i4.0; stloc` store; first difference at IL #5.
  - Still open: the closure ordinal is one short before this method. Quire has `DisplayClass204_0`, Mathcad `205`. The member before it, `set_WorksheetPageLayoutMode` (Mathcad 194), is declared in a different order in Quire (`PageLayout` before `WorksheetPageLayoutMode`); moving it does not change the count before `CanDeleteVerticalSpace`, so the missing weight comes from earlier in the type and has not been located.
  - The stub stays, reason updated.

## Not re-verified in this lane

These markers come from earlier lanes. Their reasons were not re-measured here, so they remain unverified, not confirmed parks:

- `WorksheetControlContent.SelectItems` (closure b__77 ordering)
- `WorksheetPasteHandler.ProcessXamlObject` (closure anchor)
- `WorksheetViewModel`: `AddItemAtLocation` (1548), `CanMoveInDirection` (1921), `HandlePageWideSizableHeightChanged` and `HandleHeaderFooterNavigation` (5361, 5370, non-closure), `OnRequestMoveAndResize` (2275, nested DisplayClass396), `ChangePageLayoutAndGridAreaIfNeeded` (4103), `SetupDefaultPageLayout` (4121), `Paste` (3251), `HandlePreviewMouseDown` (6217), the `<>O` cache at 5577 (`CommandMembers` 231 also differs)
- `WorksheetItemManager.SmartDescendantsSatisfyingCondition`, `XmlSpreadsheetPasteHandler.ProcessXmlSpreadsheet`, `WorksheetVisualHelper.IsItemInView`, `ZombieCreator.CreateZombies`, `TemplatedTextBox`, `WorksheetPasteHandler`

## Remaining work

- Locate the missing closure weight before `CanDeleteVerticalSpace` (compare Quire's `DisplayClass` ordinals from the inventory with Mathcad's `anchors.py` output) before any layout change.
- Re-measure each marker above with a targeted `--method` run; do not reorder `WorksheetViewModel` as a whole (a whole-file reorder regressed 495 exact members).

## Whole-class ordinal accounting (second dispatch)

- Method: closure ordinals per owner from the Quire inventory (`release_il.py --type WorksheetViewModel`, nested `DisplayClassN_k` names) against Mathcad's `members.tsv`, for the 73 owners that have a closure on both sides.
- Result: 70 owners match exactly. Three differ: `CanDeleteVerticalSpace` (Mathcad 205, Quire 204), `SearchSymbolDescriptorsForKeygesture` (362 vs 361), and `.ctor` (Mathcad closure 7 has no Quire counterpart). Owners after 205 (for example `GetLastVisibleCalculatable` 294) match, so the gap is a single missing unit between `set_WorksheetPageLayoutMode` (194, exact) and `GetLastVisibleCalculatable` (294).
- Experiment: moving the `PageLayout` getter from before `WorksheetPageLayoutMode` to after it moved `set_WorksheetPageLayoutMode` to 192 (breaking an exact owner) and left `CanDeleteVerticalSpace` at 204. Reverted; not kept.
- Status: the missing unit is located only to the interval between `set_WorksheetPageLayoutMode` and `GetLastVisibleCalculatable`. The member that carries it is not identified. Nothing landed in this round.
- Not re-verified in this round: `SelectItems`, `ProcessXamlObject` and the other closure markers.

## Ordinal and flag-store round (third dispatch)

- Landed: `_worksheetDragHandler` declared before `CanDeleteVerticalSpace` (main `c1f0c8d35`) and `_headerFooterZombiesReady` declared before `HandleKeyDown` (main `3d9ae05f6`). Each moved field is a Roslyn +1 for later closure owners; with these placements the owner table for `WorksheetViewModel` matches Mathcad for `CanDeleteVerticalSpace` (205) and `SearchSymbolDescriptorsForKeygesture` (362). `SearchSymbolDescriptorsForKeygesture` is exact (Release IL check: True).
- Rejected: `_contentTextFormat` moved to its property (shifted every later closure by +1; reverted). `PageLayout` moved after the setter (moved `set_WorksheetPageLayoutMode` to 192; reverted).
- `CanDeleteVerticalSpace` (parked, four measured shapes): Mathcad emits `ldc.i4.0; stloc.1` for `flag = false` after the early returns, before `Size`. Roslyn Release drops that constant store in every shape measured: flag at the bottom (first difference #17, Size before bool), at the top (#5), after the checks (#17), and as `bool flag; flag = false;` after the checks (#17). Cause: Roslyn elides a constant `false` store to a local that is conditionally reassigned and then read; Mathcad's compiler kept it.
- `.ctor` closure 7 (parked): the owner is the nested `PageBreakCommand(IWorksheetViewModel, Point)` constructor, which is still a `MirrorStub` in Quire. Its Mathcad closures `<.ctor>b__7_0..3` (`DisplayClass7_0`) come from the body, so the number is absent until the body is implemented. Earlier lane shapes (the closure-retry doc) still stand; not re-measured here.
- `SelectItems`, `ProcessXamlObject` and the other markers: not measured in this round; they live in other types, so the owner table above does not cover them.

## Other markers (fourth dispatch)

- Landed: `WorksheetItemManager.SortItemsByLocation` (main `3f52cfcc3`): Mathcad's OrderBy/ThenBy body with the optional Reverse. Its closures `b__26_0`/`b__26_1` match Mathcad ordinal 26, and the Release IL check reports it exact.
- Owner table for the other marker types (`WorksheetControlContent`, `WorksheetPasteHandler`, `WorksheetItemManager`, `WorksheetVisualHelper`, `ZombieCreator`, `TemplatedTextBox`): every closure owner Quire implements matches Mathcad's closure ordinal. The only owners that differ are unimplemented bodies (`SelectItems`, `ProcessXamlObject`), so the remaining parks are about body shape, not numbering.
- `SelectItems` (parked): Mathcad's static `GetCanSelect` delegate (`<>c` `b__77_0`) is set up before the instance `Contains` closure (`b__77_1`). Natural source order (re-measured here, first difference at IL #6) makes Quire create the instance delegate first. The earlier-lane shapes (field read, method group) are recorded above and not re-measured.
- `ProcessXamlObject` (parked, not re-measured here): Mathcad's closure 20 comes from the local function `g__GetPastedItemLocation|20_0` and `DisplayClass20_0.b__1`; Quire's body is a stub, so the closure is absent. The earlier-lane shapes stand.
- Not re-verified in this round: `ProcessXmlSpreadsheet`, `IsItemInView`, `CreateZombies`, `SmartDescendantsSatisfyingCondition`, `WorksheetViewModel` markers (`AddItemAtLocation`, `CanMoveInDirection`, `HandlePageWideSizableHeightChanged`, `HandleHeaderFooterNavigation`, `OnRequestMoveAndResize`, `ChangePageLayoutAndGridAreaIfNeeded`, `SetupDefaultPageLayout`, `Paste`, `HandlePreviewMouseDown`, the `<>O` cache, and `PageBreakCommand`).

## SelectItems shapes (fifth dispatch)

- Shape 1, natural source order (`if (_selectedItems.Any())` filter, then `Where(GetCanSelect)`): first difference at IL #6; Mathcad's static delegate is not created in that position.
- Shape 2, `Where(GetCanSelect)` first, then the `Any()`-guarded `Contains` filter: first difference at IL #0. Mathcad runs the `_selectedItems.Any()` check first, then the static delegate from the `<>9__` cache.
- Earlier-lane shapes (field read, method group) are recorded above and were not re-measured this round.
- Still parked. Next idea not yet tried: keep the source order but make the `Contains` closure non-capturing so both lambdas sit in `<>c`; the closure name would then change, so this needs the owner table recomputed.

## Measured members (sixth dispatch)

Each member below has three measured shapes recorded in its `MirrorBlocked` reason (stub restored). Nothing landed this round: no member reached an exact Release IL result.

- `WorksheetPasteHandler.ProcessXamlObject`: outer method matches with the body written. The local function `g__GetPastedItemLocation|20_0` is 32 IL entries against Mathcad's 34 in every shape tried (as-cast, ternary cast, static is-pattern); first difference at the outer null check (`brfalse.s 9` against 11). Parked.
- `XmlSpreadsheetPasteHandler.ProcessXmlSpreadsheet`: first difference is inside the outer row loop, at #84 (`br 113` against `br 111`). Mathcad keeps the `SelectNodes` result on the stack through `DebugTools.AssertNotNull` (dup/pop) and enumerates it without a store; Roslyn stores it to a local. Shapes: local plus assert (`br 113`), assignment-expression argument (`br 113`), no local and no assert (`br 108`). Parked.
- `WorksheetVisualHelper.IsItemInView`: shapes: pattern-cast ternary (first difference at the FindTop argument, #2); `item as DependencyObject` (first difference at the IsItemSplit branch, #37; `new Rect` argument built with `newobj` where Mathcad uses in-place `ldloca; call .ctor`, #15); if/else assigning the local (branch sense reversed, #43). Parked.
- `ZombieCreator.CreateZombies`: shapes: body as written (first difference at #2, Mathcad reuses one `Rect` local, slot 5); one reused `Rect` local (#6, Mathcad evaluates the `&&` chain as nested ifs re-reading `ItemBounds`); nested ifs with `int condition = 0` (#3, Mathcad does not store the initial 0). Parked.
- `WorksheetItemManager.SmartDescendantsSatisfyingCondition`: the outer method matches, but the iterator `<SmartDescendantsSatisfyingCondition>d__52::MoveNext` does not, so the member is not exact. Shapes on the state machine: natural source (111 IL entries against 107; `GetVisualChildren` before Mathcad's `get_ActiveItem`, #4); `as` casts with the visual-children path first (same #4); `ActiveItem` tested first in one condition (first difference at #49: Mathcad copies the container through a local with `isinst; stloc.s 5`). Parked.

Gate note: `release_il.py --type WorksheetItemManager` reports `GetDescendantBounds` as a failure in addition to the iterator. That method is not in this lane's diff; whether it also fails on `main` is checked with the full project gate (see the result below).

## WorksheetViewModel markers (seventh dispatch)

- Not landed: `SetupDefaultPageLayout`. The outer method matches, but the gate checks its three closures separately and they differ (the `<>9__6` cache for the `Each` callback). The stub is restored with the measured reason.
- Parked, each with three measured shapes recorded in its `MirrorBlocked` reason (`SetupDefaultPageLayout` has one): `AddItemAtLocation`, `CanMoveInDirection`, `ChangePageLayoutAndGridAreaIfNeeded`, `HandleHeaderFooterNavigation`, `DirectionalMoveHandler` (Direction, Vector overload), `HandlePageWideSizableHeightChanged`, `HandlePageWideSizablePasted` (the `<>O` cache), `OnRequestMoveAndResize`, `Paste`, `PageBreakCommand` (Point overload).
- Not measured: `WorksheetMouseDownHandler.HandlePreviewMouseDown` (nested class, the `<>9__0` cache). Its Mathcad body exists only as IL in the cache, with no C# source to transcribe, so no shapes were recorded. Its existing reason is unchanged.
- The `CanDeleteVerticalSpace` park (four shapes) is unchanged.


## Closing the two gaps (eighth dispatch)

- `SetupDefaultPageLayout`: parked, not exact. Three shapes measured (stub restored, reason updated):
  - Natural form with the `Each` callback inline: `b__532_0` first difference at #70; `b__532_1` at #23; `DisplayClass532_1.b__5` field accesses differ at #10. Roslyn caches the callback in `<>9__6`; Mathcad creates it per invocation.
  - Unhook callback as a local delegate: `b__5` calls differ at #2, field accesses at #6, first difference at #15.
  - `foreach` in place of `Each`: `b__5` calls differ at #41, field accesses at #17, first difference at #43.
- `WorksheetMouseDownHandler.HandlePreviewMouseDown` (nested class): parked, not exact. Its Mathcad body was read from the IL cache (`reference.py --il`) and written in three shapes (stub restored, reason updated):
  - Natural `if (obj is IWorksheetPage)` with `if (mouseDoubleClicked)`: first difference at #43 (`brfalse 153` against Mathcad `brfalse 165`, which skips the whole chain).
  - Pattern variable in the type test: first difference at #38 (`stloc.s 5` where Mathcad does `brfalse 100`).
  - Flipped `mouseDoubleClicked` test: calls differ at #41 (`MoveNext` against Mathcad `get_Current`), field accesses differ at #17 (Mathcad keeps the captured `Where` delegate in `<>9__0` on `DisplayClass4_0`), first difference at #43.
- Nothing from this dispatch landed. Both members remain stubs with three measured shapes in their reasons.

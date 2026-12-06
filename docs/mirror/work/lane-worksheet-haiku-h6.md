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

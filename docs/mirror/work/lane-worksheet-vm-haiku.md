# WorksheetViewModel checkpoint (haiku)

- Owner: worksheet-vm-haiku
- Branch: feature/haiku-worksheetvm
- Landed members: WorksheetViewModel+IAffectsPagebreaksCommand (three members, abstract, Mathcad order); WorksheetViewModel.ActivePage setter; WorksheetViewModel.CanRemoveBookmarkTag.
- Ordinal fix: the 14 instance fields declared between SetupCommandBindings and CanRemoveBookmarkTag counted toward CanRemoveBookmarkTag's closure ordinal (627 instead of 613). Moving the block past that member restored 613; SetupCommandBindings (533) stays exact.
- Release IL: type-level `--type WorksheetViewModel` run has 29 failures, all unimplemented stubs or parked members; no failures outside WorksheetViewModel.
- Remaining stubs (unparked): set_WorksheetPageLayoutMode, CanDeleteVerticalSpace, CanMoveInDirection, DirectionalMoveHandler (blocked by a parked stub), GetLastVisibleCalculatable, AddItemAtLocation, OnRequestMoveAndResize, Paste, UpdateIsRegionBorderShownState, Activate, FindNextItemForTabNavigation, GetTabNavigatableItems, ChildTriggeredResizeHandler, HandlePageWideSizableHeightChanged, HandleHeaderFooterNavigation, HandleItemsOverlapWithPageWideSizables, GetSearchableRegions.
- Dependency: HandlePageWideSizableHeightChanged and related resize handlers construct InsertSpaceCommandWithSideEffects and RemoveSpaceCommandWithSideEffects, which codex-worksheet-vm owns.
- Parked (MirrorBlocked, from earlier work): PageBreakCommand constructor and its closures, SetupDefaultPageLayout, ChangePageLayoutAndGridAreaIfNeeded, DirectionalMoveHandler(Direction), HandlePageWideSizablePasted, HandlePreviewMouseDown, DeleteItemIfNeeded.

## Dispatch 2 (InsertSpace/RemoveSpace and resize handlers)

- InsertSpaceCommand, RemoveSpaceCommand, and their WithSideEffects types are exact on main (Release IL PASS, 3091 checked, no failures, no unpaired members). No change needed.
- HandlePageWideSizableHeightChanged: implemented, then parked. Release IL differs by one instruction: the branch that skips the next-item loop targets one instruction later than the original. The implementation uses the original shapes (`&` on bools, inlined resized-bottom expression); the missing instruction has not been located.
- Still stubbed (not yet attempted): ChildTriggeredResizeHandler, set_WorksheetPageLayoutMode, CanDeleteVerticalSpace, CanMoveInDirection, GetLastVisibleCalculatable, AddItemAtLocation, OnRequestMoveAndResize, Paste, Activate, FindNextItemForTabNavigation, GetTabNavigatableItems, HandleHeaderFooterNavigation, UpdateIsRegionBorderShownState, GetSearchableRegions.
- Tool note: MethodAudit --diff needs the candidate Release directory of the compare; the worker-kit ildiff works on the worktree's obj/Release DLL after `dotnet build -c Release` (about two minutes).

## Checkpoint (worksheet-vm-haiku, branch feature/haiku-wsvm-3)

- Members landed exact (Release IL): `FindNextItemForTabNavigation`, `Activate`, `GetSearchableRegions`.
- Gate: `python tools/validation/release_il.py --base main --project Quire.Controls.Worksheet` PASS, 3099 checked, no failures.
- Parked (MirrorStub + MirrorBlocked, bodies not kept in source):
  - `GetTabNavigatableItems`: lambda numbering reversed (capturing `_0`, non-capturing `_1` in Mathcad); no tried form matches both numbering and branch layout.
  - `UpdateIsRegionBorderShownState`: Mathcad materializes the plot-branch `&&` condition; Roslyn emits `bne.un`.
  - `AddItemAtLocation`: local slots and lambda numbering differ (Max lambda `_2` vs Mathcad `_1`).
  - `CanDeleteVerticalSpace`: closure ordinal 209 vs Mathcad 205.
  - `CanMoveInDirection`: closure ordinal 357 vs 356; Mathcad keeps the source IEnumerable on the stack across the itemsEdge stores.
  - `GetLastVisibleCalculatable`: closure ordinal 296 vs 294.
  - `ChildTriggeredResizeHandler`: local slots and foreach/closure layout differ.
  - `HandleHeaderFooterNavigation`: header/footer local slots and branch layout differ.
- Not attempted: `set_WorksheetPageLayoutMode`, `OnRequestMoveAndResize`, `Paste`.
- Ordinal note: `layout.py` (non-dry) on this type moved nested types and fields out of `Generated/` and shifted most existing closure ordinals by about -10, so it was reverted. The three ordinal mismatches above need a member-order change that keeps the other ordinals.

## Checkpoint (worksheet-vm-haiku, lane continuation, branch feature/haiku-wsvm-4-2)

- Exact this batch: `OnPropertyChanged` (Release IL is an if-chain with returns, callvirt/brfalse shape), `CreateTextRegionFromEquationControl` (`sender as DependencyObject`, `System.Windows.Forms.InputLanguage` fully qualified through a `FrameworkReference` to `Microsoft.WindowsDesktop.App.WindowsForms`; `UseWindowsForms` was rejected because it adds System.Drawing and makes `Point`/`Size` ambiguous in the generated partials).
- Gate: `release_il.py --base main --project Quire.Controls.Worksheet --type ...WorksheetViewModel` FAIL only on existing parks; exact 3107 (was 3105), no new failures (report `.mirror-cache/release-il-6c21349e2741/release-il.json`).
- Parked again with recorded reasons:
  - `MoveByPage`: Release IL keeps `newInsertionPoint.Y` on the stack across the `GridArea` store. A named local stores the grid area first; `GridArea.Height` or `(gridArea = ...).Height` adds a struct temp (one extra Rect slot). Closure and other locals match.
  - `HandleItemsOverlapWithPageWideSizables`: closure 589 matches; Mathcad slots the item Rect after the enumerable and first-overlapped locals (slots 3-5). A named Rect local lands at slot 3; an inline `GetItemRect(...).Top` puts the temp at slot 4.
- Still open (not re-attempted in this batch): constructors and `.cctor`, `CanDeleteVerticalSpace`, `AddItemAtLocation`, `CanMoveInDirection`, `DirectionalMoveHandler` (both overloads), `OnRequestMoveAndResize`, `FindOnce`, `Paste`, `DeleteItemIfNeeded`, `ChangePageLayoutAndGridAreaIfNeeded`, `SetupDefaultPageLayout`, `UpdateIsRegionBorderShownState`, `GetTabNavigatableItems`, `ChildTriggeredResizeHandler`, `HandlePageWideSizableHeightChanged`, `HandleHeaderFooterNavigation`, `HandlePageWideSizablePasted`. Their earlier park reasons still stand per the gate report.
- Second batch: `DirectionalMoveHandler(Direction)` parked (Mathcad stores gridCellSize inside the Vector constructor arguments after loading the receiver; separate store and assignment-in-argument both differ, the latter adds a Size temp). `DirectionalMoveHandler(Direction, Vector)` not re-attempted (closure 358 and the foreach/TakeWhile lambdas).

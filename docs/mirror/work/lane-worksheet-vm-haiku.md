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

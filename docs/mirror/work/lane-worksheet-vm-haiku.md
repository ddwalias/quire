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

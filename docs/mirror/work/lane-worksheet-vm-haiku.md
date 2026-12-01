# WorksheetViewModel checkpoint (haiku)

- Owner: worksheet-vm-haiku
- Branch: feature/haiku-worksheetvm
- Landed members: WorksheetViewModel+IAffectsPagebreaksCommand (three members, abstract, Mathcad order); WorksheetViewModel.ActivePage setter; WorksheetViewModel.CanRemoveBookmarkTag.
- Ordinal fix: the 14 instance fields declared between SetupCommandBindings and CanRemoveBookmarkTag counted toward CanRemoveBookmarkTag's closure ordinal (627 instead of 613). Moving the block past that member restored 613; SetupCommandBindings (533) stays exact.
- Release IL: type-level `--type WorksheetViewModel` run has 29 failures, all unimplemented stubs or parked members; no failures outside WorksheetViewModel.
- Remaining stubs (unparked): set_WorksheetPageLayoutMode, CanDeleteVerticalSpace, CanMoveInDirection, DirectionalMoveHandler (blocked by a parked stub), GetLastVisibleCalculatable, AddItemAtLocation, OnRequestMoveAndResize, Paste, UpdateIsRegionBorderShownState, Activate, FindNextItemForTabNavigation, GetTabNavigatableItems, ChildTriggeredResizeHandler, HandlePageWideSizableHeightChanged, HandleHeaderFooterNavigation, HandleItemsOverlapWithPageWideSizables, GetSearchableRegions.
- Dependency: HandlePageWideSizableHeightChanged and related resize handlers construct InsertSpaceCommandWithSideEffects and RemoveSpaceCommandWithSideEffects, which codex-worksheet-vm owns.
- Parked (MirrorBlocked, from earlier work): PageBreakCommand constructor and its closures, SetupDefaultPageLayout, ChangePageLayoutAndGridAreaIfNeeded, DirectionalMoveHandler(Direction), HandlePageWideSizablePasted, HandlePreviewMouseDown, DeleteItemIfNeeded.

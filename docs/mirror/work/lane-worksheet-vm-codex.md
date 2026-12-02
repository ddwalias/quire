# WorksheetViewModel checkpoint (codex-wsvm)

- Owner: codex-wsvm
- Branch: feature/codex-wsvm
- Exact this batch: `FindOnce`, `DeleteItemIfNeeded`.
- Release IL: `python tools/validation/release_il.py --base main --project Quire.Controls.Worksheet` PASS, 3111 checked; report `.mirror-cache/release-il-0bec59f9947a/release-il.json`.
- Remaining open or parked members: constructors and `.cctor`, `CanDeleteVerticalSpace`, `AddItemAtLocation`, `CanMoveInDirection`, both `DirectionalMoveHandler` overloads, `OnRequestMoveAndResize`, `Paste`, `ChangePageLayoutAndGridAreaIfNeeded`, `SetupDefaultPageLayout`, `UpdateIsRegionBorderShownState`, `GetTabNavigatableItems`, `ChildTriggeredResizeHandler`, `HandlePageWideSizableHeightChanged`, `HandleHeaderFooterNavigation`, `HandlePageWideSizablePasted`, `MoveByPage`, `HandleItemsOverlapWithPageWideSizables`, and `GetLastVisibleCalculatable`.

# WorksheetViewModel checkpoint (codex-wsvm)

- Owner: codex-wsvm
- Branch: feature/codex-wsvm
- Exact this batch: `FindOnce`.
- Re-verified park: `DeleteItemIfNeeded` has the documented one-instruction branch target mismatch after the null and `Contains` guards; calling `Execute` through a `WorksheetCommand` local now emits the required `callvirt`.
- Release IL: `python tools/validation/release_il.py --base main --project Quire.Controls.Worksheet` PASS, 3111 checked; report `.mirror-cache/release-il-a999477d2a7e/release-il.json`.
- Remaining open or parked members: constructors and `.cctor`, `CanDeleteVerticalSpace`, `AddItemAtLocation`, `CanMoveInDirection`, both `DirectionalMoveHandler` overloads, `OnRequestMoveAndResize`, `Paste`, `DeleteItemIfNeeded`, `ChangePageLayoutAndGridAreaIfNeeded`, `SetupDefaultPageLayout`, `UpdateIsRegionBorderShownState`, `GetTabNavigatableItems`, `ChildTriggeredResizeHandler`, `HandlePageWideSizableHeightChanged`, `HandleHeaderFooterNavigation`, `HandlePageWideSizablePasted`, `MoveByPage`, `HandleItemsOverlapWithPageWideSizables`, and `GetLastVisibleCalculatable`.

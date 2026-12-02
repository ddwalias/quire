# WorksheetViewModel checkpoint (codex-wsvm)

- Owner: codex-wsvm
- Branch: feature/codex-wsvm
- Exact this batch: `FindOnce`.
- Re-verified parks: `DeleteItemIfNeeded` has a one-instruction branch-target mismatch after its null and `Contains` guards; a `WorksheetCommand` local emits the required `callvirt`. `CanDeleteVerticalSpace` has matching closure ordinal 205 and matching lambda bodies; the main body still loads `this` where Mathcad loads the display-class local before `PageLayout`.
- Release IL: `python tools/validation/release_il.py --base main --project Quire.Controls.Worksheet` PASS, 3111 checked; report `.mirror-cache/release-il-d7c3f65cede8/release-il.json`.
- Remaining open or parked members: constructors and `.cctor`, `CanDeleteVerticalSpace`, `AddItemAtLocation`, `CanMoveInDirection`, both `DirectionalMoveHandler` overloads, `OnRequestMoveAndResize`, `Paste`, `DeleteItemIfNeeded`, `ChangePageLayoutAndGridAreaIfNeeded`, `SetupDefaultPageLayout`, `UpdateIsRegionBorderShownState`, `GetTabNavigatableItems`, `ChildTriggeredResizeHandler`, `HandlePageWideSizableHeightChanged`, `HandleHeaderFooterNavigation`, `HandlePageWideSizablePasted`, `MoveByPage`, `HandleItemsOverlapWithPageWideSizables`, and `GetLastVisibleCalculatable`.

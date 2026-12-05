# Lane plots-haiku-h6 (Quire.Controls.Plots, Quire.EfiplotImpl)

- Owner: Orca task `task_f541af13c250` (haiku worker).
- Branch: `feature/haiku-h6-plots`, worktree `haiku-h6-plots`.

## Batch 1: EquationList closure ordinal (landed `9245599e5`)

- Exact: `EquationList.GetEquationListItem`, `HandleInsertItemToLegendCommand`.
- Cause: whole-class ordinal accounting. Mathcad declares `ActiveEquationChanged` with the other events, `InfiniteSize` between `SetMinMaxWidth(double,double)` and `ForceMeasure`, and the XAML fields (`EquationListGrid`, `_contentLoaded`) last. Quire had the event late, `InfiniteSize` at the top and the XAML fields at the top. The three moves cancel before the members that were already exact and add one slot after `InfiniteSize`.

## Batch 2: PlotControl.CompareXmls (landed `7aa4d8108`)

- Exact: `PlotControl.CompareXmls`; `_changedEvent` moved to sit before `ContentChangedEvent` (after `SetGraphSize` in the original), which corrects the ordinal of `CompareXmls` (465) and `SetGraphSize` (467).
- Body layout: the attribute comparison follows the null test as an `if`/`else` with `continue`, and the string comparison is a `!= 0` guard with the throw inside; both are needed for the original's branch layout.
- Release IL: PASS, 5035 checked, 0 failures (`.mirror-cache/release-il-00bb021c4a8f/release-il.json`).

## Remaining

- Quire.Controls.Plots: a `+1` ordinal offset at about 86 to 90 that clears by 155 (not investigated).
- Quire.EfiplotImpl parks (`lane-plots-haiku-b.md` batches 8 to 10, `lane-Quire.Efi-lane.md`): not yet attempted. Each needs three measured shapes.

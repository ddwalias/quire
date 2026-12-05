# Lane text (haiku-h6), Quire.Controls.Text

- Owner: dispatched worker `task_ef8ea87bfc31`. Branch `feature/haiku-h6-text`, based on main `008824a9f`.
- Scope: Quire.Controls.Text only.

## Baseline (main, Release)

`release_il.py --base main --project Quire.Controls.Text`: PASS, 844 checked. Skipped: 10 generated stubs (open, not implemented), 18 members with no Quire pair, 22 existing bodies that never matched Mathcad. `openstubs.py src/Quire.Controls.Text` reports no unmarked open stubs.

## Landed in this batch (exact)

- `RichTextWithEmbeddedItem.GetHelpContext`: null-first branch on `ActiveItem`, then `ActiveItem.GetHelpContext()`.
- `RichTextWithEmbeddedItem.SelectTo`: early `return` on non-null `ActiveItem`, then the base call.
- `RichTextWithEmbeddedItem.OnPreviewDrop`: `DebugTools.DevAssert(CanDrop(e), null).Failed` branch.
- `RichTextWithEmbeddedItem.CurrentTextFormat` setter: nested `Selection` checks; exact.
- `RichTextWithEmbeddedItem.UpdateCurrentFormats`: `if`/`else` with the store in each arm. A target-typed ternary (`? ActiveItem : Create(...)`) gave an extra `INotifyPropertyChanged` local and a missing `stloc.0`; the positive `if (SelectedWhiteboardItems.Any())` form matches.
- `RichTextWithEmbeddedItem.PrePasting` and `PostPasting`: `try`/`finally` with the paste `CommandScope`; exact.

Release IL: `release_il.py --base main --project Quire.Controls.Text`: PASS, 851 checked (was 844). 7 of the 22 unmatched bodies are now exact. No generated stubs were removed (these members had no `.g.cs` stub).

## Remaining mismatches (not landed)

- Unchanged and never matched (15, from the r3 report): `RichTextBase` `.ctor`, `OnMouseMove`, `Dispose`; `RichTextWithEmbeddedItem` `.ctor`, `CopyingHandler`, `PastingHandler`, `get_CaretOffset`, `set_CaretOffset`, `OnGotFocus`, `OnLostFocus`, `HandleTextChanged`, `CreateTextChangedCommand`, `Activate`, `DoGetRegionPersistentDataInternal`, `HandleSelectionChanged`. Several of these are still one-line placeholders (`=> base.X()`) and need their closures placed: `<OnLostFocus>b__123_0`, `<Activate>b__179_0`, `<HandleSelectionChanged>b__258_0`, and the `<CreateTextChangedCommand>b__138_*` closures; the anchor table is in `lane-controls-text-richtext-ordinal.md`. The bodies were not re-implemented in this batch.
- Generated stubs (10): `RichTextBase` `get_/set_CustomScriptsSizesForXamlSerialization`, `ClearFormatPropertiesInRange`, `HandleToggleSubSuperScriptCommand`, `UpdateCurrentRuns`, `IsInvalidOperation`, `get_VerticalAlignmentOffset`, `GetTextBoundary`; `RichTextWithEmbeddedItem` `OpenHyperlinkUrl`, `LogDocumentContents`. All seven hand-written ones are existing `MirrorBlocked` parks.
- Recorded parks (9 `MirrorBlocked` attributes) were not re-verified with three shapes each in this batch. The lane notes list the shapes already tried for each (`lane-controls-small-haiku.md`, `lane-controls-text-haiku-20261127.md`); the task's 3-shape requirement is not yet met for them.

## Method notes

- `ildiff.py` diffs need a Release build in the worktree (`dotnet build src/Quire.Controls.Text/Quire.Controls.Text.csproj -c Release`, about 1.5 minutes). A failed build leaves the previous DLL in place, so check the build log before reading a diff.
- A `ildiff` result that shows only assembly-prefix changes plus matching `N N` counts is exact at the instruction level; `release_il.py` is the authoritative check.

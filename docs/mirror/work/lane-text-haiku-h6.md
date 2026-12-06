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

## Batch 2 (dispatch ctx_a6f7d53ae396)

Exact and landing with this batch (Release IL, project run: 858 checked before the HandleTextChanged revert): `RichTextWithEmbeddedItem.OnGotFocus`, `CaretOffset` getter and setter (the setter's local-function display class matches Mathcad's `DisplayClass113_0` ordinal), `CopyingHandler` (130 entries, names only).

Non-matching, left as placeholders so the gate stays clean (a changed body must match):

- `PastingHandler`: three measured shapes, none exact. `a || (b && !c)` with one cancel block: 60 vs 61 entries (the Mathcad cancel block is shared between the two condition halves and placed after the CanAddItems test); a `bool` local for the condition: 66; the cancel block duplicated for each half: 63. The first form is the idiomatic one and stays the reference body (not committed).
- `HandleTextChanged`: the body matches except for `TextFormat.MarkerStyle`: Mathcad calls the non-virtual getter with `call` on a `TextFormat` local, and C# always emits `callvirt` on a reference receiver. Three shapes measured: the original `if (Count != 0) { ... }` form (82 vs 83 entries, extra early-return branch), the early `if (Count == 0) return;` form (83 entries, `callvirt` on both getter calls), and the `global::` qualified local (same `callvirt`). Compiler-shape park; the placeholder stays.

## Batch 3

Exact (ildiff counts match, names only): `RichTextWithEmbeddedItem.DoGetRegionPersistentDataInternal` (16), `RichTextBase.Dispose` (7), `RichTextBase.OnMouseMove` (71; try/catch with the `_lastCaretPosition` branch).

## Batch 4

Exact: `RichTextWithEmbeddedItem.OnLostFocus` (17; closure `<OnLostFocus>b__123_0` at ordinal 123), `Activate` (37; closure `<Activate>b__179_0`), `HandleSelectionChanged` (24; closure `<HandleSelectionChanged>b__258_0`).

## Status after dispatch ctx_a6f7d53ae396 (landed through batch 4)

Exact and landed in this dispatch: OnGotFocus, CaretOffset get/set, CopyingHandler, OnMouseMove, Dispose, DoGetRegionPersistentDataInternal, OnLostFocus, Activate, HandleSelectionChanged (plus the earlier seven).

Still open:

- Non-matching, not yet implemented: `RichTextBase` `.ctor` (nested closures b__93_*, `<>c` cache), `RichTextWithEmbeddedItem` `.ctor` (`<>c__86_0`), `CreateTextChangedCommand` (nested closures `<CreateTextChangedCommand>b__138_0/1`, a foreach with pattern match, `UndoableCommand` lambdas).
- Non-matching placeholders with measured shapes: `PastingHandler` (3 shapes, listed above), `HandleTextChanged` (compiler `callvirt` park, listed above).
- Generated stubs and MirrorBlocked parks (10 open): the 3-shape re-verification has not been done for these in this dispatch. `ClearFormatPropertiesInRange`, `HandleToggleSubSuperScriptCommand`, `UpdateCurrentRuns`, `IsInvalidOperation`, `get_VerticalAlignmentOffset`, `GetTextBoundary`, `get_/set_CustomScriptsSizesForXamlSerialization`, `OpenHyperlinkUrl`, `LogDocumentContents`.

## Batch 5 (dispatch ctx_552375523fd4)

- `HandleTextChanged`: exact (83 entries, names only). The `MarkerStyle` getter emits `call` only when read through a null-conditional (`textFormat?.MarkerStyle`); the local-variable read (`textFormat.MarkerStyle` after a null check) emits `callvirt` and was the earlier park.
- `CreateTextChangedCommand`: exact (158 entries; the `<>9__138_0`/`_1` cached delegates and the `CompoundCommand` `using` scope match). The earlier name-level diff lines are `ildiff` truncation of longer Quire names, not instruction differences.

## Status after dispatch ctx_552375523fd4 (landed through `CreateTextChangedCommand`)

Exact now (this dispatch, in addition to the batch-4 list): `HandleTextChanged` (null-conditional `MarkerStyle` reads), `CreateTextChangedCommand`.

Still open:

- `RichTextBase` `.ctor` and `RichTextWithEmbeddedItem` `.ctor`: not written. The `RichTextBase` ctor needs closures `<.ctor>b__93_0..10` and the `<>c` cache placed; the `RichTextWithEmbeddedItem` ctor needs `<>c__86_0`. Both need whole-class ordinal accounting and ordered placeholder stubs.
- `PastingHandler`: 3 measured shapes (60/61, 66, 63); stays a placeholder.
- Generated-stub parks (10): not re-verified with three measured shapes each in this dispatch.

## Batch 6 (dispatch ctx_7a980c6f66b4)

- `RichTextWithEmbeddedItem` `.ctor`: exact (279 entries; op-level diff shows only truncated field names). The field initializers `_hyperlinkDictionary`, `_whiteboardItems`, `_itemOffsetMap` and `_defaultCloneHelper` run in declaration order before the body, as Mathcad's constructor does; `_richTextWithEmbededItemCloneHelper` is assigned again in the body, as in Mathcad.
- `RichTextBase` `.ctor`: not landed. The body as written (command bindings, timer, copy/paste handlers, `UndoLimit = -1`) gives 377 entries against Mathcad's 406 at the op level. The gap is Mathcad's field initializers that run before the body: `_splitData = new …(2)`, `OnGotFocusEvent` and `RequestRemove` (delegates that are the `<.ctor>b__93_9` and `b__93_10` closures) and `_redoTextFormatStyleKey = "Normal"`. The closures `b__93_6..8` are also numbered one step off (Mathcad: the timer delegate is `b__93_6`, the `executed` delegate `b__93_8`). The placeholder `{ }` stays, so the gate sees no change.

Open after this batch:

- `PastingHandler`: three measured shapes (60/61, 66, 63); no fourth shape measured in this dispatch. It stays a placeholder.
- `RichTextBase` `.ctor`: needs the field initializers and closure ordering above.
- The 10 generated-stub parks: not re-verified in this dispatch.

## Batch 7 (dispatch ctx_2c66af53fdea)

- `RichTextBase` `.ctor`: exact (406 entries, no instruction differences). Three shapes were measured on the way: (1) the `executed` delegate declared at constructor top level gave 406 entries with `<>9__93_8` numbered for `executed` and `b__93_6`/`b__93_7` for the visibility and timer delegates, the wrong order (6/7/8 against Mathcad's 8/6/7); (2) the same statements with the `executed` local and its 14 bindings inside a nested block (the lane rule: a lambda in a block with its own locals is numbered after the top-level lambdas), exact; (3) the field initializers `_splitData = new Queue<double>(2)`, `OnGotFocusEvent`/`RequestRemove` as `delegate { }` event initializers, and `_redoTextFormatStyleKey = "Normal"` are needed in declaration order (Mathcad's constructor starts with them); without them the count is 377 against 406.

## Batch 8 (dispatch ctx_2c66af53fdea continuation)

- `RichTextBase.UpdateCurrentRuns`: exact (31 entries). The `TextFormat.TextDecorations` read inside the lambda is `currentTextFormat?.TextDecorations?.Count`, which emits `call` (the earlier park was `callvirt`); the goto branches are one positive `indentParagraph` test.
- `RichTextBase.CustomScriptsSizesForXamlSerialization` getter and setter: exact (25 and 27 entries). Shape A (the nested `PropertyNames` class declared before the property) gave the getter cache `<>9__3_0` and the setter display class `4_0` against Mathcad's `<>9__2_0` and `3_0`; shape B (the nested `PropertyNames` class moved after the property) matches both.
- `RichTextBase.UpdateCurrentRuns`: back to a recorded park. The outer method matched, but the Each lambda (`<>c__DisplayClass167_0::<UpdateCurrentRuns>b__0`) fails the gate on `TextFormat.get_TextIndent` (callvirt where Mathcad uses call) and on the captured `isNewRun` load order. Three shapes: (1) field `_currentTextFormat?.TextIndent` reads, callvirt at #15 and the load-order difference; (2) local `currentTextFormat2?.TextIndent`, callvirt at #15; (3) the original explicit-null-check form with a local, callvirt on `TextDecorations` (the earlier park).

## Batch 9 (dispatch ctx_3816d3c36f20)

Exact and landing: `RichTextBase.get_VerticalAlignmentOffset` (the `-y` form compiles to `neg`, as Mathcad's `0.0 - y` does), the static `RichTextBase.GetTextBoundary` overload (4 arguments; the two ternaries inverted to `direction == Backward ? -1 : 1` and `direction == Forward ? 0 : length - 1` to match Mathcad's branch order), and `RichTextWithEmbeddedItem.OpenHyperlinkUrl` (`bool validate = false` keeps the disabled block; a literal `if (false)` is dropped). The gate reports all three exact. Known non-IL difference: Mathcad's `range` parameter carries `[NotNull]` (JetBrains.Annotations), which this project does not reference, so the parameter attribute is not emitted. The gate does not compare it.

Still parked, each with three or more measured shapes (`ildiff` line counts in the batch's worker-kit run, plus the gate for `UpdateCurrentRuns`):

- `ClearFormatPropertiesInRange`: tuple literal (4 changed lines), explicit `new ValueTuple` (4), separate int locals (14). Roslyn emits `ldloca` plus `call .ctor` for a tuple local; Mathcad uses `newobj` plus `stloc`.
- `HandleToggleSubSuperScriptCommand`: unnamed tuple property (22), named tuple property (23), bool local for the condition (23). Mathcad materializes the `!HasValue || Item1 != scriptState` test as a bool value.
- `IsInvalidOperation`: `scriptRun` in the `if` block (6), method scope with `= null` (5), method scope uninitialized (2). The method-scope closure matches Mathcad's allocation order; the remaining `br.s`/`ldc.i4.0` pair after `Enumerable.All` is not produced by Roslyn Release.
- `LogDocumentContents`: empty `[Conditional("DEBUG")]` body (maxstack 8 vs 6), list-using body (12), empty body without the attribute (12). Mathcad keeps five unused locals; Roslyn Release drops them.
- `UpdateCurrentRuns`: field `?.TextIndent` reads (callvirt at #15, captured `isNewRun` loaded in another order), local `currentTextFormat2?.TextIndent` (callvirt at #15), explicit null-check local (callvirt on `TextDecorations`), static `TextIndentOf` helper (gate fails: the new member has no Mathcad counterpart, the lambda calls the helper instead of `get_TextIndent`, and `Activate`'s closure shifts from `b__261` to `b__262`). The `TextDecorations` read matches only in the `?.Count` form, and the `TextIndent` read is the one remaining callvirt.
- `PastingHandler`: placeholder (`=> base.PastingHandler`), four measured shapes: `a || (b && !c)` with one cancel block (60 vs 61 entries), a `bool` local (66), the cancel block duplicated per half (63), and the de Morgan form with an `else` cancel (17 changed ildiff lines, early-return layout differs).

Release IL: `release_il.py --base main --project Quire.Controls.Text`: PASS, 894 checked (run before the UpdateCurrentRuns park text and the comment-only edit).

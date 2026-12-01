# WorksheetViewModel checkpoint (haiku)

- Owner: worksheet-vm-haiku
- Branch: feature/haiku-worksheetvm
- Batch 1 members: WorksheetViewModel+IAffectsPagebreaksCommand (MovePageBreakPositionsForward, MovePageBreakPositionsBackward, GetItemsBeforePageBreak), declared abstract in Mathcad order in the hand-written partial.
- Release IL report: `--type 'Quire.Controls.Worksheet.WorksheetViewModel+IAffectsPagebreaksCommand'` PASS, 3067 checked, 0 failures.
- Baseline `--all` audit (before batch 1): 193+ mismatches, mostly generated stubs in WorksheetViewModel, plus closure members with no Quire counterpart.
- Remaining: top-level stubs (ActivePage setter, WorksheetPageLayoutMode, CanDeleteVerticalSpace, GetLastVisibleCalculatable and others), nested command members, and unpaired closure members.

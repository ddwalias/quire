# Lane 1B — Quire root project (CMathcadPrimeApplication)

- Owner: Orca worker task `task_561cf751c3d1` (lane 1, worker B; Quire.Engine is another worker's).
- Branch: `feature/haiku-lane1b`, from main `68e538303`.
- Batch 1 members (`src/Quire/Mirrored/CMathcadPrimeApplication.cs`, all unmarked placeholders filled in Mathcad order): `ReleaseComEvents`, `Visible`, `DoGetVisible`, `DoSetVisible`, `Activate`, `DoActivate`, `Quit`, `DoTryToCloseMathcadPrime`, `ActiveWorksheet`, `DoGetActiveWorksheet`, `InitializeEvents`, the `FireOn*Event` helpers, `Worksheets`, `CloseAll`, `DoCloseAll`, `GetVersion`, `InitializeEvents2`, `SubscribeEvent`, `UnsubscribeEvent`, the `FireOn*Event2` helpers, `CreateWorksheetReadonlyOptions`, `SubscribesApplicationEvents`, `UnsubscribesApplicationEvents`, `Open`, `ShowPopupError`, `GetOpenedDocument`, `DoOpen`, `OpenEx`.
- Root differences from the `AutomationServiceEngNote` template: no Ping timer, `DoTryToCloseMathcadPrime()` takes no argument and closes only when no document matches, `Quit` ignores its argument, the worksheet constructor has no `isComClientControlled`.
- Release IL: PASS (`python tools/validation/release_il.py --base main --project Quire`), 3131 checked, 0 failures; all 54 checked application rows (38 placeholders plus their closures) match.
- Remaining in this file: none. Stubs in `CMathcadPrimeWorksheet.cs` (84 placeholders), `SpiritMainWindow.Ordered.cs` (15), and generated `.g.cs` stubs in `src/Quire/Generated/Mirror` (about 60) are not started.

## Batch 2 — CMathcadPrimeWorksheet (partial)

- Members (`src/Quire/Mirrored/CMathcadPrimeWorksheet.cs`): `DoIsReadOnly`, `DoGetModified`, `DoSetModified`, `SetTitle`, `DoSetTitle`, `GetTitle`, `DoGetTitle`, `Save`, `DoSave()`, `DoSave(doc)`, `SaveAs`, `Synchronize`, `DoSynchronize`, `PauseCalculation`, `ResumeCalculation`, `DoPauseCalculation`, `DoResumeCalculation`, `UpdateCalculationStatus`.
- Root `DoSave(doc)` has no `SetIsComClientControlled` call (the root `WorksheetData` has only the fields, `DocumentFullName`, `DocumentName`, the constructor and `UpdateWorksheetData`).
- Release IL: PASS (`--project Quire`), 3153 checked, 0 failures; all 17 members present in the checked set.
- Remaining in this file: `DoSaveAs` and the `TrySaveAs*` family, `DoClose`/`Close`, the value getters and setters, `WorksheetData` members (generated stubs), and the property wrappers. Still open.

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

## Batch 3 — CMathcadPrimeWorksheet port

- Ported 56 single-line placeholders from the `AutomationServiceEngNote` template (same name and arity), keeping the root header: `DoSaveAs`, `TrySaveAs*`, `SetRealValue`/`DoSetRealValue`, `Inputs`/`Outputs` getters, `InputGet*`/`OutputGet*` families, matrix and string/S-expression setters and getters, `IsOpen`, `Activate`/`ActivateWorksheet`, `CreateValuesSetter`, `GetAssociatedEngineeringDocument`, tab/closing-prompt/working-directory getters and setters, `GetWorksheetReadOnlyOptionValue`, `DefaultCalculationTimeout`.
- Root-specific removals: the root `WorksheetData` has no `SetIsComClientControlled`/`UnsetIsComClientControlled`/`IsComClientControlled` (the Mathcad root IL has no such call), so those calls are dropped from `DoSaveAs`.
- Restored to stubs: `Close` and `DoClose` (the template uses `SaveOption.spPromptToSaveUnrelatedChanges`, which Quire's enum lacks, and the component-client calls). They need a port from the root IL.
- Release IL: PASS (`--project Quire`), 3234 checked, 0 failures; 89 worksheet rows checked.
- Remaining: `Close`/`DoClose`, multi-line property accessors (`Modified` setter, tab icon/name, closing prompt, `DefaultCalculationTimeout` setter), `WorksheetData` nested members (generated stubs), and the `.g.cs` stub for the nested type's ctor/properties.

## Batch 4 — CMathcadPrimeWorksheet Close, setters, displayed-path property

- `Close`/`DoClose`: ported by hand from the root IL. The root switch has three entries (`spSaveChanges` saves, `spPromptToSaveChanges` does nothing, `spDiscardChanges` clears dirty), then `HandleCloseEngineeringDocument`. The empty case is written out because it keeps the three-entry switch table (one-line comment in the code).
- Accessor setters filled from the template: `Modified`, `WorksheetTabIcon`, `WorksheetTabName`, `WorksheetClosingPrompt`, `WorksheetWorkingDirectory`, `DefaultCalculationTimeout`; `WorksheetDisplayedFilePath` property block.
- Release IL: PASS (`--project Quire`), 3260 checked, 0 failures.
- Remaining in this file: the nested `WorksheetData` members (generated stubs), and the `.g.cs` stubs of this type.

## Batch 5 — nested WorksheetData

- Hand-written nested `WorksheetData` in `src/Quire/Mirrored/CMathcadPrimeWorksheet.cs`: fields, `DocumentFullName` (empty-string guard), `DocumentName`, constructor, `UpdateWorksheetData` (`??` shape). Its 12 generated stub lines are removed from `src/Quire/Generated/Mirror/CMathcadPrimeWorksheet.g.cs` in the same change.
- Release IL: PASS (`--project Quire`), 3265 checked, 0 failures.
- Remaining in this type: none found in the open-stub list. The `.g.cs` wrapper for the type has no other stubs.

## Batch 6 — worksheet constructor, AutomationSpiritInputs/Outputs interface members

- `CMathcadPrimeWorksheet(IEngineeringDocument, bool)`: ported from the root IL (null check throws inside the try, the catch rethrows with the message; the 2-argument `WorksheetData` constructor). Its `[MirrorStub]` attribute is removed.
- `AutomationSpiritInputs` and `AutomationSpiritOutputs`: explicit `IMathcadPrimeInputs`/`IMathcadPrimeOutputs` `Count` and `GetAliasByIndex` moved to the hand-written partials; their four generated stub lines are removed from the `.g.cs` files in the same change.
- Release IL: PASS (`--project Quire`), 3270 checked, 0 failures.
- Remaining open stubs (`openstubs.py`): `SpiritMainWindow.Ordered.cs` (15), `App.g.cs` (11), `AutomationSpiritInputsOutputsStates` (6), `IClassFactory`/`IClassFactory2` (7), the License view-model constants and fields (6), `AutomationSpiritSetValueResults` (3), `AutomationSpiritValuesSetter` (2), `AutomationSpiritMatrix` (2), the `CMathcadPrimeWorksheets` Item/DoGetOpenItemByIndex in both EngNote variants (4), the `CMathcadPrimeWorksheetReadonlyOptions` constructors (3), class-factory constructors (4), and a few XAML/field items.

## Batch 7 — Automation spirit families

- `AutomationSpiritSetValueResults` (`Count`, `GetResultByIndex`, `GetResultByAlias`), `AutomationSpiritValuesSetter` (`SetValues`, `DoSetValues`), `AutomationSpiritMatrix` (`SetMatrixElement`, `GetMatrixElement`), `AutomationSpiritInputsOutputsStates` (six scalar-state members): bodies from the EngNote template partials, explicit interface names mapped to `global::Quire.Automation`; stub lines removed from the `.g.cs` files in the same change.
- Release IL: PASS (`--project Quire`), 3285 checked, 0 failures.

## Batch 8 — class-factory interfaces, License view-model constants and fields

- `IClassFactory` and `IClassFactory2`: abstract interface declarations in `src/Quire/Mirrored/IClassFactory.cs` and `IClassFactory2.cs`, matching the reference IL (`abstract virtual`, no bodies). Their stub pairs are removed from the `.g.cs` files.
- `LicenseErrorViewModel.PropertyNames` (three consts) and `LicenseOptionsPageViewModel` (static `_licenseManager`, static `_isLicenseDataModified`, `PropertyNames.IsLicenseDataModified`) written in `src/Quire/Mirrored/License.ViewModels.cs`; their stub lines are removed from the License `.g.cs` files.
- Release IL: PASS (`--project Quire`), 3292 checked, 0 failures.
- Still open in this file group: `App.g.cs`, `SpiritMainWindow.Ordered.cs`, `CMathcadPrimeWorksheets` Item/DoGetOpenItemByIndex (EngNote variants), `CMathcadPrimeWorksheetReadonlyOptions.SetOptionValue` (root), and the class-factory and readonly-options constructors, which already have hand-written bodies.

## Batch 9 — readonly-options SetOptionValue, EngNote worksheet collections

- Root `CMathcadPrimeWorksheetReadonlyOptions.SetOptionValue` in `src/Quire/Mirrored/CMathcadPrimeWorksheetReadonlyOptions.cs`. It keeps the shared `status` exit from the EngNote template because the root Release IL has one `int` local returned at the end; an early-return form compiled to a different local layout (checked by the gate). One-line comment in the code.
- `Item` and `DoGetOpenItemByIndex` for `AutomationServiceEngNote.CMathcadPrimeWorksheets` and `AutomationServiceEngNotePlus.CMathcadPrimeWorksheets` in their hand-written partials; the four stub lines are removed from the two `.g.cs` files in the same change.
- Release IL: PASS (`--project Quire`), 3294 checked, 0 failures.
- Remaining open: `App.g.cs` (11 members; the bodies are in the Spirit.App reference IL and need the `Quire` service types) and `SpiritMainWindow.Ordered.cs` (15).

## Batch 10 — App members

- `App` (`src/Quire/Mirrored/App.cs`): `_appInstanceMutex`, `openFileName`, `_contentLoaded`, `PrimeStartup`, `ConnectToExistingAppOrInitializeNewWithMutex`, `AttemptOpeningFileInAnotherAppInstance`, `ShowWindowAndInitializeComServer`, `SetupServiceProviders`, `ShowSplashScreen`, `SetupCultureInfo`; their stub lines are removed from `App.g.cs`. `ShowWindowAndInitializeComServer` builds the splash name with `string.Format`, which the Release IL requires (commented in code).
- Blocked: `ShowSplashScreenOnDispatcherThread` stays a generated stub. It needs Mathcad's `SplashScreen` type, which has no mirror in `src/Quire` and no reference IL in the cache. Evidence: the cache has no `Spirit.SplashScreen` IL and no mirror file declares the type. Next step is a type mirror for that class.
- Release IL: PASS (`--project Quire`), 3311 checked, 0 failures.

## Batch 11 — SpiritMainWindow helpers (partial)

- Done (exact Release IL): `AskCancelPrintInProgressDialog`, `UnhookFromDocument`, the `SaveStatus.OK` getter in `src/Quire/Mirrored/SpiritMainWindow.Ordered.cs`.
- Parked: `EnsureLicenseManagerInstance` (placeholder). Its Mathcad body constructs `LicenseImpl`; no `LicenseImpl` type is mirrored in `src/Quire`, and the reference tool does not resolve `Spirit.LicenseImpl` or `Spirit.License.LicenseImpl`. Next step: find where Mathcad defines that class and mirror it.
- Parked: `LastCustomMarginValueSetting` setter (placeholder; getter is hand-written). The Mathcad setter copies `_lastCustomMarginValueSetting` and `value` into locals before the lifted `Nullable<Thickness>` comparison and uses one shared return. Two source shapes did not match: the combined condition (field access `ldflda` vs `stfld` at IL 2) and a nested `ref` local (branch polarity at IL 22). Next step: match the local copies and the shared return.
- Still open in this file: `HandleWindowLoaded`, `OnFunctionalityServiceLicenseTypeChanged` (the two-argument placeholder), `GenerateInputOutputStatesOnSave`, `TrySaveFile`, `InitializeDocument`, `AskToSaveDocument`, and the `EnsureLicenseManagerInstance` park above.

## Batch 12 — SpiritMainWindow HandleWindowLoaded

- `HandleWindowLoaded(bool)` in `src/Quire/Mirrored/SpiritMainWindow.Ordered.cs` ported from the reference body (no lambdas; the license-changed subscription is a method group). The registry path string keeps its escaped backslashes in C#.
- Release IL: PASS (`--project Quire`), 3312 checked, 0 failures.
- Still open in this file: `GenerateInputOutputStatesOnSave`, `TrySaveFile`, `InitializeDocument`, `AskToSaveDocument`. `OnFunctionalityServiceLicenseTypeChanged(object, EventArgs)` stays `[MirrorBlocked]` (existing evidence: lambda ordinal placement). `EnsureLicenseManagerInstance` and the `LastCustomMarginValueSetting` setter stay parked (batch 11).

## Batch 13 — App splash screen; LicenseImpl evidence

- `App.ShowSplashScreenOnDispatcherThread` (`src/Quire/Mirrored/App.cs`) is exact. The earlier "missing SplashScreen type" note was wrong: the reference resolves Mathcad's `SplashScreen` to the framework type `System.Windows.SplashScreen` in WindowsBase (see `Spirit.App` IL). No mirror is needed. Its stub is removed from `App.g.cs`; the `App` generated file now has no private stubs.
- Release IL: PASS (`--project Quire`), 3317 checked, 0 failures.
- `EnsureLicenseManagerInstance` stays parked. Coordinator finding: `LicenseImpl` is `PtcLicensePlpf.LicenseImpl` in `Ptc.License.Plpf.dll`, a unit in `docs/mirror/assembly-map.json` with no type-map rows and no project yet. It can only be exact after Plpf is mirrored; owner is whoever takes `Ptc.License.Plpf`.
- Still open in `SpiritMainWindow.Ordered.cs`: `GenerateInputOutputStatesOnSave`, `TrySaveFile`, `InitializeDocument`, `AskToSaveDocument`.

## Batch 14 — SpiritMainWindow.InitializeDocument

- `InitializeDocument(EngineeringDocument)` in `src/Quire/Mirrored/SpiritMainWindow.Ordered.cs`: exact. Namespace notes for the type map: `WorksheetControl` is `Quire.Controls.Worksheet`, `CalculationOptions` is `Quire.Controls`, `MetadataModel` is `Quire.Controls.Core.Serialization`.
- Release IL: PASS (`--project Quire`), 3319 checked, 0 failures.
- Still open in `SpiritMainWindow.Ordered.cs`: `GenerateInputOutputStatesOnSave`, `TrySaveFile`, `AskToSaveDocument`.

## Batch 15 — TrySaveFile park (no code change landed)

- `SpiritMainWindow.TrySaveFile` stays a placeholder. A full port compiles and matches everywhere except the first branch: Release IL differs at instruction 53 (Quire 322 entries, Mathcad 328). The Mathcad compile materializes the `if` condition `(filePath.IsNotEmpty() && GetFullPath(filePath) == GetFullPath(fileName)) || (filePath.IsNullOrEmpty() && FileManager.IsPrimeExtension(...))` as a bool (`ldc.i4.1` / `ldc.i4.0` with `br.s`, offsets 0xE3–0xE7), then branches on it. Roslyn emits direct jumps for the same condition. One variant was tried (the lambda ternary polarity, which then matched); the condition shape was not changed. Next step: find a source form that makes Roslyn materialize the condition the same way, or record the shape as an accepted difference.
- The lambda `<>c__DisplayClass285_0` in `TrySaveFile` matches after the ternary polarity fix (`needsFinalMessage == InfoMessage ? None : Exclamation`).
- Still open in `SpiritMainWindow.Ordered.cs`: `GenerateInputOutputStatesOnSave`, `AskToSaveDocument`, and `TrySaveFile` (parked above). The `EnsureLicenseManagerInstance` and `LastCustomMarginValueSetting` setter parks from batch 11 still stand.

## Batch 16 — bool-local shape trials for TrySaveFile and LastCustomMarginValueSetting (both parked)

- `TrySaveFile`: parked with five failed shapes (gates 27, 28, 30, 32, 33). (1) Combined condition inline: first difference at instruction 53 (322 vs 328 entries, a short `brfalse`). (2) Whole condition stored in a bool before `if (!IsDetachedCopy)`: call order changed (path test ran before the detached check). (3) Bool inside `if (!IsDetachedCopy)`: 326 vs 328 entries, same first difference at 53, so two instructions short. The missing pair is Mathcad's `ldc.i4.0; br.s` for the second operand's false value, which Roslyn threads away. (4) Operands in separate bools: 328 entries but a conditional branch lost (`brtrue` vs `br`, first at 73). (5) Bool used as a standalone `if` condition, nested: same as (3). The method stays a placeholder; the lambda inside matches once the ternary polarity is `== InfoMessage ? None : Exclamation`.
- `LastCustomMarginValueSetting` setter: parked with three failed shapes (gates 18, 19, 30). (1) Combined lifted condition: `ldflda`/`stfld` difference at IL 2. (2) Nested `ref` local with `IsEqualTo`: branch polarity at IL 22. (3) Bool local with two early returns: 53 vs 51 entries at IL 22, the shared-return shape is not reproduced. The getter is hand-written; the setter is a placeholder.
- Still open in `SpiritMainWindow.Ordered.cs`: `GenerateInputOutputStatesOnSave` and `AskToSaveDocument` (not started).

## Batch 17 — GenerateInputOutputStatesOnSave, AskToSaveDocument

- `GenerateInputOutputStatesOnSave` and `AskToSaveDocument` in `src/Quire/Mirrored/SpiritMainWindow.Ordered.cs`: exact (gates 35 and 36). Enum references qualified to their generated namespaces: `SaveAndSyncDialogResult` in `Quire.Controls.Core.Dialogs`, `GetInputValueTypes`/`GetOutputValueTypes` in `Quire.Controls.Core.IORegions`.
- Correction to the batch 16 note: `ExtractCaseInsensitiveDuplicates<T>` and the `DocumentInputsOutputsStatesGeneratingBeforeSave` event are already in the partial (lines near 2794 and 106). No new mirror member was needed.
- Release IL: PASS (`--project Quire`), 3333 checked, 0 failures.
- Still open: `TrySaveFile` (parked; more source forms to try, see the coordinator's list). The `LastCustomMarginValueSetting` setter stays parked. `EnsureLicenseManagerInstance` stays parked (`LicenseImpl`, Plpf).

## Batch 18 — TrySaveFile parked after six failed shapes

- `SpiritMainWindow.TrySaveFile` stays a placeholder. Six source shapes were tried and none matched. Each failed with the first difference at instruction 53 or 73, or with a call-order change:
  1. Combined condition inline (gates 27, 28): 322 vs 328 entries.
  2. Whole condition in a bool before `if (!IsDetachedCopy)` (gate 30): call order changed, the path test ran before the detached check.
  3. Bool inside `if (!IsDetachedCopy)` (gates 31, 33, standalone form): 326 vs 328 entries; Mathcad keeps the second operand's false value as `ldc.i4.0; br.s`, which Roslyn threads away.
  4. Each `||` operand in its own bool (gate 32): 328 entries, but one conditional branch is lost (a `brtrue` for the first operand's true path).
  5. Bool assigned from a ternary, nested (gate 37): 326 entries and one extra conditional branch (33 vs 32).
- The lambda inside `TrySaveFile` matches once its ternary polarity is `needsFinalMessage == InfoMessage ? None : Exclamation`, so the difference is only in the condition.
- Not tried: the local-function form. It would emit a call Mathcad does not make, so it cannot match.
- Release IL for the rest of the partial is unchanged (batch 17 landed as `21d44d692a85`).

## Batch 19 — re-test of parked members (gate 38), both still parked

- Re-tested with the coordinator's forms: named local held across statements, bool-local condition, and nested shared local.
- `TrySaveFile`: named local `isDetachedCopy` (`bool isDetachedCopy = options.IsDetachedCopy;`) read in the nested bool condition. Gate 38: conditional branches 31 vs 32, 330 vs 328 entries, first difference at instruction 53 (`brfalse 234` vs `brfalse 232`). Still parked. Shapes now seven: batch 18's six plus this named-local form.
- `LastCustomMarginValueSetting` setter: named copies `currentValue` and `newValue` for the first check, `ref` local for the nested check. Gate 38: 53 vs 51 entries, first difference at instruction 4 (Quire `ldloc.0`, Mathcad `stloc.1`). Still parked. Shapes now five: batch 16's three plus the named-copies form and a combined lifted check.
- `EnsureLicenseManagerInstance`: blocked by the unmirrored `LicenseImpl` (`Ptc.License.Plpf.dll`); source shape cannot change the result. Stays parked.
- Gate 38 totals: 3337 checked, 2 failures (both parked members above). Other members unchanged.

## Batch 20 — wrap-up re-test; handler and setter variants (no code landed)

- `OnFunctionalityServiceLicenseTypeChanged`: the Mathcad body is written (`Dispatcher.BeginInvoke(Background, Action)` with a try/catch around it). Parked, not landed. Running `layout.py` (after joining three-line headers, whitespace only) puts the handler in Mathcad order, but that reorder breaks other members: `.ctor` now differs at its first call (the `_visibilityDictionary` field initializer is out of order), and the handler's lambda is `<OnFunctionalityServiceLicenseTypeChanged>b__198_0` where Mathcad has `b__197_0`. Gate 39b: 3335 checked, 3 failures (`.ctor`, handler, the unmatched `b__198_0`). The reorder is not landed; the handler stays a `MirrorBlocked` placeholder until the field-order and ordinal question is settled with the layout tool's maintainer.
- `LastCustomMarginValueSetting` setter: eighth shape, one shared `ref` local for both checks (`ref ... current = ref _lastCustomMarginValueSetting;` used in `if (current == value)` and in the nested check). Gate 39c: 3334 checked, 1 failure, first difference at IL 1: Quire `ldflda` vs Mathcad `ldfld`. Mathcad reads the field by value for the first check and takes the `ref` only in the nested check, so one shared `ref` local cannot reproduce the first check. Parked.
- `TrySaveFile`: not re-gated with a `var` condition. `var` declares the same `bool` type, so its IL matches the bool-local forms already tested (gates 31–33, 37). Parked, unchanged from batch 19.
- `EnsureLicenseManagerInstance`: parked (`LicenseImpl`, Plpf).
- `GenerateInputOutputStatesOnSave` and `AskToSaveDocument` remain exact from batch 17 (gates 35, 36).

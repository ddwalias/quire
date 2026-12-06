# Scope B: mccore12, mcdepman, utl-mgd, engutils-mgd and the calculation consumers

- Owner: Orca worker task_be49cbd82cca (coordinator fdd6235e-0c22-404c-a221-3b766724035d).
- Branch: `feature/haiku-engine-scope-b`, from main `cb60e0129`. Scoping only: this doc is the only change. No `src/`, `tools/` or `Generated/` file was edited, and no original binary, IL or decompiled text is committed (D15).
- Question: after the interpreter removal (D43, commit `4cd901f12`), what does the real Mathcad engine path need from mccore12, mcdepman, utl-mgd, engutils-mgd, and what do Quire.Calculation, Quire.Calculation.Core and Quire.Controls.Worksheet need from the engine?
- Slice boundary: iengine (`Quire.Engine`), mceng and mcfront12 belong to other scoping slices. They appear here only where a slice-B assembly depends on them.

## Short answer

- **Quire.Calculation cannot calculate today.** `CalculationController.BindTo` calls `new EngineBuilder()`, which calls `Factory.NewFactory()`, and `Factory.CreateFactory` throws `MirrorStub.NotImplemented` (`src/Quire.Engine/Factory.cs:58`). The throw happens before any `IEngine` call. Even past that point, the `CreateEngine` stub and the `CalculationController` constructor stub both throw, and so do the result-processing paths.
- **Quire.Calculation.Core needs no engine.** Its project references only `Quire.Core`, its hand-written code never names `Quire.Engine`, and its Release IL gate passes (824 checked, 574 exact, 0 failures).
- **utl-mgd (`Quire.Engine.Utl`) is close.** Its gate has 370 checked, 346 exact, 0 missing, 0 unfinished. Two failures remain, both on compiler-support native rows (`__std_mismatch_2`, `new`), not on utl members.
- **mccore12 and mcdepman are far from done.** mccore12 has 80 stub bodies, all blocked on native DLLs and iengine types. mcdepman has 255 stub bodies (253 generated, 2 hand-written) and fails its gate on 441 missing pairs plus 3 other rows. Both use iengine types, so neither can be exact until the iengine contract exists.
- **engutils-mgd is mostly exact.** 230 of 242 checked are exact. Its failures are 29 missing unmanaged helpers, 1 constructor, and 2 Quire-only members (`CachingWrapper.GetValue/SetValue`) that D43 says must go.

## 1. Measured gate results (Release IL, `--all`)

Command, per project: `python tools/validation/release_il.py --base main --project <P> --all --results .mirror-cache/scope-b/<P>`. Base and candidate are both `main` at `cb60e0129`, so the candidate is unchanged. `--all` also fails on any Mathcad member with no Quire pair. The default gate does not, so the "missing" counts below are a completeness audit and not part of the normal per-batch gate. Reports are in the ignored `.mirror-cache/scope-b/<P>/release-il.json` in this worktree. Each run took about 2 to 13 minutes on this machine (wall clock, base and candidate builds together).

| Project | Gate | Checked | Exact (report field) | Missing Mathcad pairs | Unfinished | Failures | Failure breakdown |
|---|---|---:|---:|---:|---:|---:|---|
| `Quire.Engine.Utl` | FAIL | 370 | 346 | 0 | 0 | 2 | 2 native compiler rows (`__std_mismatch_2`, `new`) |
| `Quire.Engine.Utl` native pairs | | 55 | 53 | | | | 2 of 55 native pairs not exact |
| `Quire.EngutilsMgd` | FAIL | 242 | 230 | 29 | 3 | 32 | 29 missing, 1 constructor calls differ, 2 Quire-only members (`CachingWrapper.GetValue/SetValue`) |
| `Quire.Mccore12` | FAIL | 106 | 104 | 289 | 0 | 289 | all 289 are missing pairs: 287 `<Module>` CRT/unmanaged, 2 `Engine.DetectAlgos` natives |
| `Quire.Mcdepman` | FAIL | 390 | 295 | 441 | 2 | 444 | 441 missing (422 `<Module>`, 19 managed `depman`), 2 `DepManager.add_dep/remove_dep` (candidate calls `MirrorStub.NotImplemented`), 1 native `new` body differs |
| `Quire.Calculation.Core` | PASS | 824 | 574 | 0 | 0 | 0 | none |
| `Quire.Calculation` | FAIL | 271 | 246 | 2 | 15 | 17 | 13 stub calls (`MirrorStub.NotImplemented`), 1 `CalculationController` constructor calls differ, 1 `ValueToIResultNodeTransform` constructor with no Mathcad counterpart, 2 missing (`.cctor`, `Dispose` lambda) |
| `Quire.Controls.Worksheet` | FAIL | 3970 | 3144 | 28 | 116 | 144 | 113 stub calls, 28 missing, 3 other calls differ |

Notes on the counts:
- "Exact (report field)" is the report's own `exact` count, which covers every row of the project. It is not restricted to the checked list. I did not establish what the other flag on checked rows means, so I do not split checked rows into exact and non-exact further.
- `Quire.Mccore12` checked list: 72 rows end in `|True` and 34 in `|False`. The `False` rows are `Quire.msclr.lock` (12), `Quire.Engine.DetectAlgos` (9), CRT module-load handlers (12) and `ThisPointer` (1). I did not confirm what the flag means.
- `Quire.Calculation.Core` checked 824 and exact 574. I did not identify the 250 checked rows that are not flagged exact (abstract or declaration rows, most likely), so I do not claim they are exact.
- I did not run the default gate (`--base main --project <P>` without `--all`) on these projects. Its failures on unchanged members are not measured here.

## 2. Assembly facts

Source: `docs/mirror/assembly-map.json` (revision `9ef034caf95c`) and the source tree. Stub counts from source grep: `NotImplemented` in `src/<P>`. Import and dependent names are from the map and exclude framework references.

| Assembly | Project | Language and layout | Native imports | Mathcad refs (non-framework) | Quire dependents (map) | Stub bodies in source |
|---|---|---|---|---|---|---|
| `mccore12.dll` | `Quire.Mccore12` | C++/CLI. `Quire.Mccore12.csproj` plus `MixedMode/Mccore12Port.cpp` (307 lines) and `Quire.Mccore12.vcxproj`. No hand-written C# | `mctranslator`, `mshex`, `engutils`, `utl`, `msmpl`, `mcaduser` (plus CRT) | `efisymbolics_`, `engutils-mgd`, `iengine`, `mcdepman`, `mplasb`, `mplrun`, `msclr`, `utl-mgd` | `Quire.Mceng`, `Quire.Mcfront12` | 80, all in `Generated/` |
| `mcdepman.dll` | `Quire.Mcdepman` | C++/CLI. Hand-written C++ in `MixedMode/` (`DepmanPort.cpp`, `DepmanPosition`, `DepmanActionChain`, `DepmanAborter`, `DepmanSafeRun`, `DepmanNodeTimer`, `DepmanContracts.h`), 2,108 lines. Hand-written C# in `Mirrored/` (7 files) | `utl` (CRT) | `efisymbolics_`, `iengine`, `mplrun`, `utl-mgd`, `engutils-mgd` | `Quire.Mccore12`, `Quire.Mcfront12` | 255 (253 generated, 2 hand-written) |
| `utl-mgd.dll` | `Quire.Engine.Utl` | C++/CLI. `MixedMode/UtlPort.cpp` (1,768 lines with the vcxproj), `UTLLogging.def`. 35 hand-written C# files (`Hex.cs`, `Logging.cs`, `Mailbox.cs`, `LabelTrie.cs` and others) | `utl`, CRT | none | 11 projects, including `Quire.Engine`, `Quire.Mccore12`, `Quire.Mcdepman`, `Quire.Mceng` | 0 |
| `engutils-mgd.dll` | `Quire.EngutilsMgd` | C++/CLI. `MixedMode/` only: 16 C++ files, `EngutilsMgd.h`, `EngutilsNative.h`, `Quire.EngutilsMgd.vcxproj`, plus `engutils.def`, `msmpl.def`, `utl.def` (stopgap import libraries, D25). No `Generated/` folder. One hand-written C# file | `engutils`, `msmpl`, `utl`, CRT | `automationmgd`, `mplrun` | 7 projects, including `Quire.Engine`, `Quire.Mccore12`, `Quire.Mcdepman`, `Quire.Mceng`, `Quire.Mcfront12` | 0 |
| `Ptc.Calculation.dll` | `Quire.Calculation` | C# (`net10.0`). Hand-written files at the root plus `Mirrored/` and `Generated/` | none | `automationmgd`, `iengine`, `mplrun`, `Ptc.Calculation.Core`, `Ptc.Core` | `Quire`, `Quire.Controls.ExcelComponent`, `Quire.Controls.Worksheet` | 14 `NotImplemented` throws in hand-written root and `Mirrored/` files (none in `Generated/`) |
| `Ptc.Calculation.Core.dll` | `Quire.Calculation.Core` | C#. No `Quire.Engine` project reference. `Quire.Core` only | none | `Ptc.Core` | 14 projects | 0 |
| `Ptc.Controls.Worksheet.dll` | `Quire.Controls.Worksheet` | C#. 294 files | none | `Ptc.Calculation`, `Ptc.Calculation.Core`, `Ptc.Core`, and others. The Quire project references `Quire.Engine` by project only, and its source names no engine types | `Quire`, `Quire.Controls` | 156 stub lines (134 `MirrorStub` attributes) |

Tier counts in the map (informational, not verified here): mccore12 D 181; mcdepman D 410 with 89 abstract; utl-mgd D 211 with 10 abstract; engutils-mgd D 103; Ptc.Calculation A 139, B 102, abstract 7; Ptc.Calculation.Core A 281, B 383, abstract 209; Ptc.Controls.Worksheet B 1264, C 1580, abstract 574.

## 3. What Quire.Calculation breaks today

Call chain for a worksheet calculation, with the first point of failure:

1. `CalculationController.BindTo` (`src/Quire.Calculation/00_CalculationController.Callbacks.cs:40-42`) runs `_engineBuilder = new EngineBuilder()` when no builder exists.
2. `EngineBuilder()` (`src/Quire.Calculation/EngineBuilder.cs:44-48`) runs `new Factory()`, `AppendPath`, `factory.NewFactory()`, and then `WorkerStackSize` and `Initialize`. `NewFactory()` calls `CreateFactory()`, which is `=> throw MirrorStub.NotImplemented()` (`src/Quire.Engine/Factory.cs:58`). **First failure: here.** `Factory.cs`'s header says this placeholder replaced `new Internal.EngineFactory()` in `4cd901f12`.
3. If step 2 succeeded, `CreateEngine` (`src/Quire.Calculation/Mirrored/Calculation.EngineBuilder.cs:7`) throws, so no engine exists.
4. Then the `CalculationController` constructor (`Mirrored/Calculation.CalculationController.cs:15`) throws.
5. Result processing: `ProcessResult` (`CalculationController.DispatchedEngineCallbackHandler.cs:340`) calls `ParentGlobalErrorResultsDictionary` (line 324, stub) whenever `%result` is present, and `SetResult` (line 338, stub) is the public entry.

Every stubbed member in Quire.Calculation, with the reason:

| Member | File:line | Status | Reason |
|---|---|---|---|
| `EngineBuilder.CreateEngine` | `Mirrored/Calculation.EngineBuilder.cs:7` | stub, **park** | `IsLong` modopt: `int` handle out-parameters. C# cannot emit the modifier. |
| `CalculationController` constructor | `Mirrored/Calculation.CalculationController.cs:15` | stub, **park** | Mathcad runs field initializers before `object::.ctor`; Roslyn emits the base call first. Gate: calls differ at #0. |
| `HandleCalculatableUpdated` | `Mirrored/Calculation.CalculationController.cs:43` | stub, **park** | `IsLong` (int handle) |
| `HandleGetValueOfIdentifierBefore` | `Mirrored/Calculation.CalculationController.cs:47` | stub, **park** | `IsLong` |
| `HandleTreatCalculatableAsUpToDate` | `Mirrored/Calculation.CalculationController.cs:51` | stub, **park** | `IsLong` |
| `SetResult` | `CalculationController.DispatchedEngineCallbackHandler.cs:338` | stub, **park** | `IsLong` (`int handle`, `IEngine`) |
| `ParentGlobalErrorResultsDictionary` | `CalculationController.DispatchedEngineCallbackHandler.cs:324` | stub, **park** | `IsLong` |
| `CalculationController.Dispose` (static) | `00_CalculationController.Callbacks.cs:52-53` | stub, **park** | Lambda ordinal: Mathcad names it `<Dispose>b__12_0`, Quire `b__21_0`. `Dispose` must sit at member 12. |
| `HandleCalculateNow` | `00_CalculationController.Callbacks.cs:229` | stub, no park recorded | not yet mirrored |
| `HandleUnitSystemUpdated` | `00_CalculationController.Callbacks.cs:255` | stub, no park recorded | not yet mirrored |
| `HandleCalculatableAdded` | `00_CalculationController.Callbacks.cs:336` | stub, no park recorded | not yet mirrored |
| `AddCalculatableChild` | `00_CalculationController.Callbacks.cs:337` | stub, no park recorded | not yet mirrored |
| `HandleCalculatableMoved` | `00_CalculationController.Callbacks.cs:338` | stub, no park recorded | not yet mirrored |
| `HandleCalculatableRemoved` | `00_CalculationController.Callbacks.cs:339` | stub, no park recorded | not yet mirrored |

That is 14 throws: 8 parked and 6 unparked. All 14 are measured as stubs by the source grep and by the gate's "stub calls" failures. Of the 8 parks, 6 are the `IsLong` handle problem, which the C++/CLI `IEngine` contract (the iengine slice) must solve. The other 2 are layout issues: the `Dispose` lambda ordinal and the constructor's base-call order. The 6 unparked stubs have no recorded reason. They are ordinary unfinished members in `Mathcad` order, and they are not blocked on the engine as far as I could see.

Two non-stub Quire.Calculation failures are Quire-only or mismatched shapes, not stubs: the `ValueToIResultNodeTransform` parameterless constructor has no Mathcad counterpart (the Mathcad constructor takes an `IResultNodeFactory`), and the `.cctor` has no Quire pair.

Quire.Calculation.Core: no stubs, no engine dependency, passes the gate.

Quire.Controls.Worksheet: 156 stub lines, of which 6 mention calc or engine names (`InitializeCalculationOptionsAndSystemVariables`, `UpdateEngineRestrictedMode`, `HandleToggleCalculationOptions`, `HandleToggleBinOctHexModeCalculationOption` and two more). The project never names `Quire.Engine` types in its hand-written or generated source. Its only engine reach is the project reference to `Quire.Engine`, plus the calculation controller through `Quire.Calculation`. Its 116 unfinished members and 113 stub-call failures are almost all UI members.

## 4. Engine members each slice-B consumer needs

**Quire.Calculation (from `src/Quire.Calculation`, excluding Generated):**

- `IEngine` members called directly: `StartWorkers`, `StopWorkers`, `SetSynchronousCallbacks`, `GetSynchronousCallbacks`, `SetOption`, `GetOption`, `GetAutoCalc`, `SetAutoCalc`, `RecalculateAll`, `RegisterComponent`, `UnregisterComponent`, `SetNumThreads`, `GetVersion`, `IsBusy`, `IsUpToDate`, `AddNodeCallback`, `Dispose`, and the events `OnBusy` and `OnUpToDate`.
- `IFactory` and `Factory`: `NewFactory`, `Initialize`, `WorkerStackSize`, `NewEngine`, `Dispose`, plus `AppendPath` on `IFactoryFactory`.
- `IBuiltin`: one field (`00_CalculationController.Callbacks.cs:21`).
- Results: `SetResult(int, IEngine, Dictionary<int, ICalculatable>)` and `ProcessResult` read an `IDictionary` with keys `%result` and `%errors-new`. Those keys come from the engine's node callbacks.
- `Quire.Mpl.Run` types in `DataExchangeHandler.cs` and `EngineErrorHandler.cs`. These are Mpl types, not engine types.

**Quire.Calculation.Core:** no engine members. Its result types (`EngineResult`, `XmcdToIResultNodeTransform`, `ResultConverter`) work on XML and its own result nodes.

**Quire.Controls.Worksheet:** none directly.

**mcdepman (from the stub signatures and the map):**

- `Engine.BooleanCallback` (10 stub signatures), `Engine.NodeStatus` (4), and `Engine` callbacks used by `IDepman`.
- utl-mgd types: `SafeMutex`, `TaskQueue`, `Function`, `InterruptControl`, `LabelSet`.
- Native `utl` (`utl.InterruptControl`, 5 stub signatures).
- mcdepman itself does not reference `iengine` for its own types beyond these. The map lists `iengine` as a dependency, so the `IEngine` contract must be in place before mcdepman's engine-facing members can be exact.

**mccore12 (from the stub signatures and the map):**

- `Engine.E` (5), `Engine.ModuleEnv` (4), `Engine.MCCore12` (2), `Engine.options` (2), `Engine.CoreFactory`, `Engine.RedefMap`, `Engine.AlgorithmMap`, `Engine.Unmanaged.label_root`.
- `Hex.*` types (`Interpreter`, `Environment`, `Module`, `Names`, `Error`) that come from native `mshex`/`msmpl`.
- `depman.*` types from mcdepman (`Environment`, `Action`, `ActionResult`).
- Native DLLs: `mctranslator`, `mshex`, `engutils`, `utl`, `msmpl`, `mcaduser`. Quire has no exact native projects for these yet (`mshex` and `utl` are in the native gate with their own checkpoints).

**utl-mgd and engutils-mgd:** each needs only its native imports (`utl`, `engutils`, `msmpl`) and CRT. engutils-mgd also needs `automationmgd` and `mplrun` by reference.

## 5. Estimates

Ranges with the assumption behind each. No figure here is measured. They are planning aids from the gate counts and the checkpoint history.

| Work | Estimate | Assumption |
|---|---|---|
| utl-mgd: resolve the 2 native compiler rows, or formally exclude them | 0.5 to 2 days; open-ended if the shape cannot be matched | Precedent: the parked `_Emplace_reallocate` in `lane-utl-position.md` shows some compiler shapes are not reproducible with the pinned toolchain. |
| engutils-mgd: the 29 missing helpers, 1 constructor, 2 Quire-only members, 3 unfinished | 2 to 5 days | The `<Module>` helpers are `std`/`boost` shapes that follow utl's pattern. The Quire-only `CachingWrapper` members must be removed per D43. The `MplUtils` mismatch in its checkpoint is still open. |
| mcdepman: 255 stub bodies, 19 managed missing, 2 wrong bodies, 1 native body | 2 to 6 weeks | The checkpoint records 32 batches, with batches of 8 to 15 members (17 to 32 batches for 255 stubs). Each gate run took about 13 minutes. The `add_dep`/`remove_dep` evaluation-order issue is known and may take longer. |
| mccore12: 80 stub bodies | 1 to 3 weeks once unblocked; blocked until native mctranslator, msmpl, mshex, engutils, utl and mcaduser are usable and the iengine types exist | 5 to 10 batches of 8 to 15 members. Blocking is measured: `lane-mccore12.md` lists the same blockers. |
| Quire.Calculation: 6 unparked stubs | 2 to 5 days | The bodies are short UI command handlers; no reason is recorded for them. |
| Quire.Calculation: 6 `IsLong` parks and 2 layout parks | 1 to 2 weeks after the iengine `IEngine` C++/CLI contract lands; the layout parks need 0.5 to 1 day each | The C++/CLI `IEngine` is the iengine slice's work and is not estimated here. `Dispose` and the constructor are a separate ordinal and base-call question. |
| Quire.Calculation.Core | 0 days | Gate passes. |
| Quire.Controls.Worksheet | not estimated | 116 unfinished members, almost all UI. Outside the engine path. |

Overall for the calculation path: the engine cannot exist until mcdepman and mccore12 are exact and the iengine contract exists. My rough range for the first working calculation is several weeks to a few months. The assumption is that the batch cadence in the checkpoints holds and that no native DLL has to be ported from scratch. This is the least certain part of the doc.

## 6. What I could not measure

- The default gate on these projects (without `--all`), which is the gate used per batch.
- The meaning of the `|True`/`|False` flag on checked rows, and how many of the 250 non-exact rows in `Quire.Calculation.Core` are abstract or declaration rows.
- Whether the 422 `<Module>` missing members in mcdepman and 287 in mccore12 can ever pair under the gate, or whether they are compiler support that the gate should exclude. The gate treats them as failures only under `--all`.
- Engine behaviour at run time. Nothing here runs a calculation.
- The iengine contract and its 46 `IsLong` members, which belong to the other slice.
- Per-member Mathcad counts for mccore12 and mcdepman. I used the gate's checked and missing fields, not an independent member count.
- Build time for each candidate beyond the rough per-run timings above.

## 7. D43 and other findings

- `Quire.EngutilsMgd` has two Quire-only members with no Mathcad counterpart: `Quire.Engine.CachingWrapper.GetValue` and `SetValue`. D43 says these must be removed. Their `.ctor` also calls differ (a `Dictionary` construction).
- `Quire.Calculation` has `ValueToIResultNodeTransform`'s parameterless constructor with no Mathcad counterpart. Mathcad's constructor takes an `IResultNodeFactory`. This is a Quire-only overload under D43.
- `Quire.Mcdepman` has 2 hand-written stubs outside `Generated/`, which I did not classify.

## Release IL report

- `python tools/validation/release_il.py --base main --project <P> --all --results .mirror-cache/scope-b/<P>` for `Quire.Mccore12`, `Quire.Mcdepman`, `Quire.Engine.Utl`, `Quire.EngutilsMgd`, `Quire.Calculation.Core`, `Quire.Calculation`, `Quire.Controls.Worksheet`. Results in section 1. Reports are in the ignored worktree cache (`.mirror-cache/scope-b/`).
- No member changed, so the default gate judges nothing. The `--all` results are the measurements.

## Remaining mismatches

- `Quire.Mccore12`: 80 stub bodies, 289 missing pairs (287 `<Module>`, 2 managed).
- `Quire.Mcdepman`: 255 stub bodies (2 hand-written); 441 missing pairs; `add_dep`/`remove_dep` calls differ (candidate calls `MirrorStub`); 1 native body differs (`new`).
- `Quire.Engine.Utl`: 2 native compiler rows.
- `Quire.EngutilsMgd`: 29 missing pairs; 1 constructor; 2 Quire-only `CachingWrapper` members; 3 unfinished.
- `Quire.Calculation`: 14 stubs (8 parked, 6 unparked), 15 unfinished, 2 missing, 1 constructor, 1 Quire-only constructor.
- `Quire.Controls.Worksheet`: 116 unfinished, 113 stub calls, 28 missing, 3 other calls differ.
- `Quire.Calculation.Core`: none.

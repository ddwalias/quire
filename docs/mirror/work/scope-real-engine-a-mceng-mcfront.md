# Scope A: Quire.Mceng, Quire.Mcfront12 and the iengine Factory/IEngine surface

- Owner: Orca worker task `task_7ae54a1d34da` (coordinator `fdd6235e-0c22-404c-a221-3b766724035d`).
- Branch: `feature/haiku-engine-scope-a`, from `main` at `cb60e0129`. Scoping only: this doc is the only change. No `src/`, `tools/` or Generated file was edited. No original binary, IL or decompiled text is committed (D15). Whole-assembly IL and gate reports live in the ignored `.mirror-cache/scope-a/`.
- Question: what is needed for a worksheet calculation to run end to end (Factory, engine creation, calculate, results) through the real `mceng`/`mcfront12` chain, and whether Mathcad's `AppDomain.CreateInstanceAndUnwrap` load path can be exact on .NET 10.

## Short answer

1. **Premise correction.** `AppDomain.CreateInstanceAndUnwrap(string, string)` is not unsupported on .NET 10 in the probe below. It exists on `net10.0`, is not `[Obsolete]`, resolves the assembly by name, and returned an `Engine.FactoryImp` when the original `mceng.dll` and its dependencies sat beside the probe. It is not a named blocker by itself.
2. **Two literal-name blockers.** The exact `Factory` IL passes the literals `"mceng"` and `"Engine.FactoryImp"`. Quire's build produces `Quire.Mceng.dll` (assembly `Quire.Mceng`) and names the type `Quire.Engine.FactoryImp`. Both lookups fail at run time (measured below). Fixing it needs a naming decision for the assembly name and type namespace, not an IL change.
3. **Deployment edge missing.** No project references `Quire.Mceng`, so its output is never copied beside the application. A load-by-name only works after an explicit reference or copy edge from an app-level project.
4. **Today nothing runs.** `Quire.Engine` `Factory.CreateFactory` is a `MirrorStub` throw, and D43 removed the interpreter. Quire.Calculation's `EngineBuilder` therefore cannot create an engine.
5. **Minimum for end to end** is the `Factory` quartet, the 10 `FactoryImp` members on the creation path, and the `MCFront12` startup and calculation closure (about 74 methods measured, up to all 158 `MCFront12` methods estimated). That closure reaches `mccore12` (`MCCore12.Instance`), `mslisp` (Lisp interpreter, runs `front12.lisp`), `mcdepman`, and native `utl`, `mspcons`, `msprolog`. `mccore12` is blocked on native and Mpl dependencies outside this slice and is the binding constraint.

## 1. Measured status today

Counts from `ilspycmd -il` on each original (whole assembly, cached locally). Gate numbers from `tools/validation/release_il.py --base main --project <p>` (default) and with `--all`, run on this branch.

| Assembly / Quire project | Layout | IL methods (all / Engine.* or Native.*) | Quire stubs today | Default gate | `--all` gate |
|---|---|---|---|---|---|
| `mceng.dll` / `Quire.Mceng` | C++/CLI mixed mode. `src/Quire.Mceng/MixedMode/McengPort.cpp` (216 lines), `Quire.Mceng.vcxproj` (`TargetName` `Quire.Mceng`), `Quire.Mceng.csproj` (`net10.0-windows`). No C# members, no `Generated/`. | 159 / 13 (1 type, `Engine.FactoryImp`, 7 fields, 1 property) | 0 | PASS, 159 checked | PASS, 159 checked, 154 exact, 0 missing, 0 failures, 0 skipped. Native pairs 41/41 exact, toolset support 66. The report's exact counter is 5 below checked; I did not resolve the difference. |
| `mcfront12.dll` / `Quire.Mcfront12` | C++/CLI mixed mode. `MixedMode/Mcfront12Port.cpp` (2,166 lines), `Mcfront12Parse.cpp` (37), `Quire.Mcfront12.vcxproj`. C# `Generated/Mirror/` has 41 files with 327 `MirrorStub.NotImplemented` throws. | 639 / 316 across 40 types (`Engine.MCFront12` alone: 158 methods, 4,421 IL instructions) | 327 throws | PASS, 251 checked, 245 exact, 0 failures, 77 Mathcad members with no Quire pair (skipped). Native pairs 18/18 exact. | FAIL on the completeness audit only: 0 changed-member failures, 77 unpaired Mathcad members. Breakdown: 38 CRT/std `<Module>`, 22 utl/boost `<Module>`, 8 other `<Module>`, 6 `DocumentLogging` initializers, 2 `std` string members, and `NodeMap.GetLastCENode` (parked per `lane-mcfront12.md`). |
| `iengine.dll` / `Quire.Engine` | Listed as C++/CLI in the assembly map (target), but the project on `main` is C#: `Quire.Engine.csproj`, `Factory.cs`, `IEngine.cs`, `Generated/Mirror/` (13 files). The interpreter is gone (D43). | 218 total / 136 across 17 types. `Factory`: 4 methods (ctor, `AppendPath`, `NewFactory`, `CreateFactory`). `IEngine`: 78 method rows, 2 properties, 2 events. | 80 generated-stub skips (the assembly map says 74; I did not reconcile) | PASS, 0 checked. Skipped: 80 generated stubs, 22 unchanged and never matched, 6 product-only (D21), 3 unpaired. Unfinished 89. | FAIL, 136 checked, 0 exact, 111 failures, 3 missing. Failures are declaration differences (the `IsLong` modopt on `PutMessage` and others), stub calls, and product-only members. |

Notes on the table:
- The assembly map's `tiers` counts (for example mceng D 19, mcfront12 D 650) are not method counts from the IL. I used the ILSpy census above instead.
- The `Quire.Engine` `--all` run includes types outside the calculation path (`EngMailbox`, `ComponentHelpers`, `RedefInfo`, `AlgoInfo`). Those are the 66 `=> throw` stubs in `IEngine`/`EngMailbox` that `lane-1a-engine.md` already recorded.

## 2. Consumers

- **Quire.Mceng**: no project references it. Its own references are `Quire.Mirror`, `Quire.Engine`, `Quire.Engine.Utl`, `Quire.Mpl`, `Quire.EngutilsMgd`, `Quire.Mccore12`, `Quire.Mcfront12`, `Quire.Mslisp`. The assembly map lists `dependents: []`.
- **Quire.Mcfront12**: referenced only by `Quire.Mceng`.
- **Quire.Engine** (the IEngine/Factory surface): referenced directly by `Quire.Calculation` and `Quire.Mceng`. The assembly map's dependents are `Quire.Calculation`, `Quire.Controls.Worksheet`, `Quire.Mccore12`, `Quire.Mcdepman`, `Quire.Mceng`, `Quire.Mcfront12`. Test projects that reference it (from `scope-engine-cppcli.md`, not re-measured here): `Quire.Calculation.Tests`, `Quire.Differential.Tests`, `Quire.EquationEditor.Tests`, `Quire.Mirror.Tests`, `Quire.Engine.Tests`.
- **Quire.Calculation's engine path**: `src/Quire.Calculation/EngineBuilder.cs` lines 44 to 47 call `new Factory()`, `AppendPath`, `NewFactory()`, `WorkerStackSize`, and `Initialize`. `00_CalculationController.Callbacks.cs` uses about 20 distinct `IEngine` members by name (`StartWorkers`, `StopWorkers`, `SetSynchronousCallbacks`, `GetSynchronousCallbacks`, `SetAutoCalc`, `GetAutoCalc`, `RecalculateAll`, `SetOption`, `GetOption`, `SetNumThreads`, `RegisterComponent`, `UnregisterComponent`, `GetVersion`, `IsBusy`, `IsUpToDate`, `OnBusy`, `OnUpToDate`, `AddNodeCallback`, `Dispose`, plus `CreateEngine`). The handle-based members that compute results are in `MirrorBlocked` members (8 lines in `src/Quire.Calculation`) and are blocked on `modopt(IsLong)`.

## 3. Managed and native imports (from the IL)

- **mceng**: native `utl`, `msvcp140`, `vcruntime140`, `Ijwhost`; 36 `lasterr` cdecl P/Invokes and 2 `KERNEL32` P/Invokes. Managed: `iengine` (`IEnginePriv.Initialize`), `mccore12` (`MCCore12.Instance`), `mcfront12` (`MCFront12` ctor, `Initialize`, `Dispose`), `utl-mgd` (`SafeMutex`, `SafeWaitHandle`), `engutils-mgd` (`CollectionUtils.Copy`), `System.Collections.Hashtable`, `GC.KeepAlive`.
- **mcfront12**: native `utl`, `mspcons`, `msprolog`, `msvcp140`, `vcruntime140`, `vcruntime140_1`, `Ijwhost`; 43 `lasterr` cdecl and 2 `KERNEL32` P/Invokes. Managed: `mslisp` (`Interpreter`, `Symbol`, `Condition`, `Factory.NewInterpreter`, `add_function`, `set_special`, `load_file`, `eval`, `intern`), `mcdepman` (`Depman`, `Action`, `ActionResult`, `Scope`, `Environment`), `mplrun` (`Mcd.RuntimeOptions`, `Rts`), `utl-mgd` (`Function`, `SafeMutex`, `LabeledDictionary`), `mccore12` (`MCCore12` stored in `m_core`, passed into the Lisp `initialize` function), `System.Threading.Thread`, `Microsoft.Win32.Registry`. The init loads Lisp source at run time (`load_file`) from a path derived from `Path.GetDirectoryName` of a computed path. The install ships `lisp/front12.lisp`, `lisp/lisp.lisp` and `lisp/solve.lisp`. I did not trace the exact path derivation.
- **iengine** (`Factory`): `utl` native `UpdatePathForPlatformAndDestdir`; `Microsoft.Win32.Registry` reads `SOFTWARE\Mathsoft\Mathcad 15\Engine` `Path`; `mplrun` `Rts.AssemblyPath`; `AppDomain.CurrentDomain.CreateInstanceAndUnwrap("mceng", "Engine.FactoryImp")` in `NewFactory` and the private `CreateFactory`. The `NewFactory` IL returns the result with no cast; the value is returned as `IFactory`.

## 4. The Factory load path on .NET 10

What the original does: `Factory.NewFactory` and `CreateFactory` call `CreateInstanceAndUnwrap("mceng", "Engine.FactoryImp")` and return the object. `FactoryImp.CreateEngine` (in `mceng`) then builds `MCFront12(this, MCCore12.Instance(), engineCount, workerStackSize)` and calls `IEnginePriv.Initialize(appData)`.

Probe (scratch project in the session scratchpad, not in the repo; `net10.0`, SDK 10.0):

| Setup | Result |
|---|---|
| Method lookup by reflection | Found; not `[Obsolete]` |
| No `mceng.dll` in the app base | `FileNotFoundException`: could not load 'mceng' |
| `mceng.dll` in the app base, `probe.deps.json` present | `FileNotFoundException` (deps.json controls probing; the file was not probed) |
| `mceng.dll` in the app base, no deps.json, Mathcad install DLLs beside it | Returned an `Engine.FactoryImp` (the constructor ran) |
| Same, type name `Quire.Engine.FactoryImp` | `TypeLoadException`: could not resolve type 'Quire.Engine.FactoryImp' in assembly 'mceng' |

Consequences for Quire's build:
- The exact literal `"mceng"` needs an assembly whose simple name is `mceng` (the `Quire.Mceng` project's `TargetName` is `Quire.Mceng`, `Quire.Mceng.vcxproj` line 33).
- The exact literal `"Engine.FactoryImp"` needs a type named `Engine.FactoryImp`. The current `MirrorOf("Engine.FactoryImp, mceng")` mapping is on `Quire::Engine::FactoryImp`, so the runtime name is `Quire.Engine.FactoryImp`.
- Literal constants are source under D19, so the strings must be typed exactly. Changing them is an IL change, which the gate rejects.
- Options (maintainer decision, not made here):
  - (a) Name the assembly `mceng` and put the type in namespace `Engine`. This changes the Quire namespace convention for this assembly (D20 and `Rules.cs`).
  - (b) Keep the names. Factory stays a non-matching body that throws at run time. This needs a gate exemption, which the rules do not allow.
  - (c) Park `Factory.NewFactory` and `CreateFactory` (`MirrorStub` plus `MirrorBlocked`), as in `lane-engine-cppcli.md` option C. Nothing runs through `Factory`.
- Deployment: with option (a), an app-level project still needs a `ProjectReference` or copy edge to `Quire.Mceng`. That is a csproj change in another project and needs its owner's approval.

## 5. Minimum set for a worksheet calculation

Measured by call closure over the whole-assembly IL. Entry points: the creation path (`FactoryImp.CreateEngine`, the `MCFront12` ctor and `Initialize`) plus the calculation-facing members Quire.Calculation uses. The closure follows calls by method name, so overloads are merged. It is an approximation.

| Group | Members | IL instruction rows (measured) | Notes |
|---|---|---|---|
| iengine `Factory` | ctor, `AppendPath`, `NewFactory`, `CreateFactory` | code sizes 62, 49, 31, 25 bytes | Blocked on the naming decision (section 4). |
| iengine `IFactory`, `IEngine` | signatures only (no bodies) | n/a | `IEngine` needs `modopt(IsLong)`, so it needs a C++/CLI declaration (`scope-engine-cppcli.md` option F). |
| mceng `FactoryImp` (creation path) | ctor 26, `Initialize` 12, `NewEngine` 5, `CreateEngine` 37, `OnCreate` 17, `OnDestroy` 15, `WorkerStackSize` get/set 3 and 28, `GetEngines` 19, `Dispose` 8, finalizer 66 | about 170, plus 66 for the finalizer | `VerifyIntegrity` (283) is not on the calculation path. |
| mcfront12 startup (ctor + `Initialize`) | 25 methods | 965 | Reaches `mslisp` and `mcdepman` calls. |
| mcfront12 startup + calculation entries | 74 methods | 2,014 | Entries: `AddAfter`, `AddAfterAndSet`, `AddBefore`, `Remove`, `SetValue`, `Update`, `GetValueSync`, `CalculateNow`, `RecalculateAll`, `StartWorkers`, `StopWorkers`, `SetAutoCalc`, `GetAutoCalc`, `SetSynchronousCallbacks`, `GetSynchronousCallbacks`, `AddNodeCallback`, `IsBusy`, `IsUpToDate`, `OnBusy`, `OnUpToDate`, `GetVersion`, `Dispose`, `SetNumThreads`, `SetOption`, `GetOption`, `RegisterComponent`, `UnregisterComponent`, `GetNodeType`. |
| mcfront12 whole `MCFront12` class | 158 methods | 4,421 | Upper bound. Lisp callbacks (`lispf`, `add_function`) reach methods this closure does not follow. Not measured. |
| mccore12 `MCCore12.Instance` | 1 method, 2 instructions | 2 | Its `.cctor` and `.ctor` closure: 41 methods, 1,140 instructions, including `mplrun`, `mplasb`, `efisymbolics_` and native `std`/CRT calls. Outside this slice. |

Estimate for this slice (ranges, with the assumption behind each):
- Managed methods that must be exact for a calculation in the slice: about **90 to 160**. Low end: the closures above (4 + 10 + 74 + the Factory quartet) if Lisp callbacks reach nothing new. High end: all of `MCFront12` (158) plus `FactoryImp` plus `Factory`. Assumption: the Lisp callbacks reach only methods already in the class.
- Outside this slice, not measured: the `mslisp` interpreter (220 stubs, assembly map), `mcdepman` (255 stubs), and the `mccore12` native chain. The assumption behind the calculation's results is that they must be exact too; I did not measure how many of their members the calculation reaches.

## 6. Blockers, and what I did not measure

Named blockers:
1. **Factory names** (section 4). A maintainer naming decision, plus a deployment edge.
2. **IEngine is C#** (`IsLong` modopt on 46 `IEngine` methods). `Quire.Engine` cannot match on `main`. Option F in `scope-engine-cppcli.md` is held (see `lane-engine-cppcli.md`).
3. **mccore12 native chain**: `MCCore12.Instance`'s `.cctor` path needs `mplrun`, `mplasb`, `efisymbolics_`, and natives `mshex`, `msmpl`, `mctranslator`, `mcaduser`, `engutils`, `utl`. `mccore12` is 80 stubs, status incomplete, and `lane-mccore12.md` records those natives as unported.
4. **mslisp** (220 stubs) and **mcdepman** (255 stubs) are on the `MCFront12` path. Both are C++/CLI and outside this slice.
5. **Quire.Calculation** has parked members (`MirrorBlocked`) on the handle path, so calculation cannot run even if the engine chain is exact.
6. **Install data**: `lisp/front12.lisp`, `lisp/lisp.lisp`, `lisp/solve.lisp` are read at run time. Quire must ship or locate them.

Not measured:
- No worksheet has been run end to end; the probe ran only the `Factory` load path.
- The Lisp-callback closure of `MCFront12` (section 5, upper bound).
- Whether the 28 calculation entries in section 5 are complete: they come from a name-based grep of Quire.Calculation, not a call graph of the Quire code.
- The `mceng` gap of 5 between checked (159) and exact (154) in the `--all` report.
- The `Quire.Engine` stub count: the gate skips 80 generated stubs, the assembly map says 74.
- Test dependents (not re-measured in this run).
- Gate runtimes (the four runs took about 2 hours in total; not recorded per run).

Effort estimates (ranges, assumptions stated):
- Naming decision plus deployment edge: 0.5 to 1 day, assuming the maintainer decides the names promptly and one csproj edit suffices.
- IEngine as C++/CLI (`scope-engine-cppcli.md` option F): 2 to 4 days, from that doc's estimates (scaffolding 1 to 2, the nine failures and ComponentHelpers about 1, interpreter move 0.5 to 1). Those estimates were not re-measured.
- `mcfront12` closure exact (74 to 158 methods, 2,014 to 4,421 IL instructions): 1 to 4 weeks, assuming the remaining members do not need new C++ shapes. I have no measured throughput; the checkpoints show batches of a few to about 20 members. The `GetLastCENode` codegen issue (`lane-mcfront12.md`) shows that some members can be blocked for a long time.
- `mccore12`, `mslisp`, `mcdepman` closures: not estimated; not measured.

## Reproduce

```
python tools/validation/release_il.py --base main --project Quire.Mceng
python tools/validation/release_il.py --base main --project Quire.Mceng --all
python tools/validation/release_il.py --base main --project Quire.Mcfront12
python tools/validation/release_il.py --base main --project Quire.Mcfront12 --all
python tools/validation/release_il.py --base main --project Quire.Engine
python tools/validation/release_il.py --base main --project Quire.Engine --all
```

Reports are in the ignored `.mirror-cache/scope-a/results/`. The IL dumps are `ilspycmd -il <original>.dll` into `.mirror-cache/scope-a/`. The probe is in the session scratchpad and is not committed.

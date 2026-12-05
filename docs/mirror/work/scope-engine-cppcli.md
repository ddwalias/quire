# Scope: Quire.Engine as a C++/CLI mirror of iengine.dll

- Owner: Orca worker task_32e6acb780a0 (session cad3cf3f-85a0-4aca-9664-383947e7c55e), coordinator fdd6235e-0c22-404c-a221-3b766724035d.
- Branch: `feature/haiku-engine-scope`, from main `c86478d99`. Scoping only: this doc is the only change. No `src/` or `tools/` file was edited, and no original binary, IL or decompiled text is committed.
- Question: what it takes for the `IEngine` surface to carry Mathcad's `modopt(IsLong)` (C++ `long` handles), so the parked handle members can match.

## Short answer

- Mathcad's `Engine.IEngine` has 46 methods whose signature carries `int32 modopt(IsLong)`. Across `iengine.dll`, 51 `Engine.*` methods do. C# cannot write that modifier, so Quire's C# `IEngine` cannot carry it.
- A scratch spike (outside the repo, see section 5) shows that declaring the interface in C++/CLI with `long` does produce the modifier. A C# consumer's call sites and a C# class's bridge methods also carry it, and a C# class can implement the C++/CLI interface with plain `int` and run. So the modifier problem is solved by where the interface is declared, not by any Quire-side C# workaround.
- The expensive part is structural, not the modifier. iengine must become one C++/CLI DLL named `Quire.Engine` (D20). The C++ DLL then replaces the whole Release output (the Efiutl pattern), so the C# interpreter in `src/Quire.Engine/Internal/` and the `Factory` body must move or be handled first.
- Recommendation: convert `Quire.Engine` in place to the wrapper-plus-`MixedMode` pattern, move the interpreter to a C# support project, and get a maintainer decision on `Factory` before landing. Do not take the separate-interface-DLL option: it breaks D20 and the gate would not credit the IEngine members.

## 1. IsLong in iengine.dll

Source: `python tools/reference/reference.py <type> --assembly iengine --il`, and the whole-assembly IL in the ignored cache (`.mirror-cache/iengine/e34c1c468b07e201/iengine.il`). Counts are from that IL file.

| Type | Methods with IsLong in signature | Modifier occurrences | Notes |
|---|---:|---:|---|
| `Engine.IEngine` | 46 | 64 | 78 method rows, 2 properties (`IsBusy`, `IsUpToDate`), 2 events; none of the property or event types carry a modifier |
| `Engine.IEngineUnstable` | 1 | 1 | `GetNodeType(int32 h)` |
| `Engine.NodeCallback` (delegate) | 2 | 4 | `Invoke`, `BeginInvoke` |
| `Engine.Entry` | 1 | 3 | one field and one method |
| `Engine.EngMailbox` | 1 | 6 | one method signature, plus further occurrences in bodies |
| `Engine.IEnginePriv` | 0 | 0 | `Initialize(string)` only |
| `Engine.IMCEngine`, `IBuiltin`, `IFactory`, `IFactoryFactory`, `Factory`, `NodeStatus`, `NodeType`, `BooleanCallback`, `RedefInfo`, `AlgoInfo`, `ComponentHelpers` | 0 | 0 | |

The `<Module>` type and the CRT/C++ support types carry the rest: `CallConvCdecl` (93), `IsConst` (41), `ThisPointer` (40), `IsImplicitlyDereferenced` (8), `GCHandle` (7), `IsBoxed` (7). Those belong to C++ compiler support and to native-style members. None sits on IEngine.

The `Engine.*` total of 51 matches `docs/mirror/work/lane-1a-engine.md`.

## 2. What Quire.Engine is today

- **Project type:** a plain C# SDK project, `src/Quire.Engine/Quire.Engine.csproj`, `net10.0`. It has `ProjectReference`s to `Quire.Mpl` and `Quire.Mpl.Runtime`, and imports `Generated/Mirror.props`, which adds `Quire.Mirror`, `Quire.Automationmgd`, `Quire.Engine.Utl` and the test `InternalsVisibleTo`s. No `MixedMode/` folder, no native code, no Release hook.
- **Assembly map:** the unit is `Quire.Engine` / `iengine.dll`, language `CppCli` (target), `host: Quire.Engine`, `split: false`, `interim: null`. It is therefore an unmarked C# host for a C++/CLI original. D-interim-split requires a marker for that case, and there is none.
- **Files (31 in total):**
  - `IEngine.cs` (125 lines, hand-written): `NodeCallback`, `BooleanCallback`, `NodeStatus`, `NodeType`, the `IEngine` partial, `IBuiltin`, `IEnginePriv`, `IEngineUnstable`, `IMCEngine`.
  - `Factory.cs` (59 lines, hand-written): `IFactoryFactory`, `IFactory`, and `Factory`. `CreateFactory()` returns `new Internal.EngineFactory()`.
  - `Internal/` (13 files, about 2,680 lines, hand-written): Quire's own calculation interpreter and engine. `WorksheetEngine` is the only class that implements `IEngine`. The rest are `Interpreter*.cs`, `Builtins`, `Env`, `Ops`, `Numerics`, `MatrixOps`, `Rl`, `NodeResult`, `TraceVal`, `CalcException`. It uses `Quire.Mpl.Run` and `Quire.Mpl.Internal`.
  - `Generated/Mirror.props` and 13 `Generated/Mirror/Engine.*.g.cs` (MirrorGen output, do not edit). `Engine.IEngine.g.cs` holds 50 `=> throw MirrorStub.NotImplemented()` bodies. `EngMailbox` has 5, `ComponentHelpers` 4, `RedefInfo` 4, `AlgoInfo` 3, which gives 66 throw bodies. The file count of `[MirrorStub]` attributes is 89. The assembly map reports 73 stub bodies for the unit. The gap (7) is probably empty-body constructors and `Dispose`, as lane-1a noted, but I have not checked it.
- **Generated stubs for IEngine and IEnginePriv:** `Engine.IEngine.g.cs` declares `partial interface IEngine : IDisposable` with the 50 throw stubs and no body for the properties and events. `Engine.IEnginePriv.g.cs` is an empty `partial interface IEnginePriv : IEngine` with no stubs, so its one hand-written member is not reported as a stub.
- **Build:** `dotnet build` of the C# project only. The only reference to the C++/CLI world is `Quire.Engine.Utl`, which is itself a mixed-mode wrapper.

## 3. How a mixed-mode project is structured (Quire.Efiutl, Quire.Engine.Utl)

- **Files:** `src/Quire.Efiutl/Quire.Efiutl.csproj` (`net10.0`, `ProduceReferenceAssembly=true`, `UseIJWHost=true`, imports `Generated/Mirror.props`, keeps C# partials in `Mirrored/`) and `src/Quire.Efiutl/MixedMode/Quire.Efiutl.vcxproj` (`DynamicLibrary`, `PlatformToolset v145`, `CLRSupport NetCore`, `TargetName Quire.Efiutl`, `LanguageStandard stdcpp17`, `ForcedUsingFiles` for `Quire.Mirror`, `Quire.Mpl`, `Quire.MplModule`, and `EfiutlPort.cpp`, 1,066 lines).
- **How they coexist:** the `.csproj` has two targets. `RequirePinnedMsvcForMixedModeRelease` fails a Release build without `QuireMsvcInstallDir` (default `C:\BuildTools\VS18.6-msvc\`). `BuildMixedModeRelease` runs after Build, Release only: it calls the pinned MSBuild with `/t:Rebuild` on the vcxproj, sets `AssemblyOutDir` to the C# output directory, and deletes the PDB. In Release the C++ DLL overwrites the C# DLL. Debug stays C#. Consumers keep a normal `ProjectReference` to the `.csproj`.
- **Gate treatment:** `tools/validation/release_il.py` detects mixed mode when a project directory contains a `.vcxproj` (`builds_cppcli`, the `mixed` set near lines 892 and 1159), builds the candidate with the pinned MSBuild, and judges it with the mixed-mode rules (native bodies compared by machine code, compiler-support rows reported without failing). `lane_merge.py` takes the same path. `il_merge.native_projects` counts only projects with a `.vcxproj` and **no** same-named `.csproj`. A C# wrapper therefore does not trigger `native_gate.py`, and neither does Quire.Engine if it keeps a wrapper.
- **Rules that apply:** D19 (pinned MSVC 19.51.36246 from VS 2026 18.6.2, checked by the Rich header; the honest C++/CLI port). D20 (the iengine row is C++/CLI, target `Quire.Engine`). D32 (mcdepman, the `long`-to-`IsLong` precedent with a wrapper csproj). D34 (OleInterop, the same pattern). D27 (the build may read the Mathcad install). D10 (native projects are outside the IL gate). **D41 does not apply:** it covers only the three ICU projects. The pinned instance is present on this machine (`C:\BuildTools\VS18.6-msvc`, `cl` reports 19.51.36246).

## 4. Who depends on Quire.Engine

From the `.csproj` and `Generated/Mirror.props` files (`ProjectReference`):

- **Direct, C# project references:** `Quire.Calculation`, `Quire.Mceng` (csproj).
- **Via MirrorGen `Mirror.props`:** `Quire.Controls.Worksheet`, `Quire.Mccore12`, `Quire.Mcdepman`, `Quire.Mcfront12`.
- **Mixed-mode C++ projects that rebuild it:** `Quire.Mccore12`, `Quire.Mcdepman`, `Quire.Mceng`, `Quire.Mcfront12` run `dotnet build Quire.Engine.csproj --configuration Release` in an `Exec` and force `Quire.Engine.dll` in with `/FU`. They are C++ projects that compile against the managed `IEngine` surface.
- **Tests (csproj):** `Quire.Calculation.Tests`, `Quire.Differential.Tests`, `Quire.EquationEditor.Tests`, `Quire.Mirror.Tests`, `Quire.Engine.Tests`.
- **Assembly map `dependents`:** the same six projects (`Quire.Calculation`, `Quire.Controls.Worksheet`, `Quire.Mccore12`, `Quire.Mcdepman`, `Quire.Mceng`, `Quire.Mcfront12`).
- **Other `InternalsVisibleTo`:** `Quire.Mpl.Runtime` makes itself visible to `Quire.Engine` and `Quire.Engine.Tests`.

**What breaks if Quire.Engine becomes C++/CLI:**

1. **The interpreter disappears from Release.** `WorksheetEngine` and the `Internal/` folder would not be in the C++ DLL, so Release `Quire.Calculation` would have no engine to create. Any split must move the interpreter in the same change.
2. **`Factory` cannot be exact and run.** Mathcad's `Engine.Factory.NewFactory` and `CreateFactory` load `"mceng"` through `AppDomain.CreateInstanceAndUnwrap`, which is unsupported on .NET 10. Quire uses `new Factory().NewFactory()` in `src/Quire.Calculation/EngineBuilder.cs:44-46`. Any working `Factory` body is non-matching, so it needs a decision.
3. **`InternalsVisibleTo`.** `Quire.Calculation`, `Quire.EquationEditor.Tests` and `Quire.Calculation.Tests` reach into `Quire.Engine` internals (result keys and plot traces, according to the csproj comment). Those types would move with the interpreter, and the `InternalsVisibleTo` list would move too.
4. **Generated partials.** `Engine.IEngine.g.cs` declares `partial interface IEngine`. Once the C++ type exists, the generated partial must be removed in the same change, as MirrorGen would do.
5. **Source-level API.** C# consumers keep compiling if the namespace (`Quire.Engine`) and the `int` parameter types stay the same. The spike shows Roslyn emits the modifier for them.
6. **Parked Calculation members.** The handle members in `src/Quire.Calculation` that cite IsLong are expected to become matchable, because their call sites will take the modifier from the referenced metadata. This is the payoff, but it has to be verified by Release IL, not assumed. The number of IsLong parks differs by checkpoint: 8 `MirrorBlocked` lines in the current tree, and about 15 names across the checkpoints (for example `lane-calculation-controller-20261127.md`).

## 5. Spike: what the modifier does in C#

Scratch only, in the session scratchpad, not in the repo. The C++/CLI DLL was built with the pinned `cl` (`vcvars64` from `C:\BuildTools\VS18.6-msvc`) using `/clr:netcore /LD /EHa`, the .NET 10 reference pack and the x64 `ijwhost.lib`. The interface matched the iengine shape:

```cpp
public interface class IEng : IDisposable {
    long AddAfter(long h, String^ expr, int priority);
    int GetPriority(long h);
};
```

The C# consumer (`net10.0`) has a class `Impl : IEng` with `int` parameters and a call site that calls the interface.

Results:

- The C# call site compiles and runs. Its `callvirt` reads `int32 modopt(IsLong) IEng::AddAfter(int32 modopt(IsLong), string, int32)`, so Roslyn copies the referenced modifier into the call site. The return value carries it too.
- The C# class `Impl` implements the interface with `int`, and Roslyn emits an explicit `.override` bridge with the modifier. `new Impl()` is constructed, and a C++ caller reaches it through the interface and gets `3`. The CLR does not reject the mismatch.
- Output: `cpp impl via C# call site: 3`, `C# impl constructed`, `C# impl via C++ caller: 3`.

Not tested: delegates (`NodeCallback`), events, `modreq`, `.maxstack` and header shapes, and whether the Quire build reproduces these call sites exactly. Those need the spike to be repeated on the real project.

## 6. Options

### Option M: separate C++/CLI interface DLL

A small `MixedMode` project declares `IEngine`, `IEnginePriv` and the other interface, delegate and enum types. `Quire.Engine` (C#) references it.

- **Feasibility:** technically plausible (section 5).
- **Problems:** it breaks D20 (one Quire project per Mathcad assembly). The assembly map routes `iengine` to `Quire.Engine` (`Rules.ProjectFor`, `Rules.cs:254`), and MirrorGen would still emit the stubs into `Quire.Engine`. A registry change would be a tool change, which is the maintainer's to decide.
- **Gate:** the IEngine declarations would sit in a project that is not the one named for iengine. The 50 IEngine members would not be judged or credited under `Quire.Engine`, and the parks in Calculation would clear only if the gate pairs them across projects, which I did not verify.
- **Size:** roughly 1 day for the project and the declarations (`EngineContracts.h` in the held WIP is reusable), plus the maintainer's registry decision. Leaves a permanent two-DLL split.

### Option F: full conversion of Quire.Engine

`Quire.Engine.csproj` becomes a wrapper with `MixedMode/Quire.Engine.vcxproj`, following Efiutl and Engine.Utl. The C++ project declares every iengine type. The interpreter moves to a new C# project, `Quire.Engine.Interpreter`, which references `Quire.Engine` for the `IEngine` contract.

- **Existing work:** the held branch `feature/haiku-engine-cppcli` at commit `4ed966d59` (not on main) has the C++ declarations: `EngineContracts.h` (199 lines), `EngineRecords.h` (98), `EngineComponents.h` (65), `EngineMailbox.h` (144) and a 69-line vcxproj. Its checkpoint `docs/mirror/work/lane-engine-cppcli.md` records a release gate of 209 checked, 101 exact, 9 failures, 1 missing, 3 unfinished. That run was on an older main, so it must be repeated. The nine failures are the `Factory` members and the `EngMailbox` constructor and `PutMessage` shapes, `Entry` binding, the `NodeStatus`/`NodeType` "not found" result, and `ComponentHelpers` (not yet ported).
- **IEngine itself:** a C++/CLI interface has no bodies. Its 50 stubs become declarations, which is the part that matches Mathcad. Only the signatures have to be right, and the spike suggests they will be.
- **Interpreter home:** the C++ DLL cannot reference the C# interpreter, which references `Quire.Engine` back (a cycle). The held brief's option A loads `Quire.Engine.Interpreter` by name at run time. Option B (a netmodule through `/ADDMODULE`) is unverified and I do not recommend it without a spike.
- **Size:** scaffolding and wiring 1 to 2 days; finishing the nine failures and the `ComponentHelpers` port about 1 day; moving the interpreter and fixing `InternalsVisibleTo`, consumers and tests about 0.5 to 1 day. Build time is not measured; each Release build of the four C++ dependents would also rebuild the mixed DLL.
- **Risks:** a missed interpreter reference makes Release silently unusable at run time, so the move must be tested end to end. The `Factory` decision is required before landing. The four C++ dependents rebuild `Quire.Engine.csproj` in Release, so their Release IL also changes. Previously exact methods in Calculation that do not call IsLong members should not change, but the gate must confirm that.

## 7. Recommendation

1. Take **Option F**, not M. D20 is the rule that maps iengine to one project, and F is the only shape that lets the IEngine members be judged there.
2. Maintainer decisions before work starts: (a) the interpreter home (A: a C# project loaded by name, recommended); (b) the `Factory` treatment (park, or keep a non-matching working body that needs a gate exemption). Neither can be settled inside a per-member batch.
3. Land it as one change: add the vcxproj and wrapper, declare the iengine types in C++, delete from the `.g.cs` files only the stubs of members the C++ change implements (the rule in AGENTS.md), and move `Internal/` in the same change so Release keeps a working engine.
4. After landing, re-run Release IL on `Quire.Calculation` and on the four C++ dependents. Remove `MirrorBlocked` only where the gate shows an exact match.
5. Re-run the spike against the real project (delegates and events included) before the first landing, because the call-site result is the basis for the payoff.

## Release IL report

- `python tools/validation/release_il.py --base main --project Quire.Engine` (main `c86478d99`): `Release IL: PASS; 0 checked`. No member changed, so the default gate judges nothing. Skipped: 79 generated stubs, 656 product-only Quire members, 3 Mathcad members with no pair, 23 unchanged members that never matched. Report: `.mirror-cache/release-il-83a7245a208f/release-il.json`.

## Remaining mismatches

- Quire.Engine: 66 `=> throw` stubs and the IEngine handle members, all unmatched because the interface is C#. Nothing is exact for IEngine until the C++ project exists.
- Quire.Calculation: the IsLong handle parks named in section 4, item 6, unchanged by this scoping.

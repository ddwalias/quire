# Quire.Engine (iengine) C++/CLI conversion: step 1 checkpoint

- Owner: Orca worker task_9deee232c754 (session 9af876f0-fe68-4893-93bc-665af8fffd81), coordinator fdd6235e.
- Branch: `feature/haiku-engine-cppcli-2`, child worktree of `main` (cb60e0129). Scope: `docs/mirror/work/scope-engine-cppcli.md` (Option F).
- Project: `src/Quire.Engine/MixedMode/Quire.Engine.vcxproj` (pinned MSVC 19.51.36246, v145, NetCore, TargetName `Quire.Engine`),
  wrapped by `Quire.Engine.csproj` (net10.0, ProduceReferenceAssembly, UseIJWHost, `RequirePinnedMsvcForMixedModeRelease` and
  `BuildMixedModeRelease` as in Quire.Efiutl). The C# project keeps the Debug stand-in declarations of IEngine and Factory.
- Declarations are the held branch's `EngineContracts.h` shape, rebuilt on current main. Nothing was merged from `feature/haiku-engine-cppcli`.

## Members in C++/CLI (`MixedMode/`)

- `EngineContracts.h`: `NodeStatus`, `NodeType`, `NodeCallback` (`long` handles), `BooleanCallback`; interfaces `IEngine` (72 ordinary members,
  plus `IsBusy`/`IsUpToDate` properties and `OnBusy`/`OnUpToDate` events, in Mathcad's order and checked by name against
  `Engine.IEngine.members.tsv`), `IEngineUnstable`, `IMCEngine` (`HWND__*`), `IBuiltin`, `IEnginePriv`, `IFactory`, `IFactoryFactory`.
- `EngineRecords.h`: `Entry` (constructor is a placeholder), `RedefInfo` and `AlgoInfo` (fields and properties, exact).
- `EngineComponents.h`: `ComponentHelpers` (4 placeholders), `Factory` (constructor, `AppendPath`, `NewFactory`, `CreateFactory`: placeholders).
  `Factory.NewFactory` and `CreateFactory` load `mceng` through `AppDomain.CreateInstanceAndUnwrap`, which .NET 10 does not support (D43).
- `EngMailbox`: not declared in step 1. See "Parked: EngMailbox" below.

## C# side

- `Generated/Mirror/Engine.IEngine.g.cs`: the 50 `MirrorStub` members of IEngine are deleted. Their signatures are hand-written
  in `IEngine.cs` (the hand-written member replaces the stub, as regeneration would). Nothing else in `Generated/` changed.
- `IEngine.cs`: all 72 ordinary IEngine members are declared in C# (`int` handles), so Debug consumers keep compiling.

## Release IL report

- `release_il.py --base main --project Quire.Engine`: `Release IL: PASS; 170 checked; 95 exact; 8 unfinished; 0 failures; 1 missing`
  (`.mirror-cache/release-il-03276b9ba0a0/release-il.json`). Baseline on main: 0 exact.
- `release_il.py --base main --project Quire.Engine --project Quire.Calculation --project Quire.Mceng --project Quire.Mccore12
  --project Quire.Mcdepman --project Quire.Mcfront12 --project Quire.Controls.Worksheet`: `Release IL: PASS; 4377 checked;
  4283 exact; 141 unfinished; 0 failures` (`.mirror-cache/release-il-47de4a9e6b1d/release-il.json`). The four C++ dependents build in Release
  inside this run. Quire.Calculation's members that were exact before stay exact.

## Parked: EngMailbox (three measured shapes)

C++/CLI reserves `Dispose()` in a managed class, so an `IDisposable` implementation needs the destructor, which generates
`Dispose(bool)` and `Dispose()`. Mathcad's `Dispose(bool)` calls the private `~EngMailbox`, so the generated body cannot match a placeholder.

1. Destructor placeholder (`~EngMailbox` throws): gate FAIL. `EngMailbox::Dispose(bool)`: `calls differ at #0: Quire call MirrorStub.NotImplemented, Mathcad call ~EngMailbox`.
2. Explicit `IDisposable` implementation (`virtual void MailboxDispose() = System::IDisposable::Dispose`): does not compile, C3653 "cannot be used as a named override",
   then C3766 for the interface.
3. Class omitted from the C++ project (chosen): gate PASS. Its Mathcad members appear as "no Quire member pairs with this Mathcad member" (skipped).

Placeholders for the other EngMailbox members (constructor, `Stop`, `PutMessage`, `CheckMessages`, `WaitNotBusy`) were
measured under shape 1 and 2 only. Their bodies are not exact; they need the mailbox's `SafeMutex`/`SafeEvent` fields and the
Mathcad constructor to be written. The C# stand-in in `Generated/Mirror/Engine.EngMailbox.g.cs` stays for Debug.

## Open decision: consumer reference assembly

`ProduceReferenceAssembly=true` is kept as in Quire.Efiutl. With it, consumers compile against the C# reference assembly, not the C++ DLL,
so consumers' call sites would not carry `modopt(IsLong)`. Step 2 (the IsLong parks in Quire.Calculation) depends on the answer. It is measured in step 2,
not assumed here.

## Remaining mismatches

- EngMailbox (absent from the C++ DLL; see above).
- Placeholders in the DLL: `Entry` constructor, `ComponentHelpers` (4), `Factory` `AppendPath`, `NewFactory`, `CreateFactory` (and the `Factory` constructor
  placeholder, whether counted in the 8 unfinished or the 1 missing is not checked).
- IsLong parks in Quire.Calculation (`CalculationController.DispatchedEngineCallbackHandler.cs`: `ParentGlobalErrorResultsDictionary`, `SetResult`;
  `Mirrored/Calculation.CalculationController.cs`: `HandleCalculatableUpdated`, `HandleGetValueOfIdentifierBefore`, `HandleTreatCalculatableAsUpToDate`;
  `Mirrored/Calculation.EngineBuilder.cs`: `CreateEngine`). Step 2.

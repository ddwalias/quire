# Quire.Engine (iengine) C++/CLI: decision brief

- Owner: Orca worker task_894a36eb9afe (session 7fb7ac06-4803-4a36-8425-6b8969b9f68e), coordinator fdd6235e.
- Status: **held (option C).** The port is not landed and `main` keeps `Quire.Engine` as the C# project. Waiting for the
  user's decision on the interpreter home and Factory.
- Code: branch `feature/haiku-engine-cppcli`, commit `4ed966d59` (based on `main` cc33c7884). It stays in the local
  repository and has not been pushed to a remote. It holds the mixed-mode project, the wrapper target, the interface,
  record and mailbox ports, and an older checkpoint. Do not land it as it stands.

## What the port does

`src/Quire.Engine/MixedMode/Quire.Engine.vcxproj` (pinned MSVC 19.51.36246, v145, NetCore) is wrapped by
`Quire.Engine.csproj`. Its Release target rebuilds the vcxproj and passes Quire.Mirror, Quire.Engine.Utl and
Quire.Automationmgd as `/FU` inputs. Once that Release target is live, the C++ DLL replaces the whole `Quire.Engine` Release
output.

## Gate numbers measured on the port

`release_il.py --base main --project Quire.Engine --type ...` (interface, delegate, enum, record and mailbox types):

- `Release IL: FAIL; 209 checked; 101 exact; 9 failures; 1 missing; 3 unfinished`
- Baseline on `main` with `--all`: 786 checked, 0 exact, 3 missing, 761 failures.

The 9 failures:

1. `Factory` `.ctor`, `AppendPath`, `NewFactory`, `CreateFactory`: method removed (4). The class is not ported.
2. `EngMailbox` `.ctor`: calls differ at #0. Mathcad allocates `SafeMutex` before its base constructor call, and the port does not.
3. `EngMailbox` `PutMessage`: Release IL diff.
4. `Entry` `.ctor`: no Mathcad counterpart. The value struct is not yet bound with `[MirrorOf("Engine.Entry, iengine")]`.
5. `NodeStatus` and `NodeType`: "selected type not found" in the candidate. Not yet diagnosed.

Not yet ported: `ComponentHelpers` (4 members). It needs Quire.Mpl and Interop.Mathcad forced references.

## The two facts behind the decision

1. **Release switch drops the interpreter.** Quire's own engine is in `src/Quire.Engine/Internal/`:
   `WorksheetEngine`, `EngineFactory`, `Interpreter*`, `Builtins`, `Rl`, `Numerics`, `Ops`, `MatrixOps`, `Env`, `NodeResult`.
   The C# `Factory` class is also in that project. None of it is in the iengine mirror, so the C++ DLL would not contain it.
   `docs/mirror/mapping.md` says a home for this interpreter code must exist "before `iengine` becomes C++/CLI".
   Calculation reaches Engine internals through `InternalsVisibleTo`.
2. **Factory cannot be exact and run.** Mathcad's `Engine.Factory.NewFactory` and `CreateFactory` build
   `Engine.FactoryImp` with `AppDomain.CreateInstanceAndUnwrap("mceng", "Engine.FactoryImp")`. The literal `"mceng"` is
   part of the IL that must match. `AppDomain.CreateInstanceAndUnwrap` is not supported on .NET 10, and Quire has no
   `mceng` assembly. An exact body would therefore throw at run time.

## Options

### A. New C# support project for the interpreter, reached by name

- **What moves out:** all of `src/Quire.Engine/Internal/` and the `Factory` implementation go to a new support project,
  for example `src/Quire.Engine.Interpreter`. It references `Quire.Engine` for the `IEngine` contract. The project list in
  `mapping.md` gets one entry.
- **What Factory does:** the C++ `Factory.CreateFactory` loads `Quire.Engine.Internal.EngineFactory` by assembly-qualified
  name (`Type.GetType`, then `Activator`). There is no compile-time edge from `Quire.Engine` to the interpreter, so the
  cycle is avoided.
- **Release IL:** `Quire.Engine` Release holds only mirror members. The interpreter is a Quire-only assembly outside the
  changed-member gate. `--all` would count its types as Quire-only failures, which is already true for interpreter types
  today.
- **Costs:** new project and `Quire.slnx` entry; consumers (`Quire.Calculation`, its tests) must reference the interpreter
  project so it is deployed; `InternalsVisibleTo` moves to the new assembly; reflection hook.
- **Risks:** a missing interpreter DLL fails only at run time. The Factory body is still not Mathcad's, so it must be parked
  (see below), and parked members are not exact.

### B. Netmodule added with `/ADDMODULE`

- **What moves out:** nothing. The interpreter is compiled as a C# netmodule and linked into `Quire.Engine.dll` by the
  C++ linker. The assembly identity and Quire.Engine's public surface stay the same.
- **What Factory does:** the mirror rule still forbids the Factory body from calling the interpreter. The same reflection
  or name hook is needed, but it now targets a type in the same assembly.
- **Release IL:** the netmodule types add Quire-only rows to the candidate. The changed-member gate is unaffected, but
  `--all` gets noisier.
- **Costs:** unverified. We have not confirmed that a Roslyn netmodule referencing its own assembly links cleanly under
  C++/CLI `/ADDMODULE`, or what the gate's classification does with a mixed assembly that carries an IL module.
- **Risks:** a toolchain surprise after the mirror port is already tied to it, and it does not remove the Factory problem.
  I do not recommend it without a spike.

### C. Hold: keep `Quire.Engine` as C# on `main`

- **What moves out:** nothing.
- **Release IL:** iengine stays unmatched (the 66 stubs stay open). No gate change.
- **Costs:** no progress on iengine parity. `Quire.Calculation` and the other dependents are unaffected.
- **Risks:** the design question stays open. Other lanes that depend on `IEngine` keep C# stand-ins.

## Factory, under every option

The exact Factory body cannot run on .NET 10. The user must choose one of:

- **Park** the four Factory members (`MirrorStub` + `MirrorBlocked`, per `tools/worker-kit/park.py`). This is the
  documented route for something not matchable. The members stay unfinished, and the Release DLL throws on
  `NewFactory` until a working body exists.
- **Keep a working non-matching body** (reflection hook, option A). This is not Mathcad IL and is not exact. The
  changed-member gate would fail, so it needs an explicit exemption decision.

## Recommendation

1. Hold now (C), as instructed. Nothing lands on `main` for `iengine`.
2. When the user is available: choose A for the interpreter home. It is the documented shape, it keeps the C++ DLL free of
   interpreter code, and it has no unverified toolchain step. Do not do B without a spike.
3. Decide the Factory treatment with A: park it, with a note that it does not run until the `mceng` port exists.
4. Once the home exists, resume the port: fix the `EngMailbox` constructor order and `PutMessage` shape, bind `Entry`,
   diagnose the enum "not found" result, add `ComponentHelpers`, then re-run the Release gate on the whole project.

No `tools/` change is needed for option C or the brief.

# Lane: remove Quire-only types (owner ruling)

- Owner: remove-quire-only worker (task_01e8893961c3). Branch `feature/haiku-remove-quire-only` from `main`; checkpoint on `docs/lane-remove-quire-only-checkpoint`.
- Scope: the four removals in [audit-quire-only-types.md](audit-quire-only-types.md). Quire.Mirror stays.

## Landed

| Step | Commit on main | What was removed | Release IL gate |
|---|---|---|---|
| A | `d23fff9b3` | EquationEditor: the 40 Quire-authored types (`View/Boxes.cs`, `View/MathView.cs`, `View/VisualNodeBuilder.cs`, `Tree/MathExpr.cs`, `Tree/Parsing/LinearParser.cs`, `Tree/Transform/{MathNodeToLinearTransform,MathNodeToRlTransform,ResultFormatter,XmlMathTransform}.cs`), and the two test files that used only them. The generated `ah` stub for `IResultTreeFormatter.Format` is removed; MirrorGen `emit` on this tree changes nothing else (checked). | PASS: 25,836 checked, 25,836 exact, 0 failures; 12 projects (`gate-il-b69f9a318698`) |
| B | `1032cd5de` | Controls.Core: `ResultFormatOptions` (1 type). | PASS: 29,269 checked, 29,269 exact, 0 failures; 13 projects (`gate-il-d08c08ae28df`) |

## Not landed: step C (blocked)

Step C (Engine `Internal/`, `Quire.Mpl.Runtime`) was built and gated, and the gate failed. The attempt is kept on local branch `mirror/remove-quire-only-step-c-attempt` (commits `39acd8c2b`, `e05bc998e`, `6265e5ac9`), not on main.

- Gate: FAIL, `gate-il-a821bbaae45e`: 45,970 checked, 45,391 exact, 1 failure.
- The failure is `Engine.Factory.CreateFactory()->iengine Engine.IFactory` (token 0x060000c0). Its Quire body is `new Internal.EngineFactory()`, and its base verdict was "Release IL differs", so it was not exact.
- Any change to it fails the gate. A hand-written placeholder with `[MirrorStub]` and `[MirrorBlocked]` still failed. A generated stub in `Engine.Factory.g.cs` (what MirrorGen emits, checked byte-for-byte) failed too. Removing the member also fails. `tools/validation/test_release_il.py` pins these cases: `test_changed_body_must_match_even_when_it_was_unfinished` and the negative cases of `test_removing_a_never_exact_generated_stub_passes`.
- Step C removes the interpreter that `CreateFactory` returns, so C cannot land while the gate requires that method to match. No gate exemption was added.

Decision needed from the owner. Either keep `CreateFactory`'s interpreter body until the real engine is mirrored (so `Quire.Engine/Internal` and `Quire.Mpl.Runtime` stay), or change the gate rule for a non-exact member whose body is removed (a tool change, outside this lane). Parking the body in the owner-specified form cannot pass the gate as written.

What the attempt contained, if the owner approves a gate path: `Quire.Engine/Internal` (14 files, 23 types) deleted; `Quire.Mpl.Runtime` (`BuiltinUnits`, `AffineUnit`, `RuntimeThread`) deleted with its project, `Quire.slnx` entries, references and `assembly-map` entries; `Quire.EquationEditor.Tests` (now empty) deleted; `CalculusAndSolver`, `Evaluation`, `MatrixAndRange`, `EngineNode`, `Unit`, `McdValue` and `EngineTestBase` tests deleted; `EngineApiTests` reduced to the `AppendPath` test. Mpl tests drop `RuntimeThread.Ensure()` and the `Quire.Mpl.Internal` usings. Mpl.Tests passed 188/188 and Engine.Tests passed 1/1 on that code. Worksheets cannot calculate in that state: `Factory.NewFactory()` and `EngineBuilder` throw `NotImplemented` until the real engine is mirrored.

## Per-project counts (Quire-authored types, audit basis)

| Project | Before | After (main) | Note |
|---|---:|---:|---|
| `Quire.EquationEditor` | 40 | 0 | step A; project remains (generated and mirrored code) |
| `Quire.Controls.Core` | 1 | 0 | step B |
| `Quire.Engine` | 23 (`Internal/`) | 23 | step C blocked |
| `Quire.Mpl.Runtime` | 3 | 3 (project present) | step C blocked |
| `Quire.Mirror` | 11 | 11 | support project, unchanged |

## Build

- Full solution Release (`dotnet build Quire.slnx -c Release`): 6 errors, all pre-existing. Two CS0118 `Hashtable` errors in `tests/Quire.Differential.Tests` reproduce on a clean `main` checkout. Four CS0103 errors in `tools/Quire.Tools.MethodAudit/Artifact.cs` (reported under MemberGen) were not rebuilt on a clean checkout; this lane changes nothing under `tools/`.

## Remaining, and why

- Step C: see the decision above.
- `Quire.EquationEditor.Tests` still exists on main with its csproj only (no test files), because the two files it held were deleted in step A. Remove it with step C.
- The committed `Generated/` tree is not what MirrorGen `emit` produces on this checkout. In the step C attempt, `emit` rewrote about 5,000 generated files; those were reverted, and only the `Engine.Factory.g.cs` change was kept. That is a separate problem for the maintainer.

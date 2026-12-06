# Lane: remove Quire-only types (owner ruling)

- Owner: remove-quire-only worker (task_01e8893961c3). Branch `feature/haiku-remove-quire-only` from `main`; checkpoint on `docs/lane-remove-quire-only-checkpoint`.
- Scope: the four removals in [audit-quire-only-types.md](audit-quire-only-types.md). Quire.Mirror stays.

## Landed

| Step | Commit on main | What was removed | Release IL gate |
|---|---|---|---|
| A | `d23fff9b3` | EquationEditor: the 40 Quire-authored types (`View/Boxes.cs`, `View/MathView.cs`, `View/VisualNodeBuilder.cs`, `Tree/MathExpr.cs`, `Tree/Parsing/LinearParser.cs`, `Tree/Transform/{MathNodeToLinearTransform,MathNodeToRlTransform,ResultFormatter,XmlMathTransform}.cs`), and the two test files that used only them. The generated `ah` stub for `IResultTreeFormatter.Format` is removed; MirrorGen `emit` on this tree changes nothing else (checked). | PASS: 25,836 checked, 25,836 exact, 0 failures; 12 projects (`gate-il-b69f9a318698`) |
| B | `1032cd5de` | Controls.Core: `ResultFormatOptions` (1 type). | PASS: 29,269 checked, 29,269 exact, 0 failures; 13 projects (`gate-il-d08c08ae28df`) |

## Landed: step C

- Commits on main: `4cd901f12` (Engine `Internal/` and `Quire.Mpl.Runtime` removed, with their project, `Quire.slnx` entries and references, `Quire.EquationEditor.Tests` removed, and the interpreter-only tests deleted) and `5b111adb4` (`assembly-map.json` restored to main's text).
- `Engine.Factory.CreateFactory` is an unmarked hand-written placeholder (`=> throw global::Quire.Mirror.MirrorStub.NotImplemented()`) in `Factory.cs`. Under the gate change in `51697a586` (a never-exact body may become a paired, declaration-matching generated stub), the gate treats this as unchanged. Worksheets cannot calculate until the real engine is mirrored: `EngineBuilder` and `Factory.NewFactory()` throw.
- Release IL gate PASS (`gate-il-5ef80c415dc9`): 45,982 checked, 0 failures, 122 projects. The verdict change on `CreateFactory` is "Release IL differs" to "generated stub".
- Tests: `Quire.Mpl.Tests` 188/188 and `Quire.Engine.Tests` 1/1 passed before the final gate. Mpl tests lost `RuntimeThread.Ensure()` and the `Quire.Mpl.Internal` usings.
- `docs/mirror/assembly-map.json` still lists `Quire.Mpl.Runtime` as a support entry. Editing it runs all 26 native projects, and their temp base build cannot find the NASM toolchain (`.mirror-cache/toolchain/nasm-3.02` is not in the temp checkout). Removing that entry needs the native-gate toolchain fixed first.
- The local branch `mirror/remove-quire-only-step-c-attempt` is obsolete: its commits were replaced by the landed ones.

## Per-project counts (Quire-authored types, audit basis)

| Project | Before | After (main) | Note |
|---|---:|---:|---|
| `Quire.EquationEditor` | 40 | 0 | step A; project remains (generated and mirrored code) |
| `Quire.Controls.Core` | 1 | 0 | step B |
| `Quire.Engine` | 23 (`Internal/`) | 0 | step C |
| `Quire.Mpl.Runtime` | 3 | 0 (project removed) | step C |
| `Quire.Mirror` | 11 | 11 | support project, unchanged |

## Build

- Full solution Release (`dotnet build Quire.slnx -c Release`): 6 errors, all pre-existing. Two CS0118 `Hashtable` errors in `tests/Quire.Differential.Tests` reproduce on a clean `main` checkout. Four CS0103 errors in `tools/Quire.Tools.MethodAudit/Artifact.cs` (reported under MemberGen) were not rebuilt on a clean checkout; this lane changes nothing under `tools/`.

## Remaining, and why

- The committed `Generated/` tree is not what MirrorGen `emit` produces on this checkout. In the step C attempt, `emit` rewrote about 5,000 generated files; those were reverted, and only the `Engine.Factory.g.cs` change was kept. That is a separate problem for the maintainer.

# Quire.EquationEditor EquationModel (haiku) checkpoint

- Owner: EquationModel worker (haiku), orca dispatch task_3eb67bfa2bee.
- Branch: `feature/haiku-eqmodel`, rebased on `origin/main` 68688640a.
- Scope: `Ptc.EquationEditor.Equation.EquationModel` and its nested closures and `b_` in Quire.EquationEditor. Release IL only.

## Landed on main

- `054e1b257` GetRlIndexForNumericResult, ToggleUnitIdLabel (exact)
- `d353b016e` SetRedefinitionWarnings, its lambda helper `a(EngineRedefInfo)`, the `a_` identifier-label helper (exact)
- `33acdf4ea` `a(IDictionary<ResolvedId,string[]>)` (exact)
- `7df7f8c1e` constructors `EquationModel(r)` and the five-argument constructor (exact; `SkipLocalsInit` on the five-argument one)
- `5d5557066` compiler tuple-warning lambda `a(ValueTuple<RedefinitionWarning,MathNode>)` (exact)
- `427c87474` copy constructor `EquationModel(EquationModel)` (exact)

Release IL gate on the last land: PASS, 3206 checked, 0 failures.

## Parked, with the reason recorded in the code

Each reason is the `MirrorBlocked` text (or the notes below) and each stub stays as generated.

Main class (`Mirrored/EquationEditor.Equation.EquationModel.Members.cs`):

- `Find(...)` (not yet in the file; generated stub kept). Mathcad short-circuits `!wholeWordOnly || flag2` with `brfalse`/`brtrue` and materializes the `?:` result into a bool local. Roslyn emits `or` for any side-effect-free right operand; six source shapes tested. Start of the method already matches (closure lambda, local slots, `?.Count` call shape). Work-in-progress is in the scratchpad, not in the repo.
- `EvaluationRoot` (line 67): Mathcad materializes `(A||B)&&C` as a bool before branching.
- `a(string, bool)` (481): Mathcad calls `e::a()` with callvirt on a newobj receiver.
- `aa()` (553): Mathcad reads `GetFirstScopedNode` through accessor `q()` and closure field `f.b`; accessor naming not mirrored yet.
- `e(string)` (557): closure class `f` static lambda field binding (`f::c`) not mirrored yet.
- `a(int, IResultNode)` (786): Mathcad branch layout around the `IsExpressionValueModified` test differs from Roslyn.
- `a(XmlDocument, XmlNamespaceManager)` (809): branch polarity of the imaginary-symbol null test differs from Roslyn.
- `b(MathNode)` (825): Mathcad `Children` accessor sequence differs (IMathNodeList count call shape).
- `CanToggleVisibleLhsOfDefinition()` (1046) and `y()` (1050): Mathcad calls the private `IsSimpleComboBoxDefinition` getter as method `x`, which collides with the `ErrorNode` field `x`.
- `CanInsertInputControl` (1128): switch over the nullable control type compiles to a different temp/branch layout.
- `ToggleIdLabel()` (1631): Mathcad evaluates the enum array element before the identifier-label property test.
- `m()` (1649): Mathcad reads the ClipBoard property through accessor `o`, which collides with field `o`.
- `OnCanTraverseForward` (1747): Mathcad materializes `IsReadonly && index == last` as a bool before branching.
- `ResultNumberFormat` / `ResultMatrixFormat` setters (`Mirrored/...EquationModel.cs` 607, 615): IL keeps `ab`/`ac` on the eval stack across two delegate creations (dup, ldftn b, ldftn a) with no closure local; Roslyn cannot emit that shape.

Nested closures:

- `l_.b()` (1901), `l_.a()` (1922), `ai_.a(string, object)` (1934): Mathcad calls non-virtual `EquationModel` members with `call` on the closure's model field; Roslyn emits `callvirt` for every non-virtual call on a field receiver (confirmed by a scratch build). See the callvirt finding noted by the coordinator.
- `m_.b()` and `m_.a()` (base `Equation/EquationModel.cs` 496, 500): Mathcad calls the private setter `a(Visibility)` with `call`; a property set on a field receiver is emitted as `callvirt set_VisibleLhsOfDefinition`.
- `a_.a(string, MathNode)` (`Mirrored/...EquationModel.cs` 905): explicit closure field access differs (Quire `stfld` on `a+e::a`, Mathcad `ldfld` on `a+d::a`) at normalized instruction 19.
- `a_.a(MathNode, bool)` (915): local slot differs (Quire `stloc.s 4`, Mathcad `stloc.1`) at normalized instruction 8.
- `e_` constructor (1132): IL stores `f` before the base constructor call; C# field initializers and assignments run after the base call.
- Nested member `a()` at `Mirrored/...EquationModel.cs` 1252: Roslyn emits `callvirt` for `AllowExpressionsOnly`; Mathcad requires `call`.
- `aj_` enumerator (1310, 1315): Roslyn emits interface `callvirt GetEnumerator`; Mathcad requires a concrete call to `aj::f`. `MoveNext` branch targets differ from the idiomatic state-machine branches at normalized instruction 10.

`b_` (abstract navigator base, `Members.cs` 2096–2511):

- `b(Direction)` (2096): branch polarity of the matrix null test differs from Roslyn.
- `a(FormattedString, IdLabels?)` (2100): pattern-match temp layout for the identifier-label test differs from Roslyn.
- `bf()` (2208): branch layout for the nested ternary in the neighbour lookup differs from Roslyn.
- `bg(Direction)` (2348), `a4()` (2396), `a(MathNode, int, params int[])` (2494): branch layout of the matrix-versus-scriptable-control ternary differs from Roslyn.
- `ad()` (2498): Mathcad reads the private `PreserveExistingScalingWhenFormattingResults` auto-property through a renamed accessor method.
- `as(IdLabels)` (2511): pattern-match temp and branch layout for the identifier-label test differ from Roslyn.
- The `b_` abstract declarations (`EquationModel.g.cs`, `e`, `f`, `g`, `t`, `k`, `q`, `ae`, `af`, `ag`, `r`, `s`, `am`, `an`, `ao`, `al`, `j`, `u`, `v`, `w`, `ar`) have no IL body, so there is nothing to compare; they stay as generated declarations.

## Remaining mismatches

- None among landed members. The parked list above is the full open set for this assignment.
- Not checked against Mathcad in this batch: the field and name-only stubs in the generated file (`MirrorName` items), which have no method body.

## Stopped here

The coordinator agreed the parks are correct and asked for this checkpoint. No further members are in progress.

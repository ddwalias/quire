# Quire.EquationEditor lane checkpoint (haiku, batch B)

- Owner: EquationEditor worker (Claude, Haiku 5.5), Orca task task_dd6970ae8bf3.
- Branch: `feature/haiku-eqed-20261203` (worktree `haiku-eqed-20261203`, created from `main`).
- Scope: `Quire.EquationEditor` managed stubs (gate list "generated stub, not implemented": 444 methods at baseline).
- Baseline gate on `main`: `release_il.py --base main --project Quire.EquationEditor` PASS, 3380 checked.

## Current run

Landed (Release IL exact, gate PASS, 3390 checked):
- `SpecTableCalculatableWrapper.HideFromCalculationContext` getter and setter. The stored bool
  (`bool changed = h != closure.b__`) gives Mathcad's `ceq; ldc.i4.0; ceq; brfalse`. The closure object
  is created before the comparison, as Mathcad does. Its methods `b_.b()` and `b_.a()` stay blocked: they call the owner's
  `a(string)` through a field receiver, which C# compiles to `callvirt`, while Mathcad uses `call`.
- `MathNodeSettings.AutoLabelIds` getter and setter. Mathcad's `Properties.Settings.Default` getter is the obfuscated
  `Settings.b()`, and `Settings.a()`/`a(bool)` are the property accessors. The hand-written partial of `Settings` now
  holds those members (`b()`, `a()`, `a(bool)`), with the field renamed `a_` (`MirrorName("a")`). `Default` and
  `AutoLabelIds` still exist and forward to them. The `MathNodeSettings` stub was deleted from the `.g.cs`.

## Batch 2 (gate PASS on rebased main, 3401 checked)

- `a4` (linear-tree helpers): `e(ref node)` (`node = null`), `c(ref node)` (`node = node.Next`), and
  `a(ref node)` (`DebugTools.FailAssertion(...)`, then `node = null`). Stubs removed from `Generated/`.
- `MathNodeToRlTransformer`: `LabelForNoLabel` now forwards to the protected method `a()` (Mathcad's getter name),
  which has the original `Count > 0 ? Peek() : Empty` shape; instance `GetLabelRLSuffix(MathNode)` calls
  `GetLabelRLSuffix(node, a())`.
- `VisualOperatorDescriptorTable`: constructor, `InitializeComponent` (the `/Quire.EquationEditor;component/...xaml` URI
  is normalized by MethodAudit, so it matches) and `Connect` (sets the `_contentLoaded` flag, as the original does).
  Caveat: Quire ships no `visualoperatordescriptortable.xaml`, so constructing the type fails at runtime; the stub failed
  the same way, and nothing in Quire constructs `EquationEditor.VisualOperatorDescriptorTable`.

## Batch 3 (gate PASS, 3401 checked; both members stub -> exact)

- `XmlNodeToMathNodeTransform.g(string)`: `var regex = new Regex(...); return regex.Match(text).Success;`
  (the local is removed by Roslyn, giving `newobj; callvirt Match`).
- `EquationModel.EvaluationRoot` getter: `bool isDefinition = A || B;` (materialized bool, as Mathcad does), with
  `[SkipLocalsInit]` on the getter, because Mathcad's method has no `.locals init`.

## Status and remaining work (end of this run)

- Landed on main: batches 1-3 (9 Settings/MathNodeSettings/wrapper/a4/label/regex/EvaluationRoot members plus the
  VisualOperatorDescriptorTable members). Last gate on this branch: PASS, 3401 checked, 0 failures.
- Still open: about 430 generated-stub methods of Quire.EquationEditor (gate list at baseline: 444). Not yet attempted:
  `DefaultDescriptorTable.f()` (20 KB IL), `StringToComboBoxMathTransformer` regex builders `bm`/`a`/`bn` (interpolated
  pattern, `ValueTuple` out), `NavigatorSegment.a`, `EquationModel.OnCanTraverseForward` (uses a `dup` receiver shape),
  the `TypeoverState` and `SpecTableColumn` iterators, and most `Native.PtcEquationEditor` obfuscated types.
- Parks that the materialized-bool and named-local tricks may reproduce (not yet tried): the "materializes ... as a bool
  before branching" group (`EquationModel.OnCanTraverseForward`, `FormatUnitMonomial`, `NavigatorSegment` ceq join, `ak.l`).

## Re-verified parks (this run)

- `XmlNodeToMathNodeTransform.g(string)`: the park said Roslyn emits `call` on a `new Regex(...)` receiver. Wrong.
  A named local (`var regex = new Regex(...); return regex.Match(text).Success;`) is emitted as `newobj; callvirt Match`
  with the temp removed, which is Mathcad's shape. Verified by the gate in batch 3.


- `EquationPresenter.a(ScopeStateChangeEventArgs)` and `b()`: they call `c::c(...)` on the global interface `c`. CS0542
  forbids a member named `c` in interface `c`, and MirrorName was field-only at this checkpoint, so the method could not be declared; this was the blocker then.
- `IdentifierNodeInfo+a` and `MathNodeDescriptorTable+a` (and `LimitSideNodeInfo+a`, `TransformMathNodeToComboBoxValues+a`):
  the closure methods are named `a` inside class `a`. The generated closure class name is `a` (MirrorGen), so CS0542 applies.
  Real blocker unless MirrorGen names the class `a_`.
- `LinearSegment` constructors: Roslyn always emits the base `Object::.ctor` call before field stores; Mathcad stores first.
- `DefaultDescriptorTable.f()`: 20 KB of IL and the `.cs` decompile is empty (ILSpy failed); not attempted yet.

## Call/callvirt finding (verified with a scratch Release build)

- A method called on a `new` expression directly (`new Owner().a()`, `new Regex(..).Match(..)`) is emitted as `call`.
  Assigning the new object to a local used once (`var o = new Owner(); o.a()`) is emitted as `callvirt`, and the local is removed.
- Roslyn emits `callvirt` for an instance call on any reference receiver that is not `this`, including a private
  non-virtual method on a field or a `new` object.
- A lambda that captures `this` emits `call` through the captured `<>4__this` field, but only inside a compiler
  display class. A hand-written closure class that calls the owner's non-virtual method through a field gets `callvirt`.

## Earlier notes (prior lane, from before this run; re-verify each claim)

- Owner: EquationEditor worker (Claude, Haiku 5.5), Orca task task_dd6970ae8bf3.
- Branch: `feature/haiku-eqed-20261203` (worktree `haiku-eqed-20261203`, created from `main`).
- Assembly: `Quire.EquationEditor` (managed members, `src/Quire.EquationEditor`). Release IL only.
- Baseline (before this lane): `release_il.py --base main --project Quire.EquationEditor`
  PASS, 3218 checked, 0 failures; 587 generated stubs, 644 product-only, 53 unpaired, 23 unchanged-never-matched.
- Latest gate on this branch (`--project Quire.EquationEditor`, scratch run r8 before the rename commit): FAIL only on
  `IdentifierNodeInfo.set_IdLabel` (parked below); 3238 checked. Every other changed member in r8 was exact.

## Landed in this lane (Release IL exact)

- `RedefinitionWarning.CreateMathNodeWarning` and its six private setters `a(EngineRedefInfo)`, `c(string)`,
  `b(IdLabels?)`, `c(EngineDefType)`, `b(string)`, `a(bool)`. The field `c` became `c_` with `MirrorName("c")`
  (the setter `c(...)` clashes with the field name in C#). The old park ("object initializer cannot call private
  setters") was wrong: a builder chain of setter calls on a local gives the same IL.
- `MathNodeToVisualNodeMap.Regenerate`, and the property setters as the private methods `a(MathNode)` and
  `a(IVisualMathNode)` that Mathcad calls (`RootModelNode`/`RootVisualNode` are now get-only properties).
- `ComboBoxMathCreator.CreateUnitMath`. The `??`/`?.` chain keeps the value on the stack; Roslyn
  produces the same IL with a named local, so the old "stack value" park was wrong.
- `ComboBoxInputControlData` explicit `IComboBoxInputControlDataAdapter.Units` (cache field `h_`, lambda `g`).
- `MatrixNodeInfo`: explicit `INodeInfo.IsEquivalentTo` now carries the body (the helper `a(INodeInfo)` is gone);
  explicit `ICloneable.Clone` bridge.
- `LinearSegment.IsInSegment` and the private `b()` (Mathcad's HasNodes accessor). The constant `b` became
  `b_` with `MirrorName("b")` (same clash as above).
- `MathNodeToStringTransformer`: `a(MathNode, ComboBoxCellDataType?)` (switch expression),
  `a(MathNode, ComboBoxCellDataType?, bool, bool)` (case-section locals declared up front, and the MULTIPLICATION
  temp in a nested block, so Roslyn assigns the same slots), and `a(MathNode)` (tuple local without `= default`).

Stubs removed from `Generated/` in the same commits: `ComboBoxMathCreator.CreateUnitMath`, `MatrixNodeInfo`
`ICloneable.Clone`, `LinearSegment` const `b`.

- `SExpressionToMathNodeTransform.b(ParsedSExpression)` (identifier build via `ParsedSExpressionToInlineTransform`);
  a named transform local gives the `callvirt` that Mathcad emits.
- `RootMathNode()` parameterless constructor: `this(r.a_.c())` (Mathcad loads the static `r.a` and calls `r::c()`).
- `NavigatorState.ToString`: `string.Format` with five arguments (the params-span overload matches Mathcad's IL).
- `SExpressionToRlTransform+a_` closure (cached `Func<string,bool>` predicate and its static instance); the `a(MathNode)` call site uses `a_.b ?? (a_.b = a_.a__.a)`.
- `InputControlNodeCreator.CreateInputField`: `r.d(r.a_, new InputScriptableWithInputNodeInfo(data), childrenNodes)`.
- `MathNodeToStringTransformer` locals renamed to descriptive names (style lint); IL unchanged.

## Parked (re-verified in scratch builds, not in the repo)

- `ComboBoxInputControlDataToSExpressionTransform.Transform(IInputControlDataCalculatedValue)`: the body matches the
  Mathcad decompile, but Mathcad's Release IL has an extra local of the parameter's type at slot 30 (a Roslyn temp for an
  `is` pattern input) that shifts every later local slot by one. Nineteen gate rounds (Mathcad order, Size local,
  valueList local, empty button branch) did not reproduce it. Left as a generated stub.

- `MathNodeSettings.AutoLabelIds` (get/set): Mathcad's `Properties.Settings.Default` getter is the obfuscated method `b()`
  (its property is still named `Default`). C# names the getter `get_Default`, and the gate compares call names, so the
  forwarding getter and setter cannot match without changing the public `Settings.Default` shape.

- Closure methods named `a` inside a closure class `a` (`TransformMathNodeToComboBoxValues+a.a`, `IdentifierNodeInfo+a.a`,
  `MathNodeDescriptorTable+a.a` used by `GetFunctionOperatorDescriptor`):
  C# rejects the name (CS0542). At that checkpoint, `MirrorName` was field-only (`src/Quire.Mirror/MirrorAttributes.cs`), so the ldftn
  name cannot be mapped to `a`. Blocked by tooling, not by the code shape.

- `IdentifierNodeInfo.set_IdLabel`: Mathcad's undo delegate is the closure method `IdentifierNodeInfo/a::a()`, and
  the redo is `a::b()`. Quire's closure class is `a` (type-map pins `IdentifierNodeInfo+a`), and C# rejects a method
  named `a` inside a class named `a` (CS0542), so the undo method can only be `a__`. The ldftn name then differs
  (gate: "calls differ at #3"). The setter was reverted to the generated stub; the closure is otherwise correct.

- `LinearSegment` constructors (both): Mathcad stores `new s[2]` into the field before calling
  `Object::.ctor`; C# always emits the base constructor call first.
- `MathNodeToStringTransformer.a(MathNode, out bool)`: the decompiled source gives a different branch layout.
  Nested, guard and combined forms were tried; Mathcad has one shared `ldnull; ret` site and a DevAssert
  bool condition that none of them reproduced.
- `IResultTreeFormatter` members (6 + properties): Mathcad declares them `public abstract`; Quire needs
  `internal` access because the parameters are internal `Native.PtcEquationEditor` classes, and C# cannot
  declare a public interface member with an internal parameter type.

## Not yet attempted (open)

- `MathNode.get_TreeList` and the iterator state machines (`MathNode+g_/h_/i_`, `TypeoverState+d_`,
  `MathNodeToRlTransformer+l_`, `SpecTableColumn+e_`), which need the Roslyn iterator layout.
- `DefaultDescriptorTable` (f, e, b, a(string[]) and closure `c_`), `MathNodeToRlTransformer`, `EquationModel`,
  `SpecTableColumn`, `SpecTableModel`, `XmlNodeToMathNodeTransform`, `NavigatorState.ToString`, `RootMathNode..ctor`, and the obfuscated `Native.PtcEquationEditor.*` types (400 stub members at lane start).

## Harness

Shape experiments use a scratch console project outside the repo (`scratchpad/exp`), compiled in Release and
compared against the Mathcad IL with a normalizer (opcodes, call names, branch targets; local slots kept).
That turned up that Roslyn in Release drops a named local that is assigned once and read later, and that
hoisting case-section locals keeps slot numbers identical to the original.

## Checkpoint update (later batches)

Landed on main: `Native.PtcEquationEditor` `al` (9 members, incl. Equals, GetHashCode and both constructors),
`k` (`b(IEquationModel)`, `a()`), `ac` (indexer via field `b_`, private `b(int,int)`), `am` (constructor, `a()`, `b()`),
`af` (private attribute get/set helpers), `a3` (static instance, `a(MathNode)` and `a(MathNode, IEnumerable<int>)`),
`av` (constructor, static `a(IList<MathNode>)`, static combine `a(av, av)` with a named bool local), and `a5`
(five accessors and the static instance). Last project-wide gate: PASS, no failures.

Gate note: `release_il.py --type` compares every stub inside the selected type and reports them as failures.
For a type that still has stubs, run the project-wide gate (`--project Quire.EquationEditor` without `--type`), as lane_merge does.

Parked in this update (each re-checked in the Mathcad IL):
- `DotfuscatorAttribute`: the constructor starts with `ldarg.0; dup` before the base call (Dotfuscator-rewritten IL),
  and the getters' `.maxstack` differs from Quire's (1 vs 8). Reverted to stubs.
- `InfixMonomialToSExpressionTransform.b(string)`: MirrorBlocked (obfuscated array data).
- `MathNodeDescriptorTable.GetFunctionOperatorDescriptor`: closure class `a` with method `a` (CS0542 group).
- `at.c/d/e` handlers: already MirrorBlocked with the Mathcad branch-shape reasons.
- `a5.b(r)` factory: MirrorBlocked-equivalent, left as stub; `a5.f()` depends on the excluded `aw` cluster.
- `an` depends on `aw` methods (excluded cluster), left open.

Still open (unblocked, large): `bp`, `bg`, `bl`, `a0`, `bo`, `bj`, `bh`, `m`, `j`, `n`, `a2`, `g`, `ap`,
`PersistentDataObjects.MathTransformer` getters (try/catch with exception-type switch), `NavigatorSegment.a`,
`XmlNodeToMathNodeTransform.g`, the `bq()` navigator overrides (`a8`, `a9`, `ba`–`be`, `bi`, `bk`, `bn`, `br`), and
the iterator and closure groups listed above.

## Batch 4 (DefaultDescriptorTable)

Owner: haiku-b (`feature/haiku-eqed-20261203`). Members: `DefaultDescriptorTable.b()` (collection initializer of the
17 `IdLabels.System` entries, `[SkipLocalsInit]`) and `DefaultDescriptorTable.a(params string[])` (object-initializer
closure `c_`). Release IL: PASS, 3404 checked; project stubs 428 -> 426.

Remaining in this file: `e()` (in progress), `f()` (20 KB IL), `c_.a()` (keeps its MirrorBlocked park).

## Batch 5 (DefaultDescriptorTable.e)

`DefaultDescriptorTable.e()` is implemented as `[MirrorVerified("Release IL")]`: a `MathNodeDescriptorPiggyback`
("ScriptableControl", "MATRIX") with the setters in Mathcad order, the two `SetPrimalChildTypeoverExtendDirections`
calls, and the static `az` delegate cache. Release IL: PASS, 3406 checked.

Shape note: `mathNodeDescriptor.az = b_.c ??= r.c;` fails the gate. Roslyn caches the static method group in `<>O`,
where Mathcad stores it in the `b::c` holder. `b_.c ??= new(r.c);` (target-typed `new`) matches exactly.

Open: `f()` is 20 KB of IL with 90 descriptor registrations (one named local per descriptor, Panacea/Rule/Nullable
arguments). The gate reports one mismatch per method, so it needs many iterations. Not attempted in this batch.
Remaining stubs: `f()`, `c_.a()` (MirrorBlocked), and the other lanes listed above.

## Batch 6 (StringToComboBoxMathTransformer regex builders)

`bm`, `a` and `bn` are implemented as `[MirrorVerified("Release IL")]`. The earlier park ("callvirt on a new
expression") was wrong: a named local `Regex regex` gives `callvirt Regex::Match`, as in batch 1. The pattern
holes use `$"..."` (DefaultInterpolatedStringHandler), and each `out` tuple is set first to the literal
`(false, ...)`. `a` needs the virtual getter `bl()`, so `SignExpr` became `protected virtual string bl()`
(overridden in `StringToComboBoxMathTransformerForConvertor`), because a Quire property getter is `get_SignExpr`
and cannot pair with Mathcad's `bl`. Release IL: PASS, 3415 checked.

Iterator groups (`MathNode+g_/h_/i_`, `TypeoverState+d_`, `MathNodeToRlTransformer+l_`, `SpecTableColumn+e_`) stay
parked: state-machine classes cannot carry MirrorOf (see the batch 1-3 notes). That evidence is from the earlier
batches, not re-run here.

Open: `DefaultDescriptorTable.f()` (90 registrations, 20 KB IL), then the non-navigator Native types.

## Batch 7 (Native.PtcEquationEditor.ah.FormatUnitMonomial)

`ah.FormatUnitMonomial` is implemented as `[MirrorVerified("Release IL")]`. The earlier park ("clt before branching")
is fixed by a single-use `bool isNegative` local, which Roslyn compiles to `clt; brfalse`. The final
`numerator = numerator ?? c_.b("1")` must be the plain `??` assignment, since `??=` compiles without the `dup`
that Mathcad uses. Release IL: PASS, 3422 checked.

## Batch 8 (survey of remaining non-navigator stubs; no code change)

Re-read the remaining small stubs. Their MirrorBlocked reasons still hold: `MathNodeToSExpressionTransform` (d, c, a;
string.Format with InlineArray and `<PrivateImplementationDetails>` accessors), `MathNodeToStringTransformer.a`
(early-exit layout), `MathNodeToXmlTransform.TransformInlineDivision` (null-coalescing throw leaves no pop),
`ComboBoxControlNodeInfo.a`/`InputControlNodeInfo.a` (callvirt on a field receiver), `ParsedSExpressionToComboBoxInputControlData`
(two overloads; one with a nested `b` class name collision), `NavigatorSegment.a` (navigator, out of scope), and
`MathNode`/`EquationModel`/`at` closure and iterator parks. These are unchanged.

Open for a later batch:
- `MathNodeToRlTransformer` string.Format members (`b`, `e`, `g`, `h`, `n`, `o`, `r`, `v`, `w`, `EscapeIdentifier`, plus
  closures `p`, `a`). Mathcad calls `string.Format(string, ReadOnlySpan<object>)` over `InlineArray4<object>` with
  `bs::a`/`bs::b` accessors. The project targets net10.0-windows with LangVersion latest. The first test must match
  the overload exactly: Mathcad's `b` is `instance string b(MathNode, string)`, while the Quire stub is `b(MathNode)`.
- `DefaultDescriptorTable.f()` (90 registrations, 20 KB IL).

## Batch 9 (MathNodeToRlTransformer string.Format members)

Verified (Release IL PASS, 3427 checked): `h`, `e` (matrix StringBuilder loop, `foreach` over the swapped children;
the explicit `int rows = 1` in `h` and two separate `FullSize` reads in `e`), `v` and `w` (sigma/range product and
sum branches with `a(node, format, null)`; the explicit `null` keeps the three-argument overload).

Parked in this batch:
- `r`: Mathcad keeps the `LimitSideNodeInfo` receiver on the stack across the `string.Empty` initializer of the label
  local (cast, ldsfld, stloc, get_Value). A C# switch initializes the label first, so the first instruction differs.
- `n`, `o`, `b`: read static string fields `d`, `b`, and others from Mathcad's `.cctor` (669 bytes: literal strings and
  the `t`/`u`/`v` dictionaries). Quire has no static constructor for this class, so those fields are unset. Mirroring
  `.cctor` is the prerequisite.
- `g`: keeps the existing park (constant nil hole folded into the literal).

Still open: `g` (414 bytes), the `.cctor` prerequisite, `DefaultDescriptorTable.f()`.

## Batch 10 (MathNodeToRlTransformer.g; parks re-checked)

Verified: `MathNodeToRlTransformer.g` (`DebugTools.DevAssert` guard, `nil` hole kept as a formatted hole, and the
placeholder branch written as `if (!node[0].IsPlaceholder) return four-hole; return three-hole;` to match Mathcad's
`brtrue`). Release IL: PASS, 3432 checked.

Re-checked parks:
- `EscapeIdentifier`: Mathcad concatenates four object operands through `String.Concat(ReadOnlySpan<object>)` over an
  InlineArray4. Roslyn lowers the same operands to `Concat(object, object, object, object)`.
- `p` (closure `j.a()` callvirt parks): blocked by the closure's callvirt-on-field-receiver park.
- `n`, `o`, `b`: blocked on the class static constructor (see batch 9).

Re-checked, now parked with a more specific reason: `MathNodeToSExpressionTransform.a(MathNode, string)`. Mathcad
pushes the `(@LABEL {0} {1}{2})` literal before it computes and stores the label and the algorithm. The natural form
computes the label first, so the first instruction differs (gate: first difference at #18).

## Batch 11 (MathNodeToSExpressionTransform.d and c)

Verified (Release IL PASS, 3434 checked): `d` and `c`. Both use `string.Format` with five or six arguments over the
`bs` accessors. The old park ("loads its element accessors from the obfuscated PrivateImplementationDetails container")
does not hold: the gate pairs the container, as it did for the batch 9 matrix members. Named locals keep the Mathcad slots:
the `TableSize` read twice stays a local, and the foreach temporaries follow the named locals. In `c`, the foreach runs
before the value lookup, which matches the IL order.

## Batch 12 (EquationModel survey; parks re-checked, no code change)

- `EquationModel.OnCanTraverseForward(ref bool)` (74 bytes): Mathcad reads `CurrentModeNavigatorState` once, then
  reuses `Current` through `dup` for both `GetNearestAncestor` and `GetMatrixCellIndex`. A C# rewrite reads the getter
  twice, and a local for the struct would shift the slots. Parked with this reason; the earlier bool-materialization
  reason is not the blocker.
- `EquationModel.a(string, bool)` (56 bytes): `callvirt` on a command object. The command class is Mathcad's `e`
  (ctor `(model, DelegateFunction0<bool>, string)`, method `a()`), which maps to Quire's `e_`, whose three-argument
  constructor is a MirrorStub. The closure is Mathcad's `g` with fields `model`, `string` and `bool`; Quire's `g_`
  declares no fields. Parked until the closure and the command constructor are mirrored.

Still open: `DefaultDescriptorTable.f()` (90 registrations, 20 KB IL), and the `MathNodeToRlTransformer` static
constructor, which blocks `n`, `o` and `b`.

## Batch 13 (DefaultDescriptorTable.f)

Verified: `DefaultDescriptorTable.f()` (90 registrations, Release IL exact; the gate reports 3443 checked, 3438 exact).
The 5 failures are all in `Native.PtcEquationEditor.n` (Codex-owned; navigator parks), and none are in `f`.

Notes for the next reader:
- Glyph constants follow the gate's Mathcad values, not the IL text dump: the placeholder and `rplaceholder` use U+2592,
  the division visual and `SExpName` use U+00F7, and the degree visual uses U+00B0.
- Keyword locals from the Mathcad slots (`try`, `else`, `if`, `break`, `continue`, `return`) are named with a
  `Descriptor` suffix. Names are not in Release IL.
- The `delegates` list is built in Mathcad order. `e()` runs after `ComboBoxControl`, and `d()` runs before the
  `foreach` that invokes the registered delegates.

Still open: the `MathNodeToRlTransformer` static constructor, which blocks `o` and `b` (see batch 9).

## Batch 14 (MathNodeToRlTransformer.o and b; static constructor check)

- The static constructor is already mirrored (landed in c1b518b78, `Members.cs`), so the batch 9 `.cctor` blocker is stale.
- `o` (`op_matcol`, 4 format arguments through the ReadOnlySpan overload): Release IL exact.
- `b(MathNode)` (Mathcad 444 bytes, alternate-form pair branch and the backward loop): parked. Mathcad keeps the
  alternate-form index in slot 2, the first loop index in slot 7 and the InlineArray5 temp in slot 6. Every natural
  scoping tried (hoisted formats, shared index, renamed loop indices) left the first loop index one slot off
  (first difference: `stloc` slot 8 vs 7).
- The `n::a6` failure in the gate (Codex-owned `n`, calls into `EquationModel+b`) is present on the clean main
  (97e02391c) with no edits from this lane. It came from another lane's landing, so it is not part of this batch.

## Batch 15 (method and constructor stubs, smallest first)

Scope from the coordinator: method and constructor stubs only. Bare generated field stubs stay (maintainer
regeneration item); a field moves only when a member needs it.

- `DotfuscatorAttribute` getters `A` and `C` (`get_A`, `get_C`, Mathcad `a()`/`c()` behind the properties): Release IL exact.
  Their stub lines are removed from the Generated file in the same commit.
- `DotfuscatorAttribute(string, int)`: parked. Mathcad duplicates `this` (`dup`) before the `Attribute` base constructor
  call. Roslyn emits `ldarg.0` and the base call with no `dup`, so the constructor cannot match.
- `Tree.Scoping.LinearSegment()` and `LinearSegment(MathNode, MathNode)`: parked with the same class of reason as the
  classification document (constructor stores fields before the base `Object` call; C# always runs the base call first).

Still open in this lane's method and constructor list: the iterator state-machine members (no `MirrorOf` on iterator
classes), the abstract and interface declarations of the `Native` obfuscated types, and the `Tree` members listed in
`openstubs.py` output.

Maintainer regeneration item: the bare field stubs (about 490 generated field declarations plus their `MirrorName`
lines, mostly `Panceaux` data fields and `Tree` read-only fields). They have no Release IL body.

## Batch 16 (LinearSegment constructors; MathTransformer members)

- `Tree.Scoping.LinearSegment()` and `LinearSegment(MathNode, MathNode)`: Release IL exact. Mathcad stores the node
  array before the `Object` constructor, so the array is a field initializer and the two constructors are hand-written
  with `[SkipLocalsInit]` on the two-argument form. The field stub `c` and both constructor stubs are removed from the
  Generated file in the same commit.
- `DotfuscatorAttribute(string, int)`: still parked. Three measured shapes (plain assignment, tuple deconstruction,
  explicit base call) all emit the parameter stores before the base call; Mathcad duplicates `this` before it.
- `PersistentDataObjects.MathTransformer`: static constructor, `MathNode`, `ResultNode` and `a()` (the `HasUnitOverride`
  getter, Mathcad method `a`) exact. The static singleton of type `XmlNodeToMathNodeTransform` is `a__` with
  `[MirrorName("a")]`, because the method `a()` takes the name in C#. The four static fields move into the hand-written
  partial and their stub lines are removed from the Generated file in the same commit.
  - `ResultNode` first differed in the `"real"`/`"complex"` test. The form that matches is
    `if (!(localName == "real" || localName == "complex"))`; `!=` calls `op_Inequality` (Mathcad calls `op_Equality`), and `is not (...)` adds a branch.
- Gate after this batch: 3456 exact, 0 failures in the lane's members. The remaining three failures are Codex-owned
  `m::a6`, `m::aw`, `m+a_::.cctor`, present on the base and not touched here.

Maintainer regeneration item (unchanged): bare generated field stubs remain in the Generated files.

## Batch 17 (LimitSideNodeInfo static constructor and closure): parked

- `LimitSideNodeInfo` `.cctor` fills `b` and `c` with `Each(b, a.a_.a)`, where `a` is a nested closure class whose
  method is also named `a`. Three measured shapes, all parked:
  1. Singleton `a_` without `[MirrorName("a")]`: the gate reports the field `a_` against Mathcad field `a`, plus the
     method `a__` against `a`.
  2. `[MirrorName("a")]` on `a_`: the field pairs. The remaining first difference is `ldftn ...a::a__` against Mathcad
     `ldftn ...a::a`, and the gate reports "no Mathcad counterpart: ...a has no member named a__". The gate maps
     `MirrorName` was supported for fields only at that time, not methods.
  3. Method named `a` inside nested class `a`: CS0542 (member names cannot be the same as their enclosing type).
- Consequence: `LimitSideNodeInfo.b` and `c` have no initializer anywhere (no static constructor in the hand-written or
  generated files), so they are null at runtime. `IsSExpressionOf` and `IsValidInitializerString` throw until a
  maintainer decides how the closure class is named. Renaming the nested class changes the MirrorGen stub for `a`,
  which is outside this lane's files.

## Batch 18 (Native a5.b)

- `Native.PtcEquationEditor.a5.b(r)` (static factory calling the a5 setters in Mathcad order): Release IL exact. The
  stub is removed from the Generated file in the same commit. Gate: 3462 exact, 0 failures.

## Batch 19 (ComboBoxInputControlData iterator members)

- `ComboBoxInputControlData/b_`: `IEnumerator<MathNode>.Current` (returns the current node) and
  `IEnumerable<MathNode>.GetEnumerator` (reuses the iterator on the same thread in state -2, otherwise makes a new
  one, then sets its start index). Release IL exact; gate 3464 exact, 0 failures.

## Batch 20 (EquationModel ResultNumberFormat and ResultMatrixFormat setters)

- Both setters: Release IL exact with the natural closure form (`new ab_ { a_ = this, b_ = value.Clone() }`, then
  the redo and undo delegates, then `CommandBuffer.Execute`). The earlier park claimed Roslyn cannot emit the
  `dup` pattern; the gate shows the natural form matches, so the park was withdrawn. Gate: 3466 exact, 0 failures.

## Batch 21 (Native ba constructor)

- `Native.PtcEquationEditor.ba(a5, LinearSegment)`: Mathcad calls the base constructor first, then checks
  `segmentToRemove`, stores it, and sets the two defaults through its own setters. Hand-written; the base call is
  `base(owner)` rather than the generated `base(default)`. Release IL exact; the stub is removed from the Generated
  file in the same commit.

## Batch 22 (navigator constructors bb, bc, bd, be, bm and br)

- Constructors of `bb`, `bc`, `bd`, `be` and `bm` call the base constructor first, then the null checks and stores,
  as Mathcad does. `bb` carries `[SkipLocalsInit]` for its header (no locals). `bm` stores `d = new a2(c_)` first.
- `br(NavigatorState)` and `br.a()`: exact. `a()` takes the node from the struct copy before it reads the navigator
  field, which is the IL order.
- The field stubs for these classes stay in the Generated file (bare field stubs, used by the hand-written
  members). Stubs removed in the same commit: the constructor and method stubs only.
- Gate: 3477 exact, 0 failures.

## Batch 23 (Native bs span helpers)

- `bs.b<a,b>(in a, int)` (`MemoryMarshal.CreateReadOnlySpan` over `Unsafe.As`) and `bs.a<a,b>(ref a, int)`
  (`Unsafe.Add` over `Unsafe.As`): Release IL exact. The `in` parameter matches Mathcad's `[in]` attribute, so the
  generated `ref` declaration was wrong. Stubs for the two methods removed; the data fields and nested structs stay
  as generated (they carry MirrorName/MirrorOf already).
- Gate: 3479 exact, 0 failures.

## Batch 24 (MathNodeToRlTransformer closure c_.a): parked

- Member: `MathNodeToRlTransformer+c.a((MathNode value, MathNode unit))` (35-byte body), calls the captured transformer's private `a(MathNode, MathNode, int)` with the RLID of the captured node.
- Measured shapes, all with the same first difference at call #1 (`callvirt` in Quire, `call` in Mathcad):
  1. `a_.a(pair.value, pair.unit, b.RLID)` (direct field receiver): callvirt.
  2. `var transformer = a_; return transformer.a(...)` (local receiver): callvirt.
  3. Same mechanism as the already-blocked closures `i_` and `j_` (captured transformer receiver), so no idiomatic form emits `call` from a closure holder.
- Placeholder stub kept in Mathcad order in `Mirrored/EquationEditor.Tree.Transform.MathNodeToRlTransformer.Closures.cs` with `MirrorBlocked`; generated stub removed from the `.g.cs`.

## Batch 25 (TypeoverState ICloneable.Clone and AreMatrixCellsInTypeover)

- `object ICloneable.Clone() => Clone();` (7-byte body).
- `AreMatrixCellsInTypeover()` (65-byte body): `base.a()` guard, then `FindCommonAncestor(LeftNode, RightNode)` compared with `MATRIX` or `ScriptableControl`. `base.a()` is required because `TypeoverState.a()` (excluded nodes) shadows `NavigatorSegment.a()`.
- Release IL gate: PASS, 3485 checked, 3485 exact, 0 failures.

## Batch 26 (TypeoverState closure a_.a(MathNode)): parked

- Member: `TypeoverState+a.a(MathNode)` (101-byte body): `b.Contains(node)` or `a.IsInSegment(node)` returns "ot"; otherwise `GetPartsOfOperatorInSegment` builds "ot_N" suffixes.
- Measured shapes, all with first difference at call #1 (`callvirt` in Quire, `call` in Mathcad for `NavigatorSegment::IsInSegment` on the captured `TypeoverState` field):
  1. `a__.IsInSegment(node)` (direct field receiver): callvirt.
  2. `var segment = a__; segment.IsInSegment(node)` (local receiver): callvirt.
  3. `((NavigatorSegment)a__).IsInSegment(node)` (base-type cast receiver): callvirt.
- Placeholder stays in Mathcad order as `[MirrorStub][MirrorBlocked]` in `Tree/Scoping/TypeoverState.cs`; generated stub removed from the `.g.cs`. Same mechanism as the closures parked in batch 24.
- Release IL gate: PASS, 3485 checked, 3485 exact, 0 failures.

## Batch 27 (TypeoverState iterator d_): constructor, Dispose, Reset, Current x2, typed GetEnumerator verified; two parks

- Verified: `d_(int)` (25 bytes), `IDisposable.Dispose` (16), `IEnumerator.Reset` (6, throws NotSupportedException), `IEnumerator<MathNode>.Current` (7), `IEnumerator.Current` (7), `IEnumerable<MathNode>.GetEnumerator` (55, reuses the iterator on the same thread in state -2; otherwise a new `d_` with `d__` assigned after the store to a local, which is the form Mathcad's IL requires).
- Parked `MoveNext` (186 bytes): the natural form fails at call #0 (`callvirt NavigatorSegment::get_LeftNode` in Quire, `call` in Mathcad). This is the same mechanism measured in batch 26 for a non-`this` receiver of a non-virtual NavigatorSegment member; the body also reads `get_IncludePrimalChildren` and `get_SegmentIsSingleNode` through the same receiver.
- Parked `IEnumerable.GetEnumerator` (7 bytes): the natural form fails at call #0 (`callvirt IEnumerable<MathNode>::GetEnumerator` in Quire, `call d::f` in Mathcad). Mathcad calls its own explicit implementation directly; C# reaches an explicit implementation only through the interface, so the call is always callvirt. A public non-Mathcad method would be needed to match, which is not allowed.
- Placeholders are `[MirrorStub][MirrorBlocked]` in Mathcad order in `Tree/Scoping/TypeoverState.cs`; generated stubs removed from the `.g.cs`.
- Release IL gate: PASS, 3495 exact, 0 failures.

## Batch 28 (Native at iterator c_): constructor, Dispose, Reset, Current x2, typed GetEnumerator verified; two parks

- Verified: `c_(int)` (25 bytes), `IDisposable.Dispose` (9, sets state -2), `IEnumerator.Reset` (6), `IEnumerator<Delegate2>.Current` (7), `IEnumerator.Current` (7), `IEnumerable<Delegate2>.GetEnumerator` (67, same reuse pattern as `d_`, then `iterator.e = f_`).
- Left open for the next batch: `MoveNext` (476 bytes; builds Delegate2 values from `at` methods with `ldftn`).
- Parked `IEnumerable.GetEnumerator` (7 bytes): same first difference as batch 27 (`call` to the explicit typed method, `callvirt` through the interface).
- Release IL gate: PASS, 3502 exact, 0 failures.

## Batch 29 (Native at iterator c_.MoveNext): parked

- Member: `at+c.MoveNext` (476 bytes), a 12-state switch yielding `Delegate2` values built from `at` methods (`ldftn`).
- Measured shapes:
  1. Switch with the default after the cases: first difference at switch-table entry #7 (Quire has an extra `br` after the switch; Mathcad places the default directly after the switch).
  2. Default first and a labelled shared delegate path for states 3 and 4 (`goto` into state 4's body, which Mathcad's IL requires): the switch layout, every `ldftn`, and the state stores match; first difference at call #18, `callvirt at::a(string)` in Quire versus `call` in Mathcad. Same non-`this` receiver mechanism as batches 24, 26 and 27.
- Parked as `[MirrorStub][MirrorBlocked]` in Mathcad order in `Native/PtcEquationEditor/at.cs`; generated stub removed from the `.g.cs`. The `IEnumerable.GetEnumerator` parked in batch 28 is unchanged.
- Release IL gate: PASS, 3502 exact, 0 failures.

## Batch 30 (MathNode iterator h_): typed Current verified

- `IEnumerator<MathNode>.Current => b_` (7 bytes) added in the hand-written `h_` partial in `Mirrored/EquationEditor.Tree.MathNode.cs`; generated stub removed from the `.g.cs`. The rest of `h_` (constructor, Dispose, Reset, both Current getters, both GetEnumerator forms) was already verified; `MoveNext` remains parked as before (`get_Children` call shape).
- Release IL gate: PASS, 3503 exact, 0 failures.
- Batch 29 landing was stopped by the uncommitted edit (lane_merge needs a clean tree after validation); this commit carries both batches.

## Batch 31 (MathNodeToRlTransformer iterator l_, all members but MoveNext)

- Verified: `l_(int)` constructor, `IDisposable.Dispose` (try/finally on states -3 and 2, then clears `f` and sets state -2), `IEnumerator.Reset` (throws), `IEnumerator<MathNode>.Current`, `IEnumerator.Current`, `IEnumerable<MathNode>.GetEnumerator` (reuse on the same thread in state -2, otherwise a new `l_`, then `iterator.d = e_`), and the private helper `a()` (state -1, dispose `f`).
- Bare field stubs `d` and `f` are kept in the `.g.cs` because the members above read them.
- Open: `MoveNext` (257 bytes). Mathcad wraps the state machine in a `try` with a `fault` handler that calls `b()` (Dispose). C# hand-written code can only emit `finally` or `catch` handlers; `fault` comes from compiler-generated iterators. Shapes to measure before parking.
- Release IL gate: 3515 exact; one failure in `Native.PtcEquationEditor.bj..ctor` that comes from stale base (main has newer `bj.g.cs`). Rebasing onto main before the next gate run.

## Batch 32 (MathNodeToRlTransformer iterator l_.MoveNext): parked

- Member: `l_.MoveNext` (257 bytes). Mathcad's state machine is wrapped in a `try` with a `fault` handler that calls `b()` (Dispose).
- Measured shapes, all with the same first difference at call #5 (`callvirt get_Current` in Mathcad before the loop's `MoveNext`):
  1. Plain switch with returns, no handler (state 0 start, state 1 end, state 2 resume, state 3 end, default false): the loop check is emitted before the Current block, so the call order differs.
  2. Body in `try { } catch { Dispose(); throw; }`: same first difference.
  3. Body in `try { } finally { }`: same first difference.
- Reason: Mathcad lays out the Current block between the case 1 block and the loop check, which a C# switch cannot place, and the `fault` handler kind is emitted by C# only for iterator lowering. Placeholder `[MirrorStub][MirrorBlocked]` in Mathcad order in `Closures.cs`; generated stub removed from the `.g.cs`.
- Release IL gate on the branch before rebasing: 3516 exact; the only failure is a Codex-owned `bo` constructor that differs because main moved past this branch's base.

## Batch 33 (StringToComboBox ForConvertor overrides bn and bm): verified

- `bn` (644 bytes): interpolated regex with the `ImaginaryPartNumber` name in a local, `IsNotEmpty` / `IsNullOrEmpty` ternaries, `ExponentNotationToPrime` on the real part, tuple of `(Groups[g] == a, real, Groups[k] == a, imaginary)`. Idiomatic interpolation matched exactly.
- `bm` (942 bytes): three interpolated regexes (the third uses the local `(?:bl)` string built first), a `Regex[]` initializer, and a scanning loop. Two shape notes:
  - The loop index is declared in a `for` statement. A block-level `int index` moved the interpolation temporaries to later local slots (Mathcad uses slots 6 to 8 for the handlers and 9 for the index).
  - The regex literal `\d` needs a doubled backslash in the C# source.
- Release IL gate after rebasing onto current main: PASS, 3521 exact, 0 failures.

## Batch 34 (MathNodeToRlTransformer `IEnumerable<string> a(IList<MathNode>, MathNode, int, string, bool)`): verified

- 782-byte body, `[opt] bool isWithinSolveBlock = false`. Implemented in `Mirrored/EquationEditor.Tree.Transform.MathNodeToRlTransformer.Members.cs` with `[MirrorVerified("Release IL")]`; generated stub removed from the `.g.cs`.
- Uses the existing static fields `b__`, `c__`, `e__`, `f__` (set by the hand-written static constructor); they are not changed.
- Shape note: `Transform(node, null)` is ambiguous between the two overloads, so the calls pass `(IDictionary<string, PositionsToLabel>)null` as the other `Transform` call sites do.
- Release IL gate: PASS, 3523 exact, 25 missing (unchanged), 0 failures. This overload changed from generated stub to exact.

## large, unstarted, for the Codex EquationEditor worker

Bodies over about 1.5 KB of Mathcad IL (measured from `Code size`), left unstarted by this lane and not parks:

- `Ptc.EquationEditor.Tree.Transform.ComboBoxInputControlDataToSExpressionTransform.Transform(IInputControlDataCalculatedValue)`:
  3870 bytes (0xf1e). Type-test chain over the control types, with about 75 locals and interpolated strings
  (`DefaultInterpolatedStringHandler`). Quire stub: `Generated/Mirror/EquationEditor.Tree.Transform.ComboBoxInputControlDataToSExpressionTransform.g.cs`.

No other open body measured over 1.5 KB. Open bodies under that size stay with this lane (for example `StringToComboBoxMathTransformerForConvertor.bm` 942 bytes, `bn` 644 bytes, `EquationModel.Find` 780 bytes, and the `MathNodeToRlTransformer` `a` overloads 35 to 882 bytes).

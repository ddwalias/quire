# Audit: Quire-only types in src/Quire.*

Owner rule: every type in every `src/Quire.*` project must correspond to a type in the Mathcad Prime 12.0.1.0 assembly
that project mirrors (one project to one assembly, [D20](../decisions.md)). This audit lists the types that do not.
It is read-only: no source, tool or gate was changed, and no decision was edited.

Baseline: `ba179d1c2` (main at the time), clean worktree. Original binaries, IL and decompiled text are not in this
file (D15). Mathcad type names appear only as they are already written in [type-map.csv](../type-map.csv).

## 1. Result

| Measure | Count |
|---|---:|
| Managed TypeDefs in the built Release assemblies (123 projects) | 8,255 |
| `<Module>` (one per assembly, not a type in the Mathcad sense) | 123 |
| Roslyn closure, iterator, display and call-site classes excluded (see section 7) | 1,196 |
| Counterpart: type-map row names this Quire type in its own Mathcad assembly | 5,766 |
| Counterpart: same full name as a type in its own Mathcad assembly, no type-map row | 674 |
| Mapped only to a different Mathcad assembly (section 4c) | 3 |
| **No counterpart: total** | **493** |
| of which Quire-authored managed types (declared in Quire source) | 78 |
| of which Roslyn compiler-style types (`<>o__N`, `<>z__…`, `<PrivateImplementationDetails>`, `__StaticArrayInitTypeSize`) | 65 |
| of which C++/CLI, CRT, STL or template artefacts | 25 |
| of which native and Windows SDK header types (no Quire source, all in `Quire.Efiutl`) | 325 |

Check: 5,766 + 674 + 3 + 493 + 1,196 + 123 = 8,255.

The owner's question is answered by the 78 authored types (section 2). The 415 other types with no counterpart
are compiler or header artefacts that a C++/CLI or Roslyn build emits; they are listed by project in section 3 so the
owner can decide whether they count.

## 2. Quire-authored types with no counterpart (78)

Ranked by count:

| Rank | Project | Authored types | Mathcad assembly mapped (D20) |
|---:|---|---:|---|
| 1 | `Quire.EquationEditor` | 40 | `Ptc.EquationEditor.dll` |
| 2 | `Quire.Engine` | 23 | `iengine.dll` (C++/CLI target; C# host) |
| 3 | `Quire.Mirror` | 11 | none (support project) |
| 4 | `Quire.Mpl.Runtime` | 3 | none (support project) |
| 5 | `Quire.Controls.Core` | 1 | `Ptc.Controls.Core.dll` |

Per-file detail, with users found by a name search over `src/` and `tests/` (outside each file's own project unless
noted):

### 2a. `Quire.EquationEditor` (40)

| File | Types | Purpose | Used by |
|---|---|---|---|
| `src/Quire.EquationEditor/View/Boxes.cs` | `Box`, `SpaceBox`, `GlyphBox`, `HBox`, `FractionBox`, `ScriptBox`, `RadicalBox`, `FenceBox`, `GridBox`, `BigOpBox` (10) | Layout box tree for rendering an equation | `View/MathView.cs`, `View/VisualNodeBuilder.cs` |
| `src/Quire.EquationEditor/View/MathView.cs` | `MathView` (1) | View that lays out and draws the box tree | Equation editor view |
| `src/Quire.EquationEditor/View/VisualNodeBuilder.cs` | `VisualNodeBuilder`, `MathStyle` (2) | Builds boxes from math nodes | `View/` only |
| `src/Quire.EquationEditor/Tree/MathExpr.cs` | `MathExpr`, `IdNode`, `NumberNode`, `StringNode`, `UnaryNode`, `BinaryNode`, `ParensNode`, `CallNode`, `IndexNode`, `MatrixNode`, `RangeNode`, `PlaceholderNode`, `Statement`, `EmptyStatement`, `DefineStatement`, `EvalStatement`, `ExprStatement`, `UnparsedStatement` (18) | Expression and statement tree of the editor | `Tree/Parsing`, `Tree/Transform`, `tests/Quire.EquationEditor.Tests` |
| `src/Quire.EquationEditor/Tree/Parsing/LinearParser.cs` | `ParseException`, `TokenKind`, `Token`, `LinearParser` (4) | Parses linear text into the tree | `Tree/Transform/MathNodeToLinearTransform.cs`, `tests/Quire.EquationEditor.Tests` (2) |
| `src/Quire.EquationEditor/Tree/Transform/*.cs` | `MathNodeToLinearTransform`, `MathNodeToRlTransform`, `ResultFormatter`, `UnsupportedMathXmlException`, `XmlMathTransform` (5) | Converts the tree to linear text, Rl or XML, and formats results | Equation editor and its tests |

### 2b. `Quire.Engine` (23): the `Quire.Engine.Internal` interpreter

All 23 are in `src/Quire.Engine/Internal/` (14 files, 2,679 lines). The public contract (`IEngine.cs`, `Factory.cs`)
is mirrored from `iengine.dll`; this namespace is Quire's own implementation behind it.

| File | Types | Purpose | Used by |
|---|---|---|---|
| `Internal/WorksheetEngine.cs` | `WorksheetEngine` (the only `IEngine` implementation), `WorksheetEngine+Node`, `EngineFactory` | Engine instance and node graph; `EngineFactory` is returned by `Factory.CreateFactory()` (`Factory.cs:58`) | `Factory.cs`, `tests/Quire.Engine.Tests` |
| `Internal/Interpreter.cs` (+ `.Plot`, `.SpecialForms`, `.Statements`) | `Interpreter`, `SolveContext` | Evaluator of worksheet expressions, statements, special forms and plots | `WorksheetEngine.cs`, `tests/Quire.Engine.Tests` (`Interpreter.QuickPlotPoints`) |
| `Internal/Env.cs` | `Env`, `UserFunction`, `BuiltinFunction` | Variable environment and function values | `Interpreter`, `Builtins` |
| `Internal/Builtins.cs` | `Builtins` | Built-in function library | `Interpreter` |
| `Internal/MatrixOps.cs` | `MatrixOps` | Matrix and range operations | `Interpreter`, `Builtins` |
| `Internal/Numerics.cs` | `Numerics` | Numeric helpers | `Interpreter`, `Builtins` |
| `Internal/Ops.cs` | `Ops` | Arithmetic and comparison operators on values | `Interpreter`, `Builtins` |
| `Internal/NodeResult.cs` | `NodeKind`, `EngineError`, `DisplayTransform`, `NodeResult`, `ResultKeys` | Result records; `ResultKeys` holds the result dictionary keys ([result-contract](result-contract.md)) | `WorksheetEngine`, `Interpreter` |
| `Internal/Rl.cs` | `Rl`, `RlReader`, `Val` | Rl text reader and writer, value helper (the Rl writer is also named in `src/Quire.Mpl/Run/Sexpr.cs:9`, as a comment) | `Interpreter`, tests |
| `Internal/TraceVal.cs` | `TraceVal`, `Trace` | Plot traces | `Interpreter.Plot`, `tests/Quire.Engine.Tests` |
| `Internal/CalcException.cs` | `CalcException` | Calculation error | `Interpreter` |

### 2c. `Quire.Mirror` (11) and `Quire.Mpl.Runtime` (3): support projects

| File | Types | Purpose |
|---|---|---|
| `src/Quire.Mirror/MirrorAttributes.cs` | `MirrorOfAttribute`, `MirrorNameAttribute`, `MirrorStubAttribute`, `MirrorStub`, `MirrorBlockedAttribute`, `MirrorAnalyzedAttribute`, `MirrorTestedAttribute`, `MirrorVerifiedAttribute`, `MirrorDeviationAttribute`, `MirrorDocumentedAttribute`, `QuireOnlyAttribute` (11) | Provenance and stub markers read by MirrorGen, MethodAudit and mirrored partials (132 files in `src/` and `tools/`, outside `Generated/`, name `MirrorStub` or `QuireOnly`) |
| `src/Quire.Mpl.Runtime/BuiltinUnits.cs` | `AffineUnit`, `BuiltinUnits` (2) | Built-in unit table for the Mpl runtime; used by `Quire.Engine/Internal` (4 files), `Quire.EquationEditor/View` (1) and the Engine tests (6) |
| `src/Quire.Mpl.Runtime/RuntimeThread.cs` | `RuntimeThread` (1) | Thread context for Mpl execution; used by `Quire.Engine/Internal` (1), `Quire.Mpl.Runtime` (2) and the Mpl and Engine tests |

### 2d. `Quire.Controls.Core` (1)

| File | Types | Purpose | Used by |
|---|---|---|---|
| `src/Quire.Controls.Core/ResultFormatOptions.cs` | `ResultFormatOptions` (1) | Options for formatting a calculation result | `Quire.EquationEditor/Tree/Transform/` (one file), `tests/Quire.EquationEditor.Tests` |

## 3. Other types with no counterpart (415), by project

These are not Quire-authored. Method: a type is compiler-style or artefact by its name pattern, and a Quire-authored
type is one whose simple name is declared in a Quire `.cs` file under its own project (`Generated/` excluded).

| Project | Roslyn compiler-style | C++/CLI, CRT, STL, template | Native and Windows SDK header | Authored | Total |
|---|---:|---:|---:|---:|---:|
| `Quire.Efiutl` | 0 | 19 | 325 | 0 | 344 |
| `Quire.Controls.EquationControl` | 46 | 0 | 0 | 0 | 46 |
| `Quire.EquationEditor` | 4 | 0 | 0 | 40 | 44 |
| `Quire.Engine` | 7 | 0 | 0 | 23 | 30 |
| `Quire.Mirror` | 0 | 0 | 0 | 11 | 11 |
| `Quire.Controls.ExcelComponent` | 7 | 0 | 0 | 0 | 7 |
| `Quire.Mcdepman` | 0 | 5 | 0 | 0 | 5 |
| `Quire.Mpl.Runtime` | 1 | 0 | 0 | 3 | 4 |
| `Quire.Controls.Core` | 0 | 0 | 0 | 1 | 1 |
| `Quire.Ptc.OleInterop` | 0 | 1 | 0 | 0 | 1 |
| **Total** | **65** | **25** | **325** | **78** | **493** |

- **Roslyn compiler-style:** `<>o__N` call-site holders from C# `dynamic` in `InputControls` and `ExcelComponent`
  (53), `<>z__ReadOnly…` collection-expression helpers (6), `<PrivateImplementationDetails>`, `__StaticArrayInitTypeSize`
  and anonymous-type holders (6).
- **C++/CLI, CRT, STL, template:** `vc.cppcli.*` attributes and `modopts`, `?A0x…` inline namespaces, `__clr_placement_new_t`,
  `<CrtImplementationDetails>`, `std.align_val_t` (`Quire.Efiutl`); `gcroot<Quire::depman::…>` instances (`Quire.Mcdepman`).
- **Native and Windows SDK header:** types such as `_SID_NAME_USE`, `_EXCEPTION_DISPOSITION`, `tagPOINTER_INPUT_TYPE`, `HWND__`, `HDC__`,
  `DPI_AWARENESS`. They most likely come from Windows SDK headers that the `Quire.Efiutl` C++/CLI source includes (not verified
  per type). Mathcad's `efiutl.dll` metadata does not contain them. None is authored in Quire; they are removable only by changing the headers the port includes
  (not measured).

## 4. Whole projects and cross-assembly findings

### 4a. Projects with no Mathcad assembly (b)

| Project | Status | Quire-authored types |
|---|---|---:|
| `Quire.Mirror` | support, no unit in `assembly-map.json` | 11 |
| `Quire.Mpl.Runtime` | support, no unit | 3 (+1 compiler-style) |
| `Quire.Engine` | unit `iengine.dll` exists (C++/CLI target, C# host). Its interpreter `Internal/` has no Mathcad counterpart | 23 (+7 compiler-style) |
| `ThirdParty/DevComponents` (`Quire.DevComponents.WpfDock`, `WpfRibbon`) | **not** without a counterpart: `assembly-map.json` maps them to `DevComponents.WpfDock.dll` and `DevComponents.WpfRibbon.dll` (D33). 80 and 177 types are mapped; 0 are unmatched | 0 |
| `Quire.Efi` (D2 host), `Quire.Mcd`, `Quire.Mpl.Modules`, `Quire.Engine.Native` | **not present** in `src/`. `assembly-map.md` still lists `Quire.Efi` as a D2 host, so the map is stale on this point | — |

Tests are excluded, as the task asked.

### 4b. Projects hosting types from more than one Mathcad assembly (c)

After excluding type-map statuses that mark deliberate sharing (`duplicate (shared native header)`,
`shared source (linked into each assembly)`, NuGet and generator outputs), 39 projects still host types whose
type-map rows name more than one Mathcad assembly:

| Group | Projects | Cause |
|---|---|---|
| Efi `*Impl` and `Quire.Efiutl` | 15 | Rows for one Quire name come from several `efi*_.dll` (for example `Quire.Mcd.EnforceOrder` from `efibessel_.dll` and others, `Quire.Efi.aComplex`). The type-map gives one Quire name to types from several Mathcad assemblies |
| Controls, Core, Calculation, EngNotebook, Media3D, LicenseWizard, DevComponents | 21 | Shared Quire names from `ptc.core.dll`, `licensewizard.dll`, `mathcadprime.dll`, for example `Quire.ProductInfo.Constants` and `Quire.Properties.Settings` |
| Automation, AutomationPrivate, Automationmgd | 3 | `automationmgd.dll` and `interop.mathcadautomationprivate.dll` both list the `Quire.AutomationPrivate` interfaces (D22 embedded interop) |

Types built in a project other than the one their row's assembly maps to (non-shared statuses) are of the same kinds:
`Quire.ProductInfo.Constants` and `Quire.XamlGeneratedNamespace.GeneratedInternalTypeHelper`, which are shared by
several projects, and `Quire.Efi.*` and `Quire.Mcd.EnforceOrder`, which are compiled into several `Efi*Impl` projects from
a shared header.

Types built in one project but mapped only to another assembly (true mismatch, 3 types): `Quire.Efi.array_val+ipair_hash`
is mapped to `efiio_.dll` but built in `Quire.EfidataImpl`, `Quire.EfimatrixImpl` and `Quire.EfiwaveletsImpl`.

### 4c. Type-map rows whose quire type lives in another project (d)

35 rows. All are `duplicate (shared native header)`: 14 from `efiutl.dll`, 11 from `efiimage_.dll`, 10 from `efidiffeq_.dll`.
They are the shared-header duplicates allowed by the D20 duplicates rule in [mapping.md](../mapping.md), not true
misplacements. `exists-elsewhere` rows (8) and `exists` rows (54) all resolve to a built type; none is missing from the build.

Status columns are stale. The type map marks 5,915 rows `missing` and many of them are built. This audit does not use the
status column; it checks each row against the built assembly and against Mathcad metadata. Rows that name a Mathcad type
absent from its assembly: 0.

## 5. (e) Interpreter `Quire.Engine/Internal`: consumers and the removal path

**Consumers (complete, by name search over `src/` and `tests/`):**

- `src/Quire.Engine/Factory.cs:58`: `new Internal.EngineFactory()`. This is the only production reference to `Internal`.
- `tests/Quire.Engine.Tests` (8 files): `using Quire.Engine.Internal;` and direct use of `Interpreter`, `BuiltinUnits`,
  `RuntimeThread` and others.
- `src/Quire.Mpl/Run/Sexpr.cs:9`: a comment only.
- `src/Quire.Calculation` (and `Calculation.Core`, `Controls.*`, `Engine.Misc`, `Mccore12`, `Mcdepman`, `Mcfront12`, `Mceng`):
  they reference `Quire.Engine` only for public contracts (`IEngine`, `IBuiltin`, `Factory`), not `Internal` types.
- `InternalsVisibleTo` from `Quire.Engine` to `Quire.Calculation`, `Quire.Calculation.Tests` and `Quire.EquationEditor.Tests`
  exists, but no reference to an internal type was found through them. `Quire.Mpl.Runtime` grants `Quire.Engine` access to its `Internal` namespace.

**Mathcad assembly that implements the behaviour.** The type map gives no counterpart to `Builtins`, `Numerics`, `Ops`,
`MatrixOps`, `Rl`, `NodeResult` or `Interpreter`: they are Quire-invented. Candidate implementers, by Mathcad type names in
the install metadata (not verified against IL):

| Mathcad assembly | Managed types | Names suggesting the behaviour |
|---|---:|---|
| `iengine.dll` | 33 | `Engine.IEngine`, `IEngineUnstable`, `IBuiltin`, `NodeStatus`, `NodeType` (the contract only) |
| `mccore12.dll` | 212 | `Engine.ArlTranslate`, `Engine.MplCompile`, `Engine.DetectRedefs`, `Engine.DepData`, `Hex.Interpreter` (native, through the managed wrapper) |
| `mceng.dll` | 58 | Engine-side managed types |
| `mcfront12.dll` | 150 | `Engine.MCFront12`, which drives `mslisp.Interpreter` |
| `mcdepman.dll` | 331 | `depman.DepManager`, `ActionChain`, `DependencyType`, `Position`: dependency-driven recalculation |
| `mplrun.dll` | 208 | `Mpl.Run.MplEnv`, `LocalEnv` and the Mpl evaluator: the counterpart of `Interpreter`, `Env` and `Builtins` |
| `mslisp.dll` | 52 | `mslisp.Interpreter`, `InterpreterImp`: a Lisp interpreter, which `mcfront12` uses |

**Removal path (what the code shows; not implemented):** `Factory.CreateFactory()` builds the Quire engine in place of a
Mathcad one. The interpreter is needed only while `WorksheetEngine` is the `IEngine` implementation. Removing it
requires `IEngine` to be implemented from mirrored Mathcad code (`mccore12`, `mceng`, `mcfront12`, `mcdepman`, `mplrun`,
in completion-order waves 15 to 20 of [assembly-map.md](../assembly-map.md)), or the interpreter to move to a support
project as [scope-engine-cppcli.md](scope-engine-cppcli.md) (Option F) describes. That document also records a cycle risk
(the C++/CLI DLL cannot reference the C# interpreter that references it back).

## 6. Decisions that allow Quire-only code (for the owner to revise; no change proposed here)

| Entry | Text (summary) | Allows |
|---|---|---|
| [D20, "Support projects"](../decisions.md) (around line 183) | Support projects with no Mathcad counterpart are an explicit list: `Quire.Mirror`, `Quire.Mpl.Runtime`, and a home for `Quire.Engine`'s own interpreter code | Whole projects of Quire-only code (sections 2c, 2b) |
| [D-interim-split](../decisions.md) (around line 202) | Only support code with no Mathcad assembly counterpart may stay in a shared support project | Repeats the support list |
| [D21](../decisions.md) (around line 220) | A member with no counterpart before and after a change may be changed or removed; a new one still fails | Member-level product-only code, and Quire-only types as a side effect |
| [D2, superseded](../decisions.md) (around line 451) | Hosts remain until each assembly's target exists | The stale `Quire.Efi` host listing (section 4a) |

Not decisions, but the same allowance is stated in [mapping.md](../mapping.md): "Existing Quire types with no Mathcad
counterpart (`LinearParser`, `Interpreter`, `Numerics`, `Boxes`, `VisualNodeBuilder`, `PlotGraph` and others) become
`internal` implementation types … or move to a support project", and the Support projects paragraph. The
`src/Quire.Engine/Quire.Engine.csproj:10` comment states the `Internal` exception directly.

## 7. Method

1. **Build.** One clean Release build of every csproj-backed production project under `src/`
   (123 projects, including the C++/CLI mixed-mode wrappers that run their `.vcxproj` in Release under the pinned MSVC
   19.51.36246), into one directory. The solution shape, flags and environment are those of `release_il.build_and_scan`
   (`--no-incremental`, `-o`, `QuireMsvcInstallDir`). MethodAudit was not run.
2. **Enumerate.** A read-only metadata lister (`System.Reflection.Metadata`) listed every TypeDef of each DLL: full name
   (`+` for nested), visibility, kind, and whether it carries `CompilerGeneratedAttribute`. Output: 8,255 rows.
3. **Mathcad side.** The same lister over the 408 DLL and EXE files of the Mathcad install (managed ones read; native
   files have no metadata and are skipped) gave the existence table for identity matching.
4. **Classify** each built type against [type-map.csv](../type-map.csv) and [assembly-map.json](../assembly-map.json):
   excluded (Roslyn closure, iterator, display and call-site classes, detected by name and `CompilerGenerated`), counterpart
   by type-map row, counterpart by identical name in the project's own Mathcad assembly, or no counterpart (then
   categorised as in section 3).
5. **Locate** each authored type's source file by declaration search in its own project (`Generated/`, `bin/`, `obj/` excluded).

The scripts are not committed; they live in the session scratchpad.

## 8. Caveats (what could not be measured)

- **Native C++ types are not measured.** The 25 `Quire.Native.*` projects are bare native `.vcxproj` files. They carry no CLR
  types, so they contribute zero rows. C++ classes inside `Quire.Mcdepman`, `Quire.Mccore12` and the other mixed-mode projects
  are counted only where they appear as CLR types.
- **Debug is not measured** (never inspected, per AGENTS.md).
- **Method-level product-only lists are not produced.** A full `release_il.py --all` per project would take hours; the task
  asked for types, so this audit builds once and classifies types only.
- **Heuristic classification.** Compiler-style and artefact groups use name patterns. The authored group uses a declaration
  search by simple name, so a type whose simple name is declared in two files could be mislocated (none was ambiguous in the
  78 types, but the search was not manually checked for every one). The "Used by" column is a name search, not a call-graph.
- **Purposes are one-liners** written from the file and name; they were not verified by reading each member.
- **Mathcad counterparts by name only.** An "identical name" match confirms the name exists in the Mathcad assembly,
  not that the members or layout match.
- **Stale maps.** `assembly-map.md` lists `Quire.Efi`, `Quire.Mcd`, `Quire.Mpl.Modules` and `Quire.Engine.Native` as D2 hosts,
  but none exists in `src/`. Type-map `status` values are not reliable (section 4c).
- **Tests and tools are excluded** from the inventory, as requested.

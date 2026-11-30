# `.maxstack` scan of Mathcad's managed assemblies: findings

Owner: haiku-maxstack-scan worker. Branch: `feature/haiku-maxstack-scan`. Investigation only: no change under `src/`,
`tools/` or any props/`global.json`. The scanner and its output are scratch, outside the repo. Install read-only.

## Question

`Ptc.Controls.EquationControl` declares `.maxstack 3` on five `*LayoutManager.FindClosestChild` methods whose real peak
depth is 2 (see `maxstack-csharp-findings.md`). Is this over-declaration specific to those methods, or does it appear
across Mathcad's C# assemblies (which would suggest a post-compile tool or a different compiler)?

## Answer

**Specific, not systematic, in Mathcad's Roslyn-built C#.** Across 31 IL-only C# assemblies authored by PTC (12,973 fat-header
methods), 12,965 declare exactly the peak depth. Only **6** methods are over-declared by one (five layout managers in
`Ptc.Controls.EquationControl`, one in `Ptc.Controls.Plots`). Two more (`Ptc.Controls.Text`) are empty-bodied methods with
dead locals, where the excess is Roslyn's own convention (Quire reproduces it exactly). Nothing is under-declared anywhere.

Over-declaration is systematic only in toolchains that are not the PTC Roslyn C# path: Mpl-compiled assemblies (every
fat method over), `interop.mathcad` (tlbimp/Reflection.Emit style, 32 of 43 over), and C++/CLI (about 5% over, skipped).
So a blanket post-compile rewriter for the PTC C# assemblies is not supported by this data. A narrow compiler quirk for
a few struct-heavy shapes fits better, but no tested compiler reproduces it (see the earlier note).

## Method

**Scanner.** `MaxStackScan` (C#, net10, `System.Reflection.Metadata` only; never loads assemblies). For every method with a
fat header (`(flags & 3) == 3`) it decodes the IL and runs a flow analysis:

- entry depth 0 at method start; catch and filter handlers enter at depth 1; finally/fault at depth 0;
- branches (`br`, conditional, `switch`, `leave` which resets to 0) and fall-through; `ret` must leave depth 0 or 1;
- pops/pushes from opcode tables; `call`, `callvirt`, `newobj`, `calli` from the resolved signature (MethodDef,
  MemberRef, MethodSpec → underlying method, StandAloneSig), counting `this` and return void;
- the computed value is the maximum depth reached. Declared is `MethodBodyBlock.MaxStack`.

Also counted per method: IL size, locals, EH regions, and selected opcodes (ldelema, ldflda, ldfld, stfld, ldloca,
ldarga, dup, box, unbox.any, newobj, callvirt, call, calli, switch, leave, endfinally), plus signature shape (by-value
valuetype params, byref-to-valuetype params, valuetype return). Tiny-header methods are excluded (their implicit
maxstack is 8 and says nothing).

**Validation on Roslyn.** The scanner was run on Release builds of Quire C# projects (the Worksheet dependency closure
built with `dotnet build -c Release`, outputs under the worktree's gitignored `bin/`):

| Quire assembly (Roslyn 10 SDK, Release) | fat | exact | over | under |
|---|---:|---:|---:|---:|
| Quire.Controls.Worksheet | 865 | 865 | 0 | 0 |
| Quire.Controls.Core | 1041 | 1041 | 0 | 0 |
| Quire.Core | 821 | 821 | 0 | 0 |
| Quire.EquationEditor | 1273 | 1273 | 0 | 0 |
| Quire.Controls.Plots | 1391 | 1391 | 0 | 0 |
| Quire.Controls.EquationControl | 1654 | 1654 | 0 | 0 |
| Quire.Calculation.Core | 176 | 176 | 0 | 0 |
| Quire.Controls.Text | 295 | 294 | 1 | 0 |

Total 6,695 fat methods; 6,694 exact; one over (`LogSizeChange`, empty body, +8). The scanner's first run had a
switch-decoding bug (fixed; it now matches all Roslyn output). The Quire rate is effectively 100% exact, so the tool is
not biased toward finding excess in either direction.

**Install scan.** All 404 `*.dll` under `C:\Program Files\PTC\Mathcad Prime 12.0.1.0` (rerun with the final tool version:
identical output). Classification uses PE/CLI flags and `docs/mirror/assembly-map.json` language labels.

## Skipped, and why

| Group | Assemblies | Decision |
|---|---:|---|
| C++/CLI (`CppCli` in assembly map) | 32 | Skipped per brief (mixed-mode, native bodies). Observed 694 of 14,000 fat methods over. |
| Mixed-mode, not in map (`Ptc.License.Plpf`, `Ptc.OleInterop`) | 2 | CLI header without ILONLY; CRT initialisation code. Skipped. |
| Mpl-compiled (`Mpl` in map; efi*/mpl*/mcd*) | 51 | Skipped per brief. Scanned only to classify: every one of 3,050 fat methods is over by +30 to +3,004. |
| Native / no metadata | 100 | Not managed. |
| Satellite `*.resources.dll` | ~50 | No method bodies. |
| Third-party (ClearScript, Python.Runtime, DocumentFormat.OpenXml, Microsoft.*, System.*, nrtftree) | 11 | Not Mathcad code; used as a control. |

## Table 1: Mathcad C# assemblies (PTC-authored, IL-only), 31 assemblies

| Assembly | fat | exact | over (excess) | under |
|---|---:|---:|---|---:|
| automation | 6 | 6 | - | 0 |
| automationmgd | 54 | 54 | - | 0 |
| componentsmgd | 44 | 44 | - | 0 |
| efiio-csharp | 39 | 39 | - | 0 |
| efiplot_ | 176 | 176 | - | 0 |
| efisixsigma_ | 172 | 172 | - | 0 |
| LicenseWizard (exe) | 142 | 142 | - | 0 |
| MathcadPrime (exe) | 1437 | 1437 | - | 0 |
| mcmisc | 71 | 71 | - | 0 |
| mplasb | 163 | 163 | - | 0 |
| mplrun | 522 | 522 | - | 0 |
| Ptc.Calculation.Core | 177 | 177 | - | 0 |
| Ptc.Calculation | 105 | 105 | - | 0 |
| Ptc.Controls.CollapsibleArea | 61 | 61 | - | 0 |
| Ptc.Controls.Core | 1041 | 1041 | - | 0 |
| Ptc.Controls | 294 | 294 | - | 0 |
| **Ptc.Controls.EquationControl** | 1752 | 1747 | **+1 ×5** (layout managers) | 0 |
| Ptc.Controls.ExcelComponent | 452 | 452 | - | 0 |
| Ptc.Controls.Include | 190 | 190 | - | 0 |
| **Ptc.Controls.Plots** | 1509 | 1508 | **+1 ×1** (`GetRelativeDistanceInWorld`) | 0 |
| Ptc.Controls.SolveBlock | 133 | 133 | - | 0 |
| **Ptc.Controls.Text** | 340 | 338 | **+8, +6** (empty bodies, see below) | 0 |
| Ptc.Controls.Whiteboard | 358 | 358 | - | 0 |
| Ptc.Controls.Worksheet | 1110 | 1110 | - | 0 |
| Ptc.Core | 821 | 821 | - | 0 |
| Ptc.EngNotebook.Automation | 50 | 50 | - | 0 |
| Ptc.EngNotebookPlus.Automation | 50 | 50 | - | 0 |
| Ptc.EquationEditor | 1466 | 1466 | - | 0 |
| Ptc.MathcadPrime.Automation | 57 | 57 | - | 0 |
| Ptc.Media3D | 173 | 173 | - | 0 |
| utilsmgd | 8 | 8 | - | 0 |
| **Total** | **12,973** | **12,965** | 8 methods (6 at +1) | **0** |

## Table 2: other managed groups

| Group | fat | exact | over | under | Note |
|---|---:|---:|---:|---:|---|
| `interop.mathcad` (type-library interop, C#) | 43 | 11 | 32 (+1:2, +2:4, +3:15, +4:11) | 0 | `_SinkHelper`/`_EventProvider` COM event plumbing; looks Reflection.Emit/tlbimp-generated |
| `DevComponents.WpfRibbon` (vendor, in map as C#) | 531 | 530 | 1 (+1) | 0 | `GetSystemCaptionHeight`, IL size 3; not investigated further |
| `DevComponents.WpfDock` (vendor) | 241 | 241 | 0 | 0 | |
| Third-party control group (11 assemblies incl. Microsoft.*, System.*, ClearScript, DocumentFormat.OpenXml, Python.Runtime) | 11,439 | 11,439 | 0 | 0 | Roslyn/Microsoft compilers: all exact |
| Mpl-compiled (skipped) | 3,050 | 0 | 3,050 | 0 | Every fat method over; 51 assemblies |
| C++/CLI (skipped) | 14,000 | 13,306 | 694 | 0 | Mixed-mode, skipped |

## Table 3: the over-declared methods (PTC C#)

| Method | declared | computed | IL | locals | EH | Shape |
|---|---:|---:|---:|---:|---:|---|
| `Internal.ConjugateLayoutManager.FindClosestChild` | 3 | 2 | 207 | 3 | 0 | ldelema 2, ldflda 2, ldfld 4; valuetype args 2, returns 2 |
| `Internal.DerivativeLayoutManager.FindClosestChild` | 3 | 2 | 520 | 4 | 0 | same family; valuetype args 4, returns 15 |
| `Internal.IntegralLayoutManager.FindClosestChild` | 3 | 2 | 838 | 3 | 0 | same family; valuetype args 3, returns 25 |
| `Internal.NthRootLayoutManager.FindClosestChild` | 3 | 2 | 207 | 3 | 0 | same family |
| `Internal.VectorizationLayoutManager.FindClosestChild` | 3 | 2 | 207 | 3 | 0 | same family |
| `Plot3D.View.PlotAxis3D.GetRelativeDistanceInWorld` (Plots) | 4 | 3 | 88 | 6 | 0 | no ldelema/ldflda; 6 valuetype by-value args; ldloca.s; ldsfld; Point3D/Vector3D operator calls |
| `Paragraph.LogSizeChange` (Text) | 8 | 0 | 1 | 7 | 0 | body is `ret` only; dead locals |
| `RichTextWithEmbeddedItem.LogDocumentContents` (Text) | 6 | 0 | 1 | 5 | 0 | body is `ret` only; dead locals |

Patterns:

- **Excess is +1 in all six real cases.** The two Text cases are not a depth question (computed 0) and are covered next.
- **No exception handling, no `dup` in any of the six.** Five have ldelema/ldflda; the Plots method has none of those, so the
  common factor is struct-valued calls and operators on valuetypes (`Point3D`, `Vector3D`, `Matrix3D`), not one opcode.
- **Rarity.** Of 12,965 exact PTC methods, 81 have ldelema, 1,703 have ldflda, 3,979 pass a valuetype by value, and 15 have
  all three of ldelema + ldflda + valuetype arg. Five of those 20 are over. So the shape alone does not predict the excess.
- **Empty-body Text methods.** `LogSizeChange` (8 vs 0, 7 locals) matches Quire's Roslyn build exactly (same IL size 1, 7
  locals, `.maxstack 8`), so Roslyn itself produces declared > computed for `ret`-only bodies with locals. This is not a
  Mathcad-specific excess. Quire's `LogDocumentContents` is a parked stub whose comment says Roslyn drops those unused
  locals, so the +6 case has no Roslyn counterpart here.

## Table 4: Quire comparison

The Quire layout managers (Roslyn, same source family) are exact at 2 for Conjugate, Derivative, Integral, NthRoot and
Vectorization, against Mathcad's 3. Other Quire managers (Gradient, Limit, RangedPrefix, SymbolicEvaluation, Visual) are
exact in both. Quire's `PlotAxis3D.GetRelativeDistanceInWorld` is a parked stub (`throw MirrorStub`), so there is no Roslyn
body to compare against the Mathcad +1.

## Conclusion

1. **Not systematic in PTC's C#.** 12,965 of 12,973 fat methods are exact. The 6 real +1s sit in two assemblies, all
   with struct-valued arithmetic. A post-compile rewriter that touched PTC C# broadly would show up across the thousands of
   exact methods with the same features (there are 3,979 with valuetype args), and none does.
2. **Systematic only in other generators.** Mpl-compiled code is over on every method; `interop.mathcad` is over on
   three quarters of its methods, consistent with Reflection.Emit's conservative counter; C++/CLI is over on about 5%.
   Those are different toolchains from the Roslyn C# path.
3. **Still unexplained for the six.** No compiler tested (Roslyn 1.3.1 to 5.x, legacy csc) produces 3 for the layout
   managers, and the Roslyn versions that were not installed (see the earlier note) remain untested. The data points to a
   narrow quirk in one compiler for struct-heavy shapes, not to a rewriter.

## Limitations

- Only the one Roslyn 10 SDK build was used for Quire validation. Other compiler versions were not run through this scanner.
- `vt-arg`/`vt-ret` classification reads signature blobs only as far as needed (params and return). Generic instantiations
  are classified by their base type, so the struct counts are approximate. They are used only for the pattern table.
- Mpl and C++/CLI were scanned only to classify them; they were not analysed further, per the brief.
- The DevComponents `GetSystemCaptionHeight` +1 (IL size 3) is not explained.
- `interop.mathcad` has no Quire counterpart in the build, so no comparison exists.
- The scanner's stack model assumes verifiable IL (consistent depth at merges). Inconsistency counters were zero for all
  PTC methods, but this was not checked for non-PTC assemblies.
- The Quire Release builds sit in the worktree's gitignored `bin/` and `obj/`.

## Reproduce

Scanner: `MaxStackScan --out <dir> <dll>...` (C#, net10, `System.Reflection.Metadata`). It writes one `<dll>.methods.csv`
per assembly and a TSV summary line. Both live in scratch, not the repo.

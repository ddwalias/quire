# Current project decisions

## D43: no Quire-only types; Quire.Mirror is the only support project (2026-12-06)

The owner ruled that every DLL is mirrored exactly, with nothing missing and nothing in excess: Quire has no types without
a Mathcad counterpart. [The audit](work/audit-quire-only-types.md) found 78 Quire-authored types; the EquationEditor
renderer and parser (40), `ResultFormatOptions`, the `Quire.Engine` interpreter and `Quire.Mpl.Runtime` were removed
([the lane](work/lane-remove-quire-only.md)). `Quire.Mirror` stays as the support project until the mirror is complete,
and is then removed. This supersedes D20's "Support projects" list (`Quire.Mpl.Runtime` and a home for the interpreter)
and the D-interim-split repeat of it. `Engine.Factory.CreateFactory` is a placeholder stub until the real engine is
mirrored, so worksheets do not calculate meanwhile. The Release IL gate lets a never-exact body become a generated stub
of the same member, so removing Quire-only logic from a mirrored member is not a regression.

## D42: renamed methods carry MirrorName claims (2026-12-06)

When C# requires a mirrored method to use a different name, MirrorGen emits `[MirrorName]` on that method and MethodAudit
uses the claim to pair its Release IL with the Mathcad method. A hand-written claim is allowed only for the CS0542 case:
the Mathcad name equals the declaring type's simple name and the C# name adds underscores. The audit validates the claim
against a reviewed type binding and a matching original method signature, including static-ness and parameter count. It
permits a non-CS0542 claim only when the method's portable PDB points into `Generated/`; otherwise the claim must satisfy
the hand-written CS0542 rule. Fields keep the existing rename-claim behavior.

## D41: the ICU projects build with MSVC 14.24.28314 (2026-12-03)

The Rich headers of the original DLLs show that only ucore68, udata68 and ui18n68 were linked by the 2019 toolset (14.24.28314, Visual Studio 2019 16.4.0); every other native original, the third-party libraries included, was linked by the same toolset family as the pinned one (D19). The native gate therefore builds the three ICU projects with MSVC 14.24.28314 from the Visual Studio 2019 16.4.0 Build Tools (C:\BuildTools\VS16.4-msvc, or QUIRE_MSVC_LEGACY_INSTANCE) and requires their DLLs to be linked by that linker (build 28314); all other native projects keep the main pin. Microsoft's current 2019 channel only ships the later servicing build (14.24.28326), so the exact build comes from the fixed-version 16.4.0 bootstrapper on Microsoft's Visual Studio 2019 release history page (https://learn.microsoft.com/en-us/visualstudio/releases/2019/history; SHA-256 27777a3b4c1c200f4a9cf819a2f44e32c9cd7e851faef80a0817cfbea69cbaa3, product version 16.4.29519.181). Install: vs_BuildTools.exe --installPath C:\BuildTools\VS16.4-msvc --add Microsoft.VisualStudio.Component.VC.Tools.x86.x64 --noUpdateInstaller. The ICU projects must name v142, VCToolsVersion 14.24.28314 and TargetFrameworkVersion v4.8 in their project files and build scripts.

## D40: libraries PTC builds from source are built from source by Quire (2026-12-02)

The user ruled that where PTC has a library's source and builds it itself, Quire does the same. PTC's own PDB paths decide
it (`docs/mirror/original-build-paths.md`): the OpenSSL, Xerces-C++, ICU, libpng, LibTIFF, zlib-ng, IJG libjpeg and giflib
DLLs and PTC's ClearScript are compiled in PTC's build trees, so each becomes a Quire project that builds the same
upstream version from source and produces the DLL under PTC's file name. This narrows D39: D39's exact versions stand, but
those libraries are built, not just referenced. Vendor-built binaries (ChartDirector, Intel oneMKL, the Visual C++ runtime, the
.NET hosts and the NuGet packages) are used as shipped. `third_party/native-dependencies.md` lists both groups.

## D39: the open-source libraries in the native chain are dependencies, not mirrored (2026-12-02)

The user decided that OpenSSL, Xerces-C++, ICU, libpng, LibTIFF, zlib-ng, the IJG libjpeg and giflib, which Mathcad's native
platform and chart binaries embed, are not mirrored. Quire's native projects reference the exact upstream versions Mathcad
ships, recorded in `third_party/native-dependencies.md` and `.json` with how each was found. Three are not in vcpkg at the
exact version (OpenSSL 3.5.7, ICU 68.2, IJG libjpeg 10); they come from upstream source. giflib's patch level (5.2.x) is
unconfirmed. This supersedes the plan's open question 1 (docs/mirror/work/d36-scope-plan.md).

## D38: D5 is obsolete; everything is mirrored (2026-12-02)

(Called D36 in the first notes of 2026-12-02; renumbered because D36 was already the Interactivity decision.) The user declared D5 obsolete: licensing and Creo platform binaries are no longer deferred, and the goal is to mirror
every binary in the Mathcad Prime install. This covers `Ptc.License.Plpf`, `LicenseWizard` (managed and native host),
the native licensing and platform libraries (`liappcoremt`, `licommonmt`, `limanifestmt`, `lutilsmt`, `rtlcoremt`,
`srvcmgrmt`, `telecon_utils`, `utfstrmt`, `prod_dcu.exe`) and the `chartappole_sh/` Creo folder. D34's remaining
"`Ptc.License.Plpf` stays deferred" no longer applies. Language and project rules are unchanged: managed assemblies by
their original language, C++/CLI as C++/CLI (D20), native DLLs as native projects outside the IL gate (D10). The
`Rules.IsDeferredAssembly`/`NotMirrored` entries and the `deferred: licensing`/`deferred: PTC Creo platform` rows in
the type map and assembly map are removed as each assembly gets a project.

## D37: ChartDirector 7.2, with PTC's build of the DLL, is committed under third_party (2026-12-02)

`chartdir70.dll` is ChartDirector for C++ 7.2 by Advanced Software Engineering Limited, a dependency of Mathcad's chart
OLE server and not Mathcad's or PTC's code. D15 covers original Mathcad code, so the user decided it does not apply to
this third-party library: `third_party/ChartDirector` keeps PTC's own build of the DLL (from the Mathcad install, 7.2
built 2026-04-15, unmodified), the vendor's public 7.2 import library and headers, the vendor's `LICENSE.TXT` and a
README with provenance and hashes. The vendor's agreement permits free redistribution of the unmodified trial; the
banner stays, and a product that is sold or must not show the banner needs a commercial licence. Whether PTC's build
was supplied under a separate agreement that limits redistribution is unknown; if it does, swap in the vendor's public
build (see the README).

## D36: System.Windows.Interactivity comes from the Expression.Blend.Sdk package (2026-11-30)

Quire uses NuGet `Expression.Blend.Sdk` 1.0.2 (`lib/net45/System.Windows.Interactivity.dll`). Its DLL is byte-identical to the one
in the Mathcad install (assembly version 4.5.0.0, file version 3.0.40218.0, 55,904 bytes, same SHA-256), so the reference matches
the original's exactly. The earlier stand-in, `System.Windows.Interactivity.WPF` 2.0.20525.0 (assembly 4.0.0.0), had the same public
API but another build and is not used. Do not reference the install DLL itself (D15).

## D33: mirror PTC's in-house DevComponents assemblies (2026-11-27)

PTC builds `DevComponents.WpfDock.dll` and `DevComponents.WpfRibbon.dll` from its in-house
DotNetBar 4.0.0.1 source. They are first-party Mathcad dependencies, not commercial packages
to substitute. Mirror both as separate C# projects, `Quire.DevComponents.WpfDock` and
`Quire.DevComponents.WpfRibbon`, following D20. Do not reference either DLL from the install.
The PDB source paths identify PTC's private DotNetBar checkout. `Xenocode.Client.dll` is not
shipped in the install; its only use in these assemblies is the `RenameSymbol` metadata
attribute, which is recorded as an external metadata dependency and has no runtime member
counterpart. Ribbon's `Ptc.Core` calls continue to bind to `Quire.Core`.

This supersedes D6's proposed Fluent.Ribbon/AvalonDock substitutions for these two assemblies.

## D34: Ptc.OleInterop is in scope (2026-11-27)

The user lifted D5's deferral of `Ptc.OleInterop`. It is mirrored now as a C++/CLI project in its original language
(D20) with the pinned MSVC 19.51.36246 (D19). `Ptc.License.Plpf` stays deferred.

## D35: Mpl-compiled assemblies are investigated through Quire.Mpl.Emit (2026-11-27)

`Quire.Mcd` and `Quire.Mpl.Modules` hold Mpl-compiled members whose Mathcad IL uses `.maxstack 48` and `tail.` calls, which
Roslyn cannot emit. Mathcad does not build them with C++/CLI (mcdepman is the exception, D32). The user chose to investigate
`Quire.Mpl.Emit` as the route to exact IL; a scout (lane-mpl-emit-scout.md) reports before any worker is assigned to these
types. Engine.Native types that originate from C++/CLI follow D20 (C++/CLI projects), not C# stand-ins.
## D32: mcdepman C++/CLI migration (2026-11-10)

The mcdepman members move from their C# host in `Quire.Mcd` to the C++/CLI project
`Quire.Mcdepman`, following D20's original-language rule and D19's pinned MSVC 19.51.36246.
C++ `long` handles require `modopt(IsLong)`, which cannot be written in C#.

Confirmed by the maintainer on 2026-11-10. The spike's Release IL result passed (two members, candidate gate 83 checked; `Remove(long)` emits `modopt(IsLong)`), and batches 1 to 4 of the migration have landed.
The two-member spike checks `depman.IDepman.SetAutoCalc(bool)` and `Remove(long)` with the strict
candidate gate; see [the checkpoint](work/lane-mcdepman-cpp.md) for the result. Existing C# host
members remain until subsequent migration batches replace them; this decision adds no exemption
or IL post-processing.

## D31: include creo3dfit (2026-10-27)

`creo3dfit.dll` is in scope as `Quire.Native.Creo3dfit`, superseding its D5 deferral.
Mirror its native exports and supported behavior under the native validation rules. Its independent
Creo platform dependencies remain deferred. No lane is assigned by this decision.

## D17: five-step Release IL workflow (2026-10-20)

Claim unowned members, read original Mathcad IL, implement, compare Release IL, commit and
land. This is the complete managed mirroring workflow. Changed methods must match Mathcad;
previously exact methods in affected projects must remain exact. All IL inspection uses
Release builds. Debug assemblies are rejected. The [plan](PLAN.md) defines the commands.

Only the Release IL result establishes completion. Source annotations, old test results and
historical receipts do not. Calling an unfinished callee does not mark that callee complete
or prevent matching the caller's instructions.

The old workflow tools and records have been removed from the working tree. Their previous
versions remain in Git history; they are not instructions for current agents.

## D18: four assembly lanes (2026-10-21)

The user retired every old lane and assigned A to `Quire.Core`, B to `Quire.Mpl.Emit`,
C to `Quire.Utils`, and D to `Quire.Engine.Utl`. These are the only active assignments;
all earlier file reservations are released. Preserve old branch work locally for recovery.
The user starts each worker in a separate Codex/AGY/Claude thread; agents must not spawn
workers or create threads. Each creates its own worktree from current `main`.
Each assignment covers every managed member of its assembly, superseding D11's historical
C/D deferrals there. Native/unreadable bodies still cannot establish managed IL parity.
Use D17's five steps, preserve previously exact methods, land passing batches and continue.

## D19: utl-mgd is an honest C++/CLI port (2026-10-23)

`utl-mgd.dll` was compiled by MSVC as C++/CLI; Roslyn cannot emit its IL. The user chose to port
it to C++/CLI so that MSVC emits Mathcad's IL from Quire's own source. (The build restrictions this
decision first set were lifted by D27.)

For a mixed-mode candidate the gate reports, without failing, methods that MSVC emits for its own
support and Mathcad's build lacked (`std`, CRT, exception/startup helpers, `vc.cppcli` types). Native bodies
that pair with a native Mathcad body are compared byte for byte; one that was not exact before and is
unchanged is reported without failing. Removing the C# stand-ins that had no
counterpart is allowed. Every method with a counterpart must match exactly, as before.
`mcmisc.dll` is plain C# and moves to its own project, `Quire.Engine.Misc`.

The C++/CLI build uses the compiler that built `utl-mgd.dll`. Its Rich header shows MSVC 19.51.36246
(Visual Studio 2026 18.6.2). The gate builds with that exact instance and rejects other linker builds
([validation](validation.md#ccli-candidate)).

On 2026-10-24 the user confirmed that interface constants are source: the literals a function uses, such as the
registry key and value names `utl.dll` reads, are typed into Quire source as a managed method's `ldstr` operands are.
Reading them from an original during analysis is allowed.

## D20: one Quire project per Mathcad assembly, in its original language (2026-10-23)

The user replaced D2's consolidation with a strict 1:1 layout. Every in-scope Mathcad assembly gets its own Quire
project holding only that assembly's members, built from source in the original's language with the original's
compiler. Classification comes from PE data (CLR `ILONLY` flag, Rich header, linker version, assembly attributes),
not from file names: the `-mgd` suffix does not mean C++/CLI.

| Language | Count | Build | Assemblies |
|---|---:|---|---|
| C# | 34 | Roslyn `.csproj` | `Ptc.*`, `MathcadPrime`, `automation`, `automationmgd`, `componentsmgd`, `efiio-csharp`, `efiplot_`, `efisixsigma_`, `interop.*` (D22), `mcmisc`, `mplasb`, `mplrun`, `utilsmgd` |
| C++/CLI | 31 | `.vcxproj`, MSVC 19.51.36246 (D19) | `efi*_` except `efiplot_`/`efisixsigma_`, `efiutl`, `engutils-mgd`, `iengine`, `mccore12`, `mcdepman`, `mceng`, `mcfront12`, `msclr`, `msgen`, `mslisp`, `mspcons-mgd`, `utl-mgd` |
| Mpl | 51 | Quire's own Mpl toolchain | `efi*` without `_` except `efiio-csharp`, `efiutl`, `efisymbolics-umgd`; `mpl*` except `mplasb`/`mplrun`, `mcd*` except `mcdepman`, `hashtable` |
| Native | 11 | native `.vcxproj`, outside the IL gate (D10) | `creo3dfit`, `efistatsci_`, `efisymbolics-umgd`, `engutils`, `mcaduser`, `mctranslator`, `mshex`, `msmpl`, `mspcons`, `msprolog`, `utl` |

`Ptc.License.Plpf` and `Ptc.OleInterop` (C++/CLI) stay deferred (D5); `creo3dfit` is in scope (D31). Every other binary in the
install has a recorded reason in `Rules.NotMirrored`, and the [assembly map](assembly-map.md) lists all of them.

- **Mpl modules** are emitted by Mathcad's Mpl compiler: every method has `.maxstack 48` and many calls carry
  `tail.`, which Roslyn never emits. They are written as Quire-owned Mpl source and compiled at build time by the
  mirrored toolchain: `msmpl` and `mshex` (native ports), `msgen` and `msclr` (C++/CLI), `mplasb` and `mplrun`
  (C#). C# stand-ins for the 51 modules can never pass the gate. They finish after that chain exists.
- **Native DLLs** are PTC closed source and ship no import libraries. The end state follows the likely original:
  Quire headers declare the exports with `UTL_API`-style `__declspec(dllexport/dllimport)` macros (`extern "C"`
  for `mcaduser`'s documented C API), and the import library is a by-product of linking the native project.
  As a stopgap, until a native DLL is ported, its import library may be generated with `lib.exe` from a `.def`
  in the repository, and the mirrors load Mathcad's DLL at run time. Each stopgap import library is replaced
  when its DLL is ported. The stopgap only lets a build link: every native DLL is still mirrored, and its
  port precedes its dependents in the [completion order](assembly-map.md). Third-party imports link against their
  vendors' libraries (MKL); Knitro stays with D6.
- **Shared-header types** follow each original's metadata: where an original defines a type, its project defines
  it; where it only references one, the project references the owner. C++/CLI projects include one shared header,
  so each DLL compiles its own copy, as Mathcad's build did. The C# public duplicates (`Mathcad.IValue`,
  `IMatrixValue`) are embedded COM interop types and come from embedding the interop types.
- **Support projects** with no Mathcad counterpart are allowed as an explicit list (`Quire.Mirror`,
  `Quire.Mpl.Runtime`, and a home for `Quire.Engine`'s own interpreter code). Mirrored method bodies never call
  into them; that would change the IL.
- **Cycles:** the original graph has none, counting managed references and native imports. A cycle is reported as
  an error, never resolved by merging assemblies.
- **Migration is progressive.** `Rules.ProjectFor` names each assembly's target. MirrorGen writes an assembly's
  members to its target once that project exists in the original's language, and to its D2 project until then.
  Splitting an assembly out is therefore creating its target project. The Release IL gate is unchanged and gains
  no exemption. All four lane projects are split: lane D's `Quire.Engine.Utl` builds
  `MixedMode/Quire.Engine.Utl.vcxproj` behind a `.csproj` wrapper ([mapping](mapping.md)). A C++/CLI target that
  still hosts other assemblies (`Quire.Engine` hosts `engutils-mgd`) splits after them; MirrorGen refuses otherwise.

## D-interim-split: preserve one project per assembly during language migration (2026-11-29)

While the Mpl build and C++/CLI migrations are pending, each such original assembly may use an interim C# project
named for its D20 target. Move the generated stubs, hand-written members, and any Mpl compiler outputs into that
project now, keeping namespaces, type names, and file layout stable so the later original-language project can replace
the C# build without another source move. Mark each interim unit in `assembly-map.json`; `Rules.IsSplit` may route to
its target while the marker is present. Release IL validation remains active and keeps previously exact members exact.
Only support code with no Mathcad assembly counterpart may stay in a shared support project. The interim marker and
C# project are removed when the corresponding Mpl MSBuild or C++/CLI `.vcxproj` build takes over.

## D21: own-assembly resource URIs and product-only members (2026-10-23)

The XAML compiler writes the building assembly's name into `InitializeComponent`'s pack URI
(`/Ptc.Calculation.Core;component/…`). Quire's assemblies have their own names, and renaming them would
collide with the Mathcad DLLs. MethodAudit therefore compares a string literal that starts with a pack URI
naming the assembly holding it as `<self>` on both sides; the rest of the literal must match, and a URI
naming another assembly is compared as written. Mirrored code names its own Quire assembly in such URIs.
The resources behind them are source XAML in the Quire project, compiled by the WPF markup compiler.
**Amended 2026-11-26 (user decision):** that XAML may be derived from Mathcad's XAML or BAML. Read the original
`InitializeComponent`/`Connect`/`_CreateDelegate` IL as the spec, decode the BAML where useful, and write the XAML
by hand to fit, then compare Release IL. Only the authored `.xaml` source is committed; BAML, decoded dumps and
decompiled output stay in the ignored local cache (D15). On 2026-10-23 none existed yet: `defaultunitdescriptortable.xaml` (lane C, from `BuiltinUnits`),
`engineerrormessages.xaml`, `redefinitionwarningsdictionary.xaml` and
`functionalitieslimitation/functionalitieslimitationdictionary.xaml` still fail to load.

A member with no Mathcad counterpart before and after a change may be changed or removed: it cannot
affect parity, and callers must be able to move onto mirrored APIs. A new member without a counterpart,
a member that loses its counterpart, a compiler-generated helper of a mirrored type, and an explicitly
selected member still fail when changed.

## D22: the COM interop assemblies are standalone projects (2026-10-24)

The user chose to mirror the four PTC type-library interop assemblies as C# projects owned by lane G, amending D20:

| Original | TypeLib | Types | Project |
|---|---|---:|---|
| `interop.mathcadautomationprivate` | `MathcadAutomationPrivate` 1.2 | 18 | `Quire.AutomationPrivate` |
| `interop.mathcad` | `Mathcad` 1.0 | 91 | `Quire.Interop.Mathcad` |
| `interop.mathcadold` | `MathcadOld` 1.0 | 7 | `Quire.Interop.MathcadOld` |
| `interop.vsinterfaceslib` | `VSINTERFACESLib` 1.0 | 90 | `Quire.Interop.VSInterfacesLib` |

`automation`, `componentsmgd`, `iengine` and `mcfront12` reference them, so their signatures need these types.
Their types bind in the type map like any other assembly, and `Rules.ProjectFor` routes them. `Mathcad.*` maps to
the `Quire` namespace (`Mathcad.IValue` is `Quire.IValue`). Hand-written declarations carry their own `[MirrorOf]` so that their interop attributes keep the original's order;
MirrorGen writes no shell for a top-level type bound that way when hand-written code declares all its members.

`automationmgd.dll` defines 8 `MathcadAutomationPrivate` interfaces as NoPIA copies (`[TypeIdentifier]`,
`[CompilerGenerated]`, only the members it uses), so they are compiler output, not source. `automationmgd`
(`Mathcad.IValue`, `IMatrixValue`, `INumericValue`, `IStringValue`), `Ptc.Calculation` (`IValue`) and
`Ptc.Controls.ExcelComponent` (`IValue`, `IMatrixValue`) embed `Mathcad.*` from `interop.mathcad` the same way, while
`componentsmgd`, `iengine`, `mcfront12` and `automation` reference `interop.mathcad` directly. (The Excel and chart
type libraries `ExcelComponent` embeds have no interop assembly here and are mirrored as source.) The build does what
Mathcad's did: MirrorGen writes `<ProjectReference ... EmbedInteropTypes="true">` into a project's `Generated/Mirror.props`
for each interop project whose types a hosted assembly embeds (`Quire.Automationmgd`: `Quire.Interop.Mathcad` and
`Quire.AutomationPrivate`; `Quire.Calculation` and `Quire.Controls.ExcelComponent`: `Quire.Interop.Mathcad`), generates
no copy of an embedded type, and maps every reference to such a type onto the interop project's own type
(`Mathcad.IValue`, written with the type library's name because TlbImp does not rename). Roslyn embeds a reference only
when its assembly carries the original's `Guid`, `ImportedFromTypeLib` and `TypeLibVersion` attributes: TlbImp writes
them into `Quire.Interop.Mathcad` (from `Mathcad.reconstructed.idl`, whose library GUID is the original's), and
`Quire.AutomationPrivate`, `Quire.Interop.MathcadOld` and `Quire.Interop.VSInterfacesLib` declare them in `AssemblyInfo.cs`.
`Quire.Interop.Mathcad` produces no reference assembly, because TlbImp replaces its output after Roslyn builds it.
Direct users (`Quire.Componentsmgd`, `Quire.Engine`, ...) reference the interop project normally.
MethodAudit binds each embedded copy in a Quire assembly to the original's embedded copy in the Mathcad assembly the
project mirrors (same name, or the type map's name for `Quire.AutomationPrivate.*`), so the member rows pair and a
call through the copy names `[automationmgd]`, `[ptc.calculation]` or `[interop.mathcad]` as the original does; the
gate counts a hand-written declaration that the embedded copy replaced as moved when its Mathcad member is now paired
by a verified member. `automationmgd` (the embedder) is its own project, `Quire.Automationmgd`; `automation` stays
`Quire.Automation.Native` and references the interop project directly.

For `interop.mathcadautomationprivate`, Roslyn cannot express the remaining differences, so they are accepted: `runtime managed internalcall` on the 50
interface members (Roslyn emits `cil managed`), `hidebysig` on the coclass constructor, the `instance` bit on 4
property signatures, `beforefieldinit` on 14 types, attribute order on 8 types, and the `IsModified` setter
parameter name `value` (the original's is `pIsModified`). The gate compares an abstract member's access and custom
modifiers, and also a runtime-supplied constructor's implementation flags. A C++/CLI port (D19) might emit the exact
flags, but that is untested.

## D23: native harness rules for thunks, toolchain symbols and chained unwind (2026-10-24)

Lane L (`mspcons.dll`) raised three targets that `native_bytes.py --strict` could not verify. The user chose these rules:

- **Import thunks:** a call to a non-exported name that lands on `jmp [slot]` (FF 25) verifies when the slot imports
  that name and is a mismatch when the slot imports another. No manifest entry is needed.
- **Toolchain entries:** a symbol that the toolset's static libraries supply, such as the C runtime's
  `??_7type_info@@6B@`, cannot be defined by a candidate. `native_targets.py --toolchain` records it as
  `{"rva": ..., "toolchain": true}`. Every site must resolve to that RVA, a candidate that defines it is a mismatch,
  and an unfiltered run lists each such entry. Only its RVA is checked, never its bytes.
- **Chained unwind:** a function's extent is its primary `.pdata` range plus the chained ranges
  (`UNW_FLAG_CHAININFO`) that continue it without a gap. Chained ranges are not function starts. In the installed
  Mathcad DLLs, every chained range continues its primary function. A detached one would be left out, so a candidate
  with the whole body fails on its length instead of matching in part.

## D24: gate scope, judge integrity and native merging (2026-10-25)

The maintainer tightened the gate where it could pass non-identical code, and moved validation out of the merge
lock. Details are in [validation](validation.md).

- **Scope:** a changed project also selects every project whose reference closure reaches it; the type map selects
  all projects; scope diffs list both sides of a rename.
- **Judge:** MethodAudit is built from the base commit and `lane_merge.py` runs main's gate scripts. Tool changes
  apply from the run after they land.
- **Strict IL:** custom modifiers, `pinned`, signature headers, function pointers, P/Invoke parameter marshaling and
  assembly-qualified non-framework types are compared. Unpairable or unreadable methods fail their own row.
- **Native:** `native_bytes.py` is strict by default, checks relocation addends on export/import targets, compares data
  exports and matches manifest names without the `?A0x` tag. Changed native projects are gated by `native_gate.py`:
  a function that passed must still pass; new or changed functions must pass.
- **Merging:** lanes validate outside the lock; under it, `main` unchanged or moved without touching the candidate's
  inputs lands without rebuilding, otherwise the lane validates again outside the lock (under it only in the third
  round). Base inventories are cached in the main checkout.
- **Mapping:** `utl-mgd.dll,EHExceptionRecord` is a `c++ artefact`, like the other CRT exception types; the
  mixed-mode build emits it under its C++ name.

## D25: link-time code generation in the native originals (2026-10-25)

Lane J (`mshex.dll`) could not reproduce the stream-slot accessor at `0xa7c0`. The candidate differs in one register
(`eax` where the original uses `edx`) and lays out the static guard's slow path out of line. The maintainer found
the cause in the Rich headers, and the user chose to park such functions:

- **Build:** Mathcad's own objects in every native-only DLL were compiled with `/GL` (Rich product `0x0109`, build
  36246). In `mspcons` and `efistatsci_` all of them were; in `mshex`, 20 of 24. Thirteen of the 22 `efi*_` DLLs with
  a mirror project also contain `/GL` objects. No DLL shows profile-guided optimization. `native_bytes.py` compares
  COFF objects, and a `/GL` object holds no machine code, so the original's code was generated by the linker.
- **Existing matches stand.** Small functions match under `/O2` despite `/LTCG` (Lane L's `mspcons` functions,
  Lane J's 36).
- **Experiment:** a candidate DLL of the accessor, an approximation of its caller `0x99e0` and `operator<<`, linked
  with `/GL /LTCG` under 36246, still gives `eax` and the out-of-line slow path. So did `/O1`, `/Os`, `/EHa`, `/EHs`,
  `/GS-`, `/guard:cf`, `/Qspectre` and `/favor:INTEL64`. Only `/Od /Ob2` gives the original's `jle` layout, and it
  does not optimize the rest. The original's inlined guard in `0x99e0` uses the same inline layout, which no small
  link reproduces.
- **Rule:** a function that per-object compiles cannot reproduce, after the source shape and the flags tried are
  recorded in the lane's checkpoint, is parked with that evidence. Lanes do not search further through compiler flags.
  A harness mode that compares functions in a linked candidate DLL is reconsidered once a DLL's internal call graph is
  mostly mirrored. A small link does not reproduce the original's choices.
- **Parked:** `mshex` `operator<<(ostream&, Error const&)` (`0xa2d0`) and `Error::GetDetails` (`0x8780`); Engutils
  stays blocked on them.
- **SECREL is deferred** until a function needs it. In `mshex` the `.tls` data is merged into `.rdata` (RVA `0x12188`)
  and the image has no `.tls` section, so the base is the TLS directory's `StartAddressOfRawData`, not a section
  start. A SECREL whose target lies outside the TLS data stays unsupported.

## D26: leaf internal targets; mspcons' iostream instance is parked (2026-10-25)

Lane L (`mspcons.dll`) raised two blockers. The maintainer decided both:

- **Leaf functions as internal targets.** A manifest function entry may name a leaf function (no `.pdata`) when its
  RVA lies in an executable section and outside every `.pdata` range, primary or chained. Its extent is inferred as
  for a leaf export: up to the next export, `.pdata` range or manifest function entry, without trailing `int3`
  padding. `native_targets.py` records such entries from matching call and address sites, as before. An extent that
  runs on into an unrecorded neighbour fails on its length, never passes in part. This covers `pstring`'s
  `type` (`0x1260`), `write_raw` (`0x13A0`) and `tagged::get_tag` (`0x1190`).
- **`operator<<(ostream&, char)` at `0x16E0` is parked under D25, not a toolchain entry.** It is a header template
  instantiated in Mathcad's own `/GL` objects. The toolset's static libraries do not supply it, so D23 does not apply.
  A per-object `/O2` compile calls `fill`, `flags`, `rdbuf`, `tie` and `width` through import thunks (433 bytes).
  A small `/GL /LTCG` link inlines them (454 bytes) like the original (458 bytes, which also inlines `good`).
  `tagged::write`, which calls it, stays parked.
- `pstring::before` calls an out-of-line `type_info::before` where the original inlines it. That is the same
  pattern, so `before` is probably parked too. `notag` and its vftable verify only when all seven slots do.

## D27: builds may read the Mathcad install (2026-10-25)

The user lifted D19's build restrictions. Builds may read the Mathcad install, and build outputs may carry original
IL, metadata or bytes. The gates no longer hide the install (`MATHCAD_DIR`, `MathcadInstallDir`), no longer scan
build inputs for references to it, and no longer reject an `.ilnew` section. What stays from D19: the C++/CLI port,
the `toolset_support` reporting and the MSVC 19.51.36246 pin.

D15 is unchanged. This repository is public, so original binaries, decompiled source and IL stay out of commits, and
the native manifest still holds names, RVAs and sizes only. Without D19, an exact match shows only that the build
output equals the original. It no longer shows that Quire's source alone reproduces it.

## D28: native builds use /EHa and dllimport for msvcp140 (2026-10-25)

The maintainer investigated the shapes Lanes J and K could not reproduce, and the user adopted the rule below. Two build
settings explain most of them:

- **`/EHa`.** All four native originals spill `this` to `[rsp+8]` (`mshex` 73 sites, `utl` 89, `efistatsci_` 56,
  `mspcons` 4), which `/EHa` produces and `/EHsc` does not. With `/EHa`, `mshex`'s three `Error` constructors match
  without other changes. Lane J's "extra `std::string` byte store" was a misreading: the original has that store too.
  Lane K already builds with `/EHa`.
- **`_CRTIMP2=__declspec(dllimport)`.** The original calls msvcp140 functions such as `std::uncaught_exception`
  through `call [__imp_...]`. The pinned headers declare them without `dllimport`, so the candidate calls a thunk
  (`E8`, one byte shorter). With `/EHa` and `/D_CRTIMP2=__declspec(dllimport)`, `mspcons`'s `operator<<` instances
  at `0x1520` (446 bytes) and `0x16E0` (458 bytes) match. D26 parked both, and through them `pstring::write`,
  `write_raw`, `tagged::write` and `notag`.
- **No regressions.** With both settings, all exports that already match still match: `mshex` 77, `mspcons` 28,
  `utl` 34, `efistatsci_` 8, and the `efistatsci_` `assign_scalar` trial 5/5.
- **Source shapes, not flags**, for the remaining Lane K parks: `BoostThreadPriority` and `RestoreThreadPriority`
  match as `return !SetPriorityClass(...) && !SetThreadPriority(...);`. `RestoreThreadPriority`'s two globals are
  zero in the original, so declare them without initializers. `GetStdDev` matches when the mean comes from
  `GetAverage()` before the scale is computed, with `samples` a `std::vector<double>`. `mcGetSetting` stays parked:
  eight further forms gave 251–284 bytes against 297.

Rule: every native project builds with `/EHa` and `_CRTIMP2=__declspec(dllimport)`. Re-test functions parked under
D25/D26 with these settings before treating them as linker-generated.

**Amendment (2026-10-25): the exception model is per source file.** `mshex`'s `Attachment` (the virtual base of
`Component`, `Value`, `Environment` and the rest) matches only under `/EHsc`: constructor `0xC490` (102 bytes), destructor
`0xC500`, deleting destructor `0xC540` and slot 1 `0xC5F0` (`delete this`). Under `/EHa` the constructor is 84 bytes and
both destructors store the vptr before loading the lock. Its `Error` constructors in the same DLL match only under
`/EHa`. So Mathcad compiled some files of one DLL with `/EHsc` and others with `/EHa`. `/EHa` stays the project default.
A file whose functions differ only in the `this` spill, the order of the vptr store, or the cleanup path of a
`new`-expression is set to `/EHsc` per file (`<ExceptionHandling>Sync</ExceptionHandling>` on its `ClCompile`
item), and its source files are grouped as the original's objects were. Try both models for such a function before
parking it. `mcGetSetting` stays parked under both models.

## D29: parked functions verify their callers by RVA (2026-10-26)

`mshex`'s function-local statics lay out their first-time initialization inline after a `jle`. Per-object compilation
puts it out of line, under every exception model, optimization flag and source shape tried, and D25 showed that a
small `/LTCG` link does too. The stream-slot accessor (`0xA7C0`, `pword(xalloc())`) and `Formatter::Fetch` (`0x99E0`) are
such functions. Everything that reaches them stayed unverified: Component's `Insert` and `OnError`, their vtables, and
about 40 `Attachment`-derived constructors. The user chose to let parked functions verify their callers:

- **Manifest:** an entry may be marked `"parked": true`. It is a function entry (no size, not a toolchain entry) and
  is recorded with `native_targets.py --parked NAME` from a matching site, like any other entry.
- **Checking:** every site must resolve to the entry's RVA. Its bytes are not compared and its own targets are not
  followed. A candidate may define its attempt, and the attempt is not reported as a match.
- **Parked data (amended 2026-11-16):** a parked entry may instead be data, with a `size`. Every site must still
  resolve to the entry's RVA, and the candidate must define the name as data of that size; its bytes are not compared.
  Between 2026-11-14 and this amendment the RVA of a parked entry was not checked; that was a defect, not a rule.
- **Visibility:** a run without `--symbol` lists each parked entry, as it lists toolchain entries. Record the source
  shape and flags tried for each one in the lane's checkpoint, as D25 requires before parking.
- **Scope:** only a function D25 parks may be marked. Exported functions need no entry, because a reference to an
  export already verifies by RVA. Their own rows stay failing or absent until a linked-DLL comparison exists.

## D30: /GL native projects are compared as linked DLLs (2026-10-26)

Lane H built `efistatsci_` with `/GL` and `/LTCG`, as Mathcad did (D25). The linked DLL reproduces register choices that
no per-object flag does: the maintainer measured 50 of its 51 exports matching linked, against 44 per object. But a
`/GL` object holds intermediate code, not machine code, so `native_bytes.py` cannot read it. The user adopted a linked
mode, which supersedes D25's parking for functions that a `/GL` build reproduces:

- **Mode:** a native project whose vcxproj sets `WholeProgramOptimization` is compared as a linked DLL by
  `native_linked.py`. `native_gate.py` links it with `_LINK_=/MAP:…` and compares each export with the original's.
  Other projects stay per object.
- **Comparison:** the pinned toolset's `dumpbin /disasm` decodes both images. Instructions pair one to one: the same
  lengths, mnemonics and operand text once image addresses are set aside, and the same bytes where no image address is
  held. Each address is checked by what it refers to, with the per-object rules: local offsets, import names, export
  names, manifest entries by the candidate's map name (toolchain and parked entries by name alone), other functions
  recursively, and other data by the content of the candidate's map symbol (or of the original object, when that is longer), with pointers in data followed through
  both images' base relocations. Anything else is unverified and fails strictly.
- **Gate:** a new or changed export must pass, and removing a passing one fails. An export counts as changed when
  anything it reaches changed: its instructions, or an internal function or datum it calls or reads, with addresses
  and pointers taken by what they name so that a layout shift alone changes nothing (user decision, after review).
  Link-time code generation sees the whole program, so an export whose reach is unchanged can still move. One that
  stops passing is a failure and blocks, and is also listed under `regressions`. Reason: the gate's purpose is exact
  parity with Mathcad, so no export that matched may silently stop matching; a linked export that moves is a real
  mismatch to fix or decide on, not noise (approved 2026-11-15, superseding the earlier non-blocking
  rule). When a project first switches to `/GL`, the base's per-object rows are limited to the original's exports,
  and "changed" is decided on the candidate's per-object fingerprints, since a per-object base cannot be compared
  with a linked one.
- **Known limits:** 32-bit image-relative fields in data (RTTI locators, exception tables) are compared as numbers,
  not followed; unwind data is not compared, as in per-object mode.
- **Running it:** `python tools/validation/native_linked.py --original <dll> --candidate-dll <built dll> --map <map>`,
  with the map from `_LINK_=/MAP:<path>` set for the build. Nothing of the original is written out (D15).

## Mapping and scope

- **D1:** `Mcd` maps to `Quire.Mcd`.
- **D2 (superseded by D20):** The engine assemblies were consolidated into shared projects. Those projects remain
  hosts only until each assembly's D20 target exists; `Rules.ProjectFor` owns routing ([mapping.md](mapping.md)).
- **D3:** Preserve visibility, including internal and private members.
- **D8:** `System.Reflection.Emit.PTC.Mathcad.Mpl` maps to `System.Reflection.Emit.Quire.Mpl`.
- **D4:** Unimplemented features stay hidden in the shipping UI.
- **D5:** Creo platform and licensing libraries remain deferred ([scope](scope.md)). **Obsolete: superseded by D38.**
- **D10:** Native engine internals have no managed IL counterpart, so the Release IL gate does not cover them.
  Under D20 each native DLL is still mirrored as a native project that the C++/CLI mirrors link against, and it
  takes its place in the [completion order](assembly-map.md) like any other assembly.
- **D11:** [Tier lists](tiers/) select work: A covers runtime/calculation/I/O, A2 covers the
  equation tree, and B covers mechanical members. All three use the same exact Release IL
  acceptance rule. C is deferred and D is out of scope. Matching abstract/delegate declarations
  need no body. Tier membership does not establish completion.

## Original artifact storage

- Original-counterpart analysis is authorized; it needs no per-member renewal.
- **D12:** The user accepted the risk of generating members to match Mathcad Release IL.
- **D13:** The existing private `ddwalias/quire-mathcad-bin` repository is authorized to hold
  the previously approved `mplrun.dll` and `mplasb.dll` copies. No scheduled audit consumes them.
- **D15:** This repository is public. Original binaries, decompiled source and IL stay out
  of new commits. The historical IL dump added and removed on 2026-10-14 stays in Git history;
  the user authorized retaining that history.

## Open dependency choices

- **D6:** Commercial-component replacements remain undecided: IPOPT/NLopt and MathNet.Numerics
  are candidates listed in [scope](scope.md). The DevComponents substitution was superseded by D33.
- **D7:** The NRtfTree library is vendored as an LGPL-3.0-or-later compatibility fork under
  `third_party/NRtfTree`; its upstream notices and licenses are retained, and the fork's
  Mathcad compatibility patches are listed in its [README](../../third_party/NRtfTree/README.md).
  This accepts the LGPL obligations for NRtfTree; any other copyleft dependency choice remains open.

These choices do not add steps to a managed IL mirroring batch.

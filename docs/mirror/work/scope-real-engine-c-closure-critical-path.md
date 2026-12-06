# Real Engine Scoping — Slice C: Dependency Closure, Mpl/Native Toolchain, Blockers, and Critical Path

- **Scope slice:** C (transitive dependency closure under `iengine.dll` / `mceng.dll`, `Quire.Mpl` / `Quire.Mpl.Emit` / Mpl modules, and engine native closure)
- **Measured on:** `main` at commit `cb60e01299df96ac4c503ec0390c77fc23896b7d` (`2026-12-06`)
- **Reference map:** [assembly-map.md](../assembly-map.md) / [assembly-map.json](../assembly-map.json) (snapshot `rev 9ef034caf95c`, `2026-12-06T14:34:51Z`)
- **Policy:** Read-only scoping; no `src/`, `tools/`, gate, or `Generated/` changes; no original binaries, IL, or decompiled code committed ([D15](../decisions.md)).

---

## 1. Executive Summary

### 1.1 Three-Tier Closure Structure

Following [D43](../decisions.md) (removal of Quire's own `Internal/` interpreter and `Quire.Mpl.Runtime`), `Engine.Factory.CreateFactory()` in `src/Quire.Engine/Factory.cs` is a `MirrorStub.NotImplemented()` placeholder. Bringing up Mathcad Prime 12.0.1.0's real engine requires closing three nested dependency tiers derived from `docs/mirror/assembly-map.json` (out of 158 total units in the map):

| Tier | Scope Definition | Units | C# | C++/CLI | Mpl | Native | Gate-Complete Now | Incomplete | Orig `MethodDef`s | Orig Native Exports | Orig `.pdata` Funcs |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| **Tier 1** | Static closure of `Quire.Engine` + `Quire.Mceng` | **41** | 7 | 15 | 11 | 8 | **10** (7 C#, 3 C++/CLI) | **31** | 13,959 | 603 | 6,315 |
| **Tier 2** | + Runtime-loaded Mpl (`51` total), `Efi*` (`25` total), `Creo3dfit`, `ICU 68`, `efisymbolics-umgd` (`+66` units) | **107** | 12 | 31 | 51 | 13 | **13** (+2 C#, +1 Native) | **94** | 22,829 | 4,500 | 38,240 |
| **Tier 3** | + Worksheet/host licensing & Creo native closure via `Quire.Core`, `Quire.License.Plpf`, `Quire.Ptc.OleInterop` (`+20` units) | **127** | 13 | 33 | 51 | 30 | **14** (+1 C#: `Quire.Core`) | **113** | 28,356 | 34,978 | 88,166 |

Key architectural boundary established directly from `docs/mirror/assembly-map.json`:
1. **Engine + Numerics + Mpl = 107 units (Tiers 1–2):** Every static import of `mceng`, `mccore12`, `mcfront12`, `mcdepman`, `iengine`, all 51 Mpl modules, all 25 `Efi*` units, `ucore68`/`udata68`, `creo3dfit`, and `efisymbolics-umgd` is inside Tiers 1–2.
2. **`rtlcoremt.dll` and `baselibmt.dll` are Tier 3, not Tier 1/2:** Neither `mceng`, `mccore12`, `mcfront12`, `mcdepman`, `iengine`, Mpl modules, nor `Efi*` modules statically import `rtlcoremt.dll` or `baselibmt.dll` in `assembly-map.json`. Those two DLLs (plus `utfstrmt` and 14 licensing/Creo native DLLs + `Quire.License.Plpf`, `Quire.Ptc.OleInterop`, `Quire.Core`) enter transitively through `Quire.License.Plpf` (`Ptc.License.Plpf.dll`) and `Quire.Ptc.OleInterop` (`Ptc.OleInterop.dll`), which the worksheet host and licensing path require.
3. **31 units in `assembly-map.json` sit outside Tiers 1–3:** WPF/UI/automation consumers (`Quire`, `Quire.Calculation*`, `Quire.Controls*`, `Quire.EquationEditor`, `Quire.LicenseWizard`, `Quire.Media3D`, `Quire.DevComponents.*`, `Automation*`) and 7 unreferenced native imaging/ICU/compression libs (`I18nxmt`, `Ui18n68`, `Libgifmt`, `Libjpegmt`, `Libpngmt`, `Libtiffmt`, `ZlibNgmt`).
4. **8 external/vendor binaries are `not_mirrored`:** `Ijwhost`, `msvcp140`, `vcruntime140`, `vcruntime140_1`, `vcomp140`, `mfc140u`, `mkl_intel_thread.2` (oneMKL, D6), and `knitro1510` (Knitro, D6).

### 1.2 Headline Verdict on Readiness and Blockers

- **`Quire.Mpl` (`mplrun.dll`) and `Quire.Mpl.Emit` (`mplasb.dll`) are 100% gate-complete on `main`** (`2,032/2,032` and `686/686`, zero failures).
- **All 51 Mpl runtime assemblies (`src/Quire.<MplUnit>`) are still 0% mirrored in the solution build:** all 51 `src/` projects contain only `MirrorGen` `[MirrorStub]` skeletons. Separately under `tools/mpl/`, `Quire.Mpl.Compiler` compiles `14` interface `.mpl` files (pass) and `24` thin `.mpl` files (`16/18` tested modules pass, failing at #17 `EfiDiffEQ`), with `13` Mpl units having no `.mpl` source yet. `Quire.Mpl.Compiler` is not wired into MSBuild, `release_il.py`, or `Quire.Mpl` references — it still loads `mplrun.dll` from the Mathcad install.
- **Native engine core (Tier 1, 8 DLLs) has `0` complete units:** only **216 of 603 exports** pass in `native_gate.py` (`Utl` 52 `.def` / 100, `Mshex` 102/380, `Mspcons` 25/28, `Msmpl` 8/14, `Engutils` 7/18, `Msprolog` 6/33, `Mcaduser` 5/8, `Mctranslator` 3/22).
- **The critical path has length 19** (`Wave 1` `Quire.Mpl.Emit` through `Wave 19` `Quire.Mceng`) and runs directly through the unresolved Mpl compiler pipeline (`EfiSymbolicsLabels -> Map -> Lexer -> Parser -> Emitter`), `Quire.Efiutl`, `Quire.EfisymbolicsImpl` (`vcx=0`), `Quire.EngutilsMgd`, `Quire.Engine` (`vcx=0`, 51 `IsLong` signatures, `AppDomain.CreateInstanceAndUnwrap` unsupported on .NET 10), `Quire.Mcdepman`, `Quire.Mccore12`, `Quire.Mcfront12`, and `Quire.Mceng`.

---

## 2. Measurement Receipts and Unmeasurable Gaps

### 2.1 Live Verification Runs on `main` (`cb60e01299`)

| Check | Command Scope | Outcome | Key Counts | Report Receipt |
| --- | --- | --- | --- | --- |
| Release IL (`Quire.Mpl`) | `release_il.py --base main --project Quire.Mpl --all` | **PASS** | `2,032` checked (`1,867` exact, `165` decl-only), `0` fail | `.mirror-cache/release-il-e2dec82d65d2/release-il.json` |
| Release IL (`Quire.Mpl.Emit`) | `release_il.py --base main --project Quire.Mpl.Emit --all` | **PASS** | `686` checked (`686` exact), `0` fail | `.mirror-cache/release-il-e50f1da4df10/release-il.json` |
| Release IL (18 core engine/interop/utils projects) | `release_il.py --base main --all` | FAIL (incomplete projects) | `4,312` checked, `2,981` exact, `675` toolset, `262` nat pairs (`259` exact), `98` unfinished, `1,401` missing (`1,521` failures total across 18 projects) | `.mirror-cache/release-il-13277108f0df/release-il.json` |
| Release IL (26 `Efi*` + `Core` + `Plpf` + `OleInterop` projects) | `release_il.py --base main --all` | FAIL (incomplete projects) | `7,240` checked, `34` nat pairs (`31` exact), `49` skipped (`D19` toolset), `Core` `4,898/4,898` PASS | `.mirror-cache/release-il-2402e4774886/release-il.json` |
| Native gate (11 Tier 1+2 engine/numeric DLLs) | `native_gate.py --base main` | **PASS** (no regressions) | `672` ok, `1` unfinished (`Mspcons`), `0` fail | `.mirror-cache/native-gate-3cc6af64c3d9/native.json` |
| Native gate (6 Tier 3 DLLs + `Udata68`) | `native_gate.py --base main` | **PASS** (no regressions) | `4,334` ok, `0` unfinished among checked, `0` fail | `.mirror-cache/native-gate-6a976f37a047/native.json` |
| Mpl interface tests | `python tools/mpl/test_interface_modules.py` | **PASS** | `14/14` interface modules pass audit (`188.8s`) | Live test run |
| Mpl thin module tests | `python tools/mpl/test_thin_modules.py` | **FAIL** at #17 `EfiDiffEQ` | Modules 1–16 pass; #17 `EfiDiffEQ` missing 10 `$$4*` delegate fields (`244.0s`) | Live test run |
| Mpl SymbolicsMacros subset | `python tools/mpl/test_symbolics_macros_subset.py` | **PASS** | Selected macro subset passes (`50.0s`) | Live test run |

Note on `assembly-map.json` lag: `docs/mirror/assembly-map.json` (rev `9ef034caf9`) still reports `status: unconfirmed`, `audit: null` for most units, and lists 17 C++/CLI `Efi*Impl` units as `host: Quire.Efi`, `split: false` even though split `src/Quire.Efi*Impl/*.csproj` placeholder directories and `src/Quire.License.Plpf` already exist on `main` (and `src/Quire.Efi` does not exist).

### 2.2 What Could Not Be Measured Live

1. **19 `vcx=0` C++/CLI `.csproj` placeholders (`Quire.Engine`, `Quire.License.Plpf`, and the 17 non-`vcxproj` `Quire.Efi*Impl` units; i.e., all 20 C++/CLI `Efi*` units except `Efiutl`, `EfidiffeqImpl`, and `EfiimageImpl`):** `release_il.py` measures their C# stub `.csproj` (`q` managed methods + missing `NamedType` methods), not their native `.pdata` / `<Module>` unmanaged STL/template/intrinsic IL methods (which only appear once `MixedMode/*.vcxproj` projects exist). For example, `Quire.EficoreImpl` shows `q=91, miss=3` in `.csproj` mode vs `1,386` raw `MethodDef`s and `32` `.pdata` functions in `eficore_.dll`; `Quire.EfiioImpl` shows `q=92, miss=3` vs `968` `MethodDef`s and `2,487` `.pdata` functions (`553.9 KiB` `.text`).
2. **All 51 Mpl units in the main solution build:** Not passed to `release_il.py` because every `src/Quire.<MplUnit>` holds only generated `[MirrorStub]` C# stubs (`3,767` fields, `3,050` `MethodDef`s in the originals). Mpl parity could only be measured via `tools/mpl/` standalone tests, and because `test_thin_modules.py` aborted on #17 `EfiDiffEQ`, #18 `EfiSymbolicsLabels` was not exercised in that run.
3. **`Quire.Native.Cryptomt` and `Quire.Native.Ucore68` via `native_gate.py`:** `.mirror-cache/toolchain/nasm-3.02` (and `QUIRE_NATIVE_TOOLCHAIN`) is absent in this worktree, so `Cryptomt` (`build_cryptomt.cmd` requires NASM 3.02) could not be gated here; `Quire.Native.Ucore68` targets `<PlatformToolset>v142</PlatformToolset>` (`MSVC 14.24.28314`, [D41](../decisions.md)) and was not gated in the `v145` batch (`.def` has `485/3,106` and `700/5,527` exports respectively).
4. **10 Tier-3 native DLLs without `src/Quire.Native.*` projects:** `Asyncoremt`, `Dlmmgrmt`, `ExitloggerAppSh`, `I18nmt`, `Liappcoremt`, `Licommonmt`, `Limanifestmt`, `Lutilsmt`, `Srvcmgrmt`, and `TeleconUtils` have no `.vcxproj` or `.def` on disk (`native_gate.py` cannot run on them); only PE `.text`, `.pdata`, and export counts from `docs/mirror/native/summary.md` are measurable.
5. **Unmeasured end-to-end runtime execution:** With `Engine.Factory.CreateFactory()` stubbed, `Quire.Mccore12`/`Mcfront12`/`Mcdepman` partially unimplemented, and `Quire.Mpl.Runtime` removed (D43), runtime behavior of Mathcad's calculation loop (especially `.NET 10` removal of cross-AppDomain `CreateInstanceAndUnwrap` used by `Engine.Factory` in `iengine.dll`, and `.maxstack > 48` JIT/verification of emitted Mpl dynamic/static assemblies) could not be executed.

---

## 3. Toolchain & Mpl Module Analysis (`Quire.Mpl`, `Quire.Mpl.Emit`, `Quire.Mpl.Compiler`)

### 3.1 Runtime & Emitter Status

- **`Quire.Mpl` (`mplrun.dll`)**: **COMPLETE** (`2,032/2,032`: `1,867` exact IL bodies, `165` declaration-only, `0` stubs/missing/failures in `release-il-e2dec82d65d2`). Provides `Mpl.Run.*`, `Mcd.*` (`Dim`, `DimVal`, `NumVal`, `MatVal`, `StrVal`), and `ModuleInterfaceAttribute`.
- **`Quire.Mpl.Emit` (`mplasb.dll`)**: **COMPLETE** (`686/686` exact IL bodies in `release-il-e50f1da4df10`, `0` failures). It is an exact mirror of Mathcad's custom `System.Reflection.Emit` PE/IL assembly writer (`mplasb.dll`).

### 3.2 Hard Technical Limits Observed in `Quire.Mpl.Emit` & Mpl Originals

From [lane-quire-mpl-modules.md](lane-quire-mpl-modules.md), [lane-mpl-emit-scout.md](lane-mpl-emit-scout.md), [maxstack-scan-findings.md](maxstack-scan-findings.md), and direct code inspection:

1. **`.maxstack` calculation (`StackDepthCalculator.cs:8,14-17`)**:
   - `_defaultMaxStackDepth = 48`, and `CalculateMaxStackDepth` computes `max(48, CalculateMaxStackDepthOptimistic * 2 + 1)`.
   - Across the 51 original Mpl DLLs (`3,050` methods total), original `.maxstack` is always `>= 48`, and **43 methods exceed 48** (up to **3,015**). Reproducing exact `.maxstack` in `EfiSymbolicsLexer`/`EfiSymbolicsParser`/`McdStaticUnitSystem*` depends on reproducing the original instruction stack shapes rather than clamping at 48.
2. **Unimplemented `OpCodes.Nop` emission (`ILCodeConverter.Members.cs`)**:
   - `git grep OpCodes.Nop src/Quire.Mpl.Emit/` finds `OpCodes.Nop` only as label/exception-block placeholders in `ILGeneratorStore.Members.cs`; `ConvertEmit` does not emit general `nop` instructions.
   - `lane-mpl-emit-scout.md` identified **1 method in `EfiSymbolicsEmitter`** containing **2,356 `nop`s**. (Because `Quire.Mpl.Emit` must stay an exact mirror of `mplasb.dll`, `ConvertEmit` cannot be arbitrarily altered unless `mplasb.dll` itself emits `nop` or the IL consumer handles no-`nop` — check `mplasb.dll` counterpart before modifying).
3. **`OpCodes.Tailcall` (`tail.`) & `OpCodes.Castclass`**:
   - `tools/mpl/Quire.Mpl.Compiler/Program.cs` already emits `OpCodes.Tailcall` (`lines 456, 912, 1387, 1491, 2096, 2881, ...`), and `lane-efi-symbolics-emitter-20261202.md` proved that direct calls on `object`-typed delegate fields in Mathcad Mpl modules do **not** emit `castclass` (`write`, `emitPiecewiseXMLClassic`, etc.); an earlier compiler `OpCodes.Castclass` trial failed inside `Quire.Mpl.Emit.ILCodeConverter.ConvertEmit` and was reverted.
4. **Closure ordinals, `.cctor` delegate caches, and compiler gaps**:
   - `EfiSymbolicsEmitter` `.mpl` (`thin-sources/EfiSymbolicsEmitter.mpl`, 128.5 KiB) achieves `304` exact in `values` audit, with **7 recorded compiler-lowering mismatches** (`checkOutput` try/catch & boxed Boolean, `_preemit` closure setup/recursive tail join + missing `.cctor` `$not_Null_or_hidden_8f028b834`, `omaptok` & `to_format` enum `switch` vs nested tests, `simplifyRealLit` `ldloc.0` vs `ldarg.0`, `destructure_uminus` switch targets/locals, plus dotted alias `$$4v8_8f448d4`).
   - `McdRun.mpl` `.cctor` lacks `check_real` delegate cache (`ldftn/newobj/ldc.i4.2`).
   - `MplPrelude.mpl` `.cctor` / `Update` lack generated delegate fields and `Assign (:=)` fails `MirrorOf` identity.
   - `EfiDiffEQ.mpl` fails `test_thin_modules.py` due to **10 missing `$$4*` closure delegate fields**.

### 3.3 `Quire.Mpl.Compiler` Solution Integration Gap

- **No `.mpl` files are compiled by `build.slnx` or `release_il.py`:** `tools/mpl/Quire.Mpl.Compiler/Program.cs` (4,604 lines) is a standalone tool producing DLLs in `tools/mpl/output/`.
- **Install-directory dependency (`Program.cs:77,273,295,...`):** The compiler hard-loads `Path.Combine(install, "mplrun.dll")` for runtime types (`Mpl.Run.ModuleInterfaceAttribute`, `Mpl.Run.Tag`, etc.) instead of linking against Quire's built `Quire.Mpl.dll`.
- **Coverage across the 51 Mpl modules:**
  - **14 interface-only modules** (`tools/mpl/interface-sources/*.mpl`): `Mpl`, `McdEfi`, and 12 thin Efi interface modules (`EfiAffine`, `EfiBessel`, `EfiData`, `EfiFinance`, `EfiFourier`, `EfiIO`, `EfiImage`, `EfiSignal`, `EfiSixsigma`, `EfiSpecial`, `EfiStatistics`, `EfiWavelets`) — `14/14` pass `test_interface_modules.py`.
  - **24 body/thin modules** (`tools/mpl/thin-sources/*.mpl`): **16** pass `test_thin_modules.py` (`EfiFitting`, `MplUnitSystemSI`, `EfiDebug`, `EfiPlot`, `McdUnitSystem{None,MKS,US,CGS,SI}`, `McdStaticUnitSystem{None,MKS,US,CGS,SI}`, `MplConstants`, `MplPrimitives`); **1** passes a macro subset (`EfiSymbolicsMacros`); **1** fails live (`EfiDiffEQ`, 10 missing delegate fields); **1** was skipped after `#17` failure (`EfiSymbolicsLabels`); **5** are WIP outside `test_thin_modules.py` (`EfiCore`, `EfiGraphics`, `EfiSymbolicsEmitter`, `McdRun`, `MplPrelude`). Note: `tools/mpl/Quire.Mpl.Compiler/examples/Hashtable.mpl` is only an early prototype example.
  - **13 modules with NO `.mpl` source on disk:** `EfiCalculus`, `EfiMatrix`, `EfiSolver`, `EfiSymbolics`, `EfiSymbolicsLexer` (`1,150` methods!), `EfiSymbolicsMap`, `EfiSymbolicsParser` (`229` methods!), `Hashtable`, `McdDynamicEfi` (`120` methods + `1,528` static fields), `McdStaticUnitSystem` (`27` methods + `152` fields), `McdTranslator` (`116` methods), `MplMacro` (`37` methods), `MplSexpr` (`34` methods).

---

## 4. Native Closure Analysis (`native_imports` & Numeric / Creo / Licensing DLLs)

### 4.1 Tier 1 Engine Native Imports (`8` DLLs, `603` Exports, `5,190` `.pdata` Functions)

Directly imported by `Mceng`, `Mccore12`, `Mcfront12`, `Mcdepman`, `Engine`, `Engine.Utl`, `EngutilsMgd`, `Msclr`, `Msgen`, `Mslisp`:

| Project | Orig DLL | Exports (`.def` / Orig) | `native_gate` (`ok` / `unf`) | Orig `.pdata` | Internal Targets (`internal-targets.json`) | Named Blockers |
| --- | --- | --- | --- | ---: | ---: | --- |
| `Quire.Native.Utl` | `utl.dll` | 52 / 100 | 94 / 0 | 479 | 42 | Remaining 48 exports blocked by missing/unverified internal targets, C++ STL/stream/string/mutex/timer/error-table object layouts, `/O2` CFG/target exactness |
| `Quire.Native.Mshex` | `mshex.dll` | **?** / 380 (`18` cpps, `__declspec(dllexport)`) | 113 / 0 | 404 | 12 | `DefaultEnvironment` / `std::map<Signature, Value const*>`, unexported vtable/dispatch targets, D25/D29 `/GL` layout parks (see `native-mshex.md`) |
| `Quire.Native.Mspcons` | `mspcons.dll` | 25 / 28 | 26 / 1 | 53 | 1 | `??_7alloc` vftable slot 0 unfinished; `equals` blocked on RTTI `pstring` descriptor; `tagged::write` parked on D25 (`/GL`) |
| `Quire.Native.Msprolog` | `msprolog.dll` | 6 / 33 | 9 / 0 | 645 | 3 | `??_EProgram` vector deleting dtor, `Ruleset` vftable/ctor/`NewProgram`, `PObjParser` parser/matcher blocked on `mspcons` `pstring`/`alloc` RTTI & unrecovered layouts |
| `Quire.Native.Engutils` | `engutils.dll` | 7 / 18 | 8 / 0 | 146 | 1 | 10 exports parked on LTCG `std::deque`/`std::wstring` (D25), inline jump table in `parse_number`, internal `0x4840`, `mshex` import + D25 `ErrorToString` |
| `Quire.Native.Mcaduser` | `mcaduser.dll` | 5 / 8 | 5 / 0 | 188 | 0 | **3 exports parked (D25/D30)**: `CreateUserErrorMessageTable`, `CreateUserFunction`, `LoadAndRegisterUserEfis` (31 unrecorded internal call targets; Rich header `0x0109` `/GL`, needs D30 linked-mode decision) |
| `Quire.Native.Msmpl` | `msmpl.dll` | 10 / 14 (`8` matched + helpers) | 10 / 0 | 1,753 | 2 | **6 exports blocked** (most notably `NewInterpreter()` 886B) on the entire internal native Mpl parser, lexer, AST, and interpreter engine (~1,750 internal `.pdata` functions!) |
| `Quire.Native.Mctranslator` | `mctranslator.dll` | 3 / 22 | 3 / 0 | 1,522 | 0 | **19 exports blocked** on 5 unexported `ModuleEnv` vtable slots, `ModuleEnv` dict/hash layouts, `Engine::ImportSpec`, `ms::Range<Hex::Error>`, `BindingErrorValue` TLS + `sub_43d40`, and `NewInternTable` (>70 interned literals + `Hex::Names`); `0` entries in `internal-targets.json` |

**Stopgap `.def` -> `lib.exe` technical debt:** Because `Utl`, `Engutils`, `Msmpl`, `Mshex`, `Efiutl` are incomplete, eight C++/CLI/Native `.vcxproj` files pre-link synthetic `.lib` files via `lib.exe /def:...`: `Quire.Mceng` (`UTLLogging.def`), `Quire.Engine.Utl` (`UTLLogging.def`), `Quire.Mslisp` (`UTLLogging.def`), `Quire.Mcdepman` (`NativeUtl.targets` -> `Quire.Native.Utl.def`), `Quire.EngutilsMgd` (`engutils.def`, `utl.def`, `msmpl.def`), `Quire.Msclr` (`mshex.def`), `Quire.Msgen` (`mshex.def`), `Quire.Native.EfistatsciImpl` (`efiutl.def`), plus `Quire.Mcfront12.vcxproj:70-73` falling back to `$(MathcadInstallDir)mcdepman.dll` & `mplrun.dll`. None of these assemblies can actually link and run cleanly together in standalone Quire until real exports replace stopgap `.def`s (except `Internal` targets where permitted by D10).

### 4.2 Tier 2 Numeric, Symbolics, and ICU Native DLLs (`5` DLLs, `3,897` Exports, `31,925` `.pdata` Functions)

| Project | Orig DLL | Exports (`.def` / Orig) | `native_gate` (`ok` / `unf`) | Orig `.pdata` | Build Mode / Named Blockers |
| --- | --- | --- | --- | ---: | --- |
| `Quire.Native.Udata68` | `udata68.dll` | 1 / 1 | **1 / 0** | 31 | **COMPLETE** (WPO=true, ICU 68 data DLL) |
| `Quire.Native.EfisymbolicsUmgd` | `efisymbolics-umgd.dll` | 1 / 4 | 2 / 0 | 296 | `/O2` per-object; `_AxiomEval` exact calling D29-parked `sub_9390`; 3 exports (`_AxiomReinitialize`, `_RequestInterruptAxiom`, `_UnRequestInterruptAxiom`) + Axiom backend (~295 `.pdata` funcs) remain |
| `Quire.Native.EfistatsciImpl` | `efistatsci_.dll` | `__declspec` / 781 | 399 / 0 | 2,482 | **WPO=true (linked mode, D30)** + `efiutl.def` stopgap; of `78` consumer exports imported by `Efiimage`/`Efisignal`/`Efiio`/`Efistatistics` (closure `317` exports in `efistatsci-consumer-path.txt`), only `9` match cleanly while `69` remain blocked on switch jump tables, typed image/matrix kernels, FFT/DCT closures, and `10` internal targets |
| `Quire.Native.Ucore68` | `ucore68.dll` | 485 / 3,106 | *not run here* | 4,143 | **Toolset blocker (D41):** requires `<PlatformToolset>v142</PlatformToolset>` (`MSVC 14.24.28314`) + WPO=true; `2,621` exports/targets remain (ICU 68 C++ open-source upstream build, D39/D41) |
| `Quire.Native.Creo3dfit` | `creo3dfit.dll` | 1 / 5 | 3 / 0 | 18,802 | `mathcad_fitsurface_` + `fit_surface_impl` exact; `internal_fit_surface` parked (D29/D31) and 4 Creo exports deferred per [D31](../decisions.md) (`18,802` `.pdata` functions live behind the full Creo geometry/NURBS core if D31 deferral were ever lifted) |

### 4.3 Tier 3 Creo & Licensing Chain (`17` Native DLLs, `22,953` Exports, `41,472` `.pdata` Functions)

Pulled transitively by `Quire.License.Plpf` and `Quire.Ptc.OleInterop`:
- **7 existing `.vcxproj` projects:** `Rtlcoremt` (`571` `.def` / `1,031` orig, `ng_ok=1,161`, `653` internal targets), `Utfstrmt` (`16/117`, `ng_ok=16`), `Baselibmt` (`1,364/7,642`, `ng_ok=1,186`, blocked on LTCG/STL/loggers/memory allocators), `CoretoolsSh` (`93/2,725`, `ng_ok=93`, blocked on `btkLogManager`/`btkLogger` from `Baselibmt`), `CoreutilsSh` (`432/3,009`, `ng_ok=685`, `253` internal targets), `Xercescmt` (`1,192/7,632`, `ng_ok=1,192`, `6,440` internal targets, open-source Xerces-C++ with WPO=true), and **`Cryptomt` (`700/5,527`, `11,363` `.pdata`, NASM blocker)**: `src/Quire.Native.Cryptomt/build_cryptomt.cmd` requires **NASM 3.02** in `.mirror-cache/toolchain/nasm-3.02` or `QUIRE_NATIVE_TOOLCHAIN` (open-source OpenSSL `libcrypto`, D39/D40).
- **10 uncreated native DLL projects (`0%` started):** `Asyncoremt` (`861` exports / `1,517` `.pdata`), `Dlmmgrmt` (`177` / `342`), `ExitloggerAppSh` (`171` / `497`), `I18nmt` (`262` / `816`), `Liappcoremt` (`8` / `67`), `Licommonmt` (`192` / `398`), `Limanifestmt` (`99` / `535`), `Lutilsmt` (`207` / `525`), `Srvcmgrmt` (`808` / `729`), `TeleconUtils` (`10` / `232`).

---

## 5. Topological Order and Critical Path to a Running Engine

### 5.1 Topological Wave Ordering (DAG over the 127 Closure Units)

Because all circular cross-module references were already resolved in `docs/mirror/assembly-map.json` (zero cycles across all 127 nodes), the closure partitions cleanly into **19 topological waves** (`Wave 1` has 0 intra-closure dependencies; `Wave 19` is `Quire.Mceng`):

- **Wave 1 (14 units):** `Quire.AutomationPrivate` (DONE), `Quire.Core` (DONE, T3), `Quire.Engine.Misc` (DONE), `Quire.Interop.Mathcad` (DONE), `Quire.Interop.VSInterfacesLib` (DONE, T2), `Quire.Mpl.Emit` (DONE), `Quire.Native.Udata68` (DONE, T2), `Quire.Utils` (DONE), `Quire.Native.Mshex`, `Quire.Native.Mspcons`, `Quire.Native.Utl`, `Quire.Native.Cryptomt` (T3), `Quire.Native.Rtlcoremt` (T3), `Quire.Native.Xercescmt` (T3)
- **Wave 2 (8 units):** `Quire.Mpl` (DONE), `Quire.Engine.Utl`, `Quire.Native.Engutils`, `Quire.Native.Mcaduser`, `Quire.Native.Msprolog`, `Quire.Native.EfisymbolicsUmgd` (T2), `Quire.Native.Ucore68` (T2), `Quire.Native.Utfstrmt` (T3)
- **Wave 3 (5 units):** `Quire.Msclr`, `Quire.Msgen`, `Quire.Native.Creo3dfit` (T2), `Quire.Native.Baselibmt` (T3), `Quire.Native.I18nmt` (T3)
- **Wave 4 (3 units):** `Quire.Native.Msmpl`, `Quire.Native.Asyncoremt` (T3), `Quire.Native.CoretoolsSh` (T3)
- **Wave 5 (21 units):** `Quire.MplModule`, `Quire.MplPrelude`, `Quire.MplConstants` (T2), `Quire.MplPrimitives` (T2), `Quire.MplSexpr` (T2), `Quire.McdEfi` (T2), 13 T2 Efi Mpl interfaces (`EfiAffine`, `EfiBessel`, `EfiData`, `EfiDebug`, `EfiFinance`, `EfiFourier`, `EfiIO`, `EfiImage`, `EfiSignal`, `EfiSixsigma`, `EfiSpecial`, `EfiStatistics`, `EfiWavelets`), `Quire.Native.Dlmmgrmt` (T3), `Quire.Ptc.OleInterop` (T3)
- **Wave 6 (8 units):** `Quire.Efiutl`, `Quire.Hashtable`, `Quire.McdRun`, `Quire.MplMacro`, `Quire.McdStaticUnitSystem` (T2), `Quire.MplUnitSystemSI` (T2), `Quire.Native.CoreutilsSh` (T3), `Quire.Native.Srvcmgrmt` (T3)
- **Wave 7 (12 units):** `Quire.EficoreImpl`, `Quire.EfisymbolicsImpl`, `Quire.Native.Mctranslator`, `Quire.EfibesselImpl` (T2), `Quire.EfidebugImpl` (T2), `Quire.EfigraphicsImpl` (T2), `Quire.EfispecialImpl` (T2), `Quire.McdStaticUnitSystem{CGS,None,SI}` (T2), `Quire.Native.EfistatsciImpl` (T2), `Quire.Native.Limanifestmt` (T3)
- **Wave 8 (11 units):** `Quire.EfiSymbolicsLabels`, `Quire.EfiSymbolicsMacros`, `Quire.EfimatrixImpl`, `Quire.EfiCore` (T2), `Quire.EfiGraphics` (T2), `Quire.EfiioCsharp` (T2), `Quire.McdStaticUnitSystem{MKS,US}` (T2), `Quire.McdUnitSystem{CGS,None}` (T2), `Quire.Native.Licommonmt` (T3)
- **Wave 9 (9 units):** `Quire.EfiSymbolicsMap`, `Quire.EfiMatrix` (T2), `Quire.EficalculusImpl` (T2), `Quire.EfidiffeqImpl` (T2), `Quire.EfifourierImpl` (T2), `Quire.EfiioImpl` (T2), `Quire.McdUnitSystemSI` (T2), `Quire.Native.Liappcoremt` (T3), `Quire.Native.Lutilsmt` (T3)
- **Wave 10 (11 units):** `Quire.EfiSymbolicsLexer`, `Quire.EfiCalculus` (T2), `Quire.EfiDiffEQ` (T2), `Quire.EfiimageImpl` (T2), `Quire.EfiplotImpl` (T2), `Quire.EfisignalImpl` (T2), `Quire.EfistatisticsImpl` (T2), `Quire.EfiwaveletsImpl` (T2), `Quire.McdUnitSystem{MKS,US}` (T2), `Quire.Native.TeleconUtils` (T3)
- **Wave 11 (4 units):** `Quire.EfiSymbolicsParser`, `Quire.EfiPlot` (T2), `Quire.EfifittingImpl` (T2), `Quire.Native.ExitloggerAppSh` (T3)
- **Wave 12 (6 units):** `Quire.EfiSymbolicsEmitter`, `Quire.EfiFitting` (T2), `Quire.EfidataImpl` (T2), `Quire.EfifinanceImpl` (T2), `Quire.EfisolverImpl` (T2), `Quire.License.Plpf` (T3)
- **Wave 13 (4 units):** `Quire.Automationmgd` (DONE against `.g.cs`), `Quire.EfiSolver` (T2), `Quire.EfiSymbolics` (T2), `Quire.EfisixsigmaImpl` (T2)
- **Wave 14 (3 units):** `Quire.EngutilsMgd`, `Quire.Componentsmgd` (DONE, T2), `Quire.McdDynamicEfi` (T2)
- **Wave 15 (3 units):** `Quire.Engine`, `Quire.MspconsMgd` (DONE), `Quire.McdTranslator` (T2)
- **Wave 16 (2 units):** `Quire.Mcdepman`, `Quire.Mslisp` (DONE)
- **Wave 17 (1 unit):** `Quire.Mccore12`
- **Wave 18 (1 unit):** `Quire.Mcfront12`
- **Wave 19 (1 unit):** `Quire.Mceng` (DONE at IL gate, blocked at runtime by Waves 1–18)

### 5.2 Critical Path Chains to a Running Engine

**Longest structural DAG path (Length 19, all inside Tier 1):**
```text
W01 Quire.Mpl.Emit [DONE]
 -> W02 Quire.Mpl [DONE]
 -> W03 Quire.Msclr [missing <Module> 320, native strconv/CRT]
 -> W04 Quire.Native.Msmpl [6/14 exports blocked on internal Mpl parser/interpreter]
 -> W05 Quire.MplModule [Mpl; only interface .mpl exists]
 -> W06 Quire.Efiutl [11 stubs, 271 missing, ImcAllocator/Invoke1..10 parked]
 -> W07 Quire.EfisymbolicsImpl [no .vcxproj, 56 stubs + 3 missing]
 -> W08 Quire.EfiSymbolicsLabels [thin-source untested after #17 fail]
 -> W09 Quire.EfiSymbolicsMap [no .mpl source]
 -> W10 Quire.EfiSymbolicsLexer [no .mpl source; 1,150 methods, 326 types]
 -> W11 Quire.EfiSymbolicsParser [no .mpl source; 229 methods]
 -> W12 Quire.EfiSymbolicsEmitter [304/311 in values audit; 7 compiler parks + 2,356-nop method]
 -> W13 Quire.Automationmgd [DONE against stubbed EfiSymbolicsEmitter interface]
 -> W14 Quire.EngutilsMgd [27 <Module> missing]
 -> W15 Quire.Engine [no .vcxproj; 80 stubs, 51 IsLong methods, AppDomain factory unsupported in .NET 10]
 -> W16 Quire.Mcdepman [441 missing, 2 depman stubs, 1 new native diff]
 -> W17 Quire.Mccore12 [289 missing, 2 NamedType missing; blocked on Mctranslator/Mshex/Msmpl/Mcaduser/Engutils/Utl]
 -> W18 Quire.Mcfront12 [77 missing, 3 NodeMap NamedType parked]
 -> W19 Quire.Mceng [DONE 159/159 at IL gate]
```

**Competing Critical / Operational Bottleneck Paths (cannot run a real worksheet without them):**
1. **Engine Execution & Kernel Bring-Up Chain (Tier 1 Core):**
   - `Native.{Utl, Mshex, Mspcons, Msprolog, Engutils, Mcaduser, Msmpl, Mctranslator}` + `Engine.Utl` (`2` native diffs) + `EngutilsMgd` + `Msclr`/`Msgen` -> `Engine` (`iengine.dll`: requires `MixedMode/*.vcxproj` + design decision replacing `AppDomain.CreateInstanceAndUnwrap` for .NET 10) -> `Mcdepman` -> `Mccore12` -> `Mcfront12` -> `Mceng`.
   - Even for basic non-symbolic worksheet evaluation, `Mccore12` dynamically invokes **`McdRun`**, **`McdTranslator`**, **`MplPrelude`**, **`MplMacro`**, **`Hashtable`**, and the **`McdUnitSystem*`/`McdStaticUnitSystem*`** Mpl modules at runtime (`LoadLibrary`/`Assembly.Load`).
2. **Numeric / Solver / Graph Efi Critical Chain (Length 14):**
   - `Efiutl` -> `EficoreImpl` -> `EfimatrixImpl` -> `EfifourierImpl` -> `EfiimageImpl` -> `EfifittingImpl` -> `EfidataImpl` / `EfisolverImpl` -> `EfisixsigmaImpl` -> `McdDynamicEfi` (plus `Native.EfistatsciImpl`, `Native.Ucore68`, `Native.Creo3dfit`, and non-mirrored `mkl_intel_thread.2` / `knitro1510`).
3. **Host Licensing & Embedded Object Critical Chain (Tier 3, Length 12):**
   - `Native.Rtlcoremt` -> `Native.Utfstrmt` -> `Native.Baselibmt` -> `Native.{Asyncoremt, Dlmmgrmt, Srvcmgrmt, Limanifestmt, Licommonmt, Lutilsmt, TeleconUtils, ExitloggerAppSh}` (plus `Cryptomt` + `Xercescmt`) -> `Quire.License.Plpf` (`vcx=0`, `31` stubs, `3,488` `.pdata` functions).

### 5.3 Practical Staged Bring-Up Order

- **Stage 0 (Toolchain Unlock — Prerequisite):** Integrate `Quire.Mpl.Compiler` into MSBuild/`src/` (removing the Mathcad-install `mplrun.dll` load dependency); fix the compiler lowering blockers (`EfiDiffEQ` delegate fields, `.cctor` delegate caches, `switch` vs nested checks, `.maxstack` / `nop` handling); add `MixedMode/*.vcxproj` scaffolding for `Quire.Engine` (`+ AppDomain` replacement decision) and the 17 `vcx=0` `Efi*Impl` assemblies; decide D30 (`/GL` linked mode) for `Mcaduser`, `Mspcons`, `Mshex`, `Engutils`; provision NASM 3.02 and MSVC `v142` (`14.24.28314`) on agents touching `Cryptomt`/`Ucore68`.
- **Stage 1 (Minimal Boot & Dependency/Translation Core):** Complete Tier 1 Waves 1–4 natives (`Utl`, `Mshex`, `Mspcons`, `Msprolog`, `Engutils`, `Mcaduser`, `Msmpl`) and managed (`Engine.Utl`, `Msclr`, `Msgen`), then `MplModule`/`MplPrelude`/`MplMacro`/`Hashtable`/`McdRun`, `Mctranslator` + `McdTranslator`, `EngutilsMgd`, `Engine`, `Mcdepman`, `Mccore12`, `Mcfront12`.
- **Stage 2 (Units, Numeric `Efi*`, Solvers, Symbolics):** Complete the remaining `McdUnitSystem*`/`McdStaticUnitSystem*`/`McdDynamicEfi` Mpl modules, `Efiutl`, `EfistatsciImpl`, all 20 `Efi*Impl` C++/CLI wrappers, C# residuals (`EfiioCsharp`, `EfiplotImpl`, `EfisixsigmaImpl`), `EfisymbolicsUmgd`, and `EfiSymbolics*`.
- **Stage 3 (Worksheet Host Licensing & Creo Closure):** Complete Tier 3 (`Rtlcoremt` -> `Baselibmt` -> Creo/licensing stack -> `Quire.License.Plpf` + `Quire.Ptc.OleInterop`).

---

## 6. Size Estimate Ranges and Explicit Calibration Assumptions

Because effort scales superlinearly with LTCG/IL-matching friction, size is expressed as **estimated engineering work units (`person-days` at current repo batch throughput, OR estimated remaining LOC / items)** rather than calendar promises, with explicit assumptions:

1. **C# residual stubs (`EfiioCsharp`, `EfiplotImpl`, `EfisixsigmaImpl`):** Measured `1` to `10` methods left, mostly `[MirrorBlocked]` (`IsConst` modopt / Roslyn local slots / stack retention). Assume **0.5–3 person-days each** (`~50–400` LoC), contingent on Roslyn / `IsConst` policy decisions; otherwise `1`–`2` batch turns if unblocked.
2. **Mpl modules (`51` total):** Split into compiler integration + 13 unauthored `.mpl` files + finishing 6 WIP `.mpl` files (`EfiDiffEQ`, `EfiCore`, `EfiGraphics`, `EfiSymbolicsEmitter`, `McdRun`, `MplPrelude`).
   - *Compiler & MSBuild integration (`Quire.Mpl.Compiler` + `Quire.Mpl.Emit` edge cases):* **8–18 person-days** assuming existing `Program.cs` (4,604 LoC) handles most AST/pattern constructs and needs ~800–2,000 LoC for MSBuild integration, `.cctor` delegate caches, `switch` lowering, and `EfiDiffEQ`/closure capture ordering (re-authoring from scratch without fixing compiler gaps would instead be `>3x`).
   - *Unit authoring per Mpl module:* Small interface/constants/unit-system modules (`3–30` `MethodDef`s) take **0.25–1 person-day** (`~50–300` `.mpl` lines) once the compiler accepts them; medium modules (`McdTranslator` `116` `mdM`, `McdDynamicEfi` `120` `mdM` + `1,528` fields, `EfiSymbolics` `88` `mdM`, `EfiSymbolicsParser` `229` `mdM`) take **2–8 person-days** each (`~400–2,500` LoC); `EfiSymbolicsLexer` (`1,150` `mdM`, `326` types, `471` fields) takes **8–20 person-days** (`~3,000–6,000` `.mpl` LoC, unless table-driven generator scripts reconstruct lexer state machines from the reference).
3. **C++/CLI Mixed-Mode (`vcx=1` with partial progress):** `Mcdepman`, `Mccore12`, `Mcfront12`, `EngutilsMgd`, `Msclr`, `Msgen`, `Efiutl`, `EfidiffeqImpl`, `EfiimageImpl`, `Ptc.OleInterop`, `Engine.Utl`. Assume **~10–25 exact C++/CLI methods per person-day** for custom classes, and **faster/bulk unlock once shared STL/CRT `<Module>` headers and `.def` dependencies match**, except where blocked by MSVC 19.51 `/O2` IL shapes (`GC.KeepAlive`, constructor `Object::.ctor` ordering, `IsLong`, `/GL` D25).
4. **C++/CLI Unconverted (`vcx=0`: `Quire.Engine`, `Quire.License.Plpf`, and `17` `Efi*Impl`):** Each needs `MixedMode/*.vcxproj` setup + C# ref-assembly shims + hand-written C++/CLI `.cpp` (and for `Efi*Impl`, mirroring both thin managed wrappers and underlying native/C++ templated functor implementations reflected in `.pdata` and `mdM`). Assume **2–4 person-days** for small/thin wrappers (`EfidebugImpl`, `EfigraphicsImpl`, `EficalculusImpl`, `EfifinanceImpl`, `Engine` + AppDomain fix), **5–15 person-days** for medium numeric modules (`150–600` `mdM`, `140–500` `.pdata`), and **15–40+ person-days** for heavy template/native `Efi*Impl` (`EficoreImpl` `1,386` `mdM`, `EfistatisticsImpl` `1,506` `mdM`, `EfibesselImpl` `974` `mdM`, `EfiioImpl` `968` `mdM` / `2,487` `.pdata`, `License.Plpf` `3,488` `.pdata`).
5. **Native DLLs:** Calibrated on live lane velocity (`Utl`/`Mshex`/`Rtlcoremt`/`Baselibmt`/`EfistatsciImpl`) where matched clean leaves average **10–40 functions/day** while non-leaf templated/STL/parser code with unrecorded `internal-targets.json` entries averages **2–8 functions/day** (and LTCG `/GL` D25 functions are blocked outright unless D30 linked mode applies). Open-source upstream DLLs (`Ucore68`, `Cryptomt`, `Xercescmt`) assume upstream build adaptation (**3–15 person-days** once toolchain D41/NASM is attached), whereas proprietary parsers/engines (`Msmpl` `1,753` `.pdata`, `Mctranslator` `1,522` `.pdata`, `Creo3dfit` `18,802` `.pdata` if un-deferred) assume **50–150+ person-days** for deep internal components.

---

## 7. Complete Transitive Assembly Inventory (All 127 Units + External Binaries)

Columns:
- **Wave**: Topological wave (`W01`–`W19`) within the 127-unit DAG
- **Proj? / vcx?**: `dir` (`src/<Unit>` exists), `vcx` (`.vcxproj` exists)
- **Measured Counts**: Live `release_il.py` (`q` Quire checked methods = `exact` + `decl` + `stub` + `bad` + other, `miss` unpaired Mathcad members), live `native_gate.py` (`ng_ok` / `ng_unf`), or `tools/mpl/` status + PE counts (`mdM` raw `MethodDef`s, `exp` exports, `.pdata` functions)

### 7.1 Tier 1 — Static Closure of `Quire.Engine` + `Quire.Mceng` (`41` Units: `10` Complete, `31` Incomplete)

| Wave | Project (`src/...`) | Orig DLL | Lang | vcx | Measured Status Counts | Complete? | Named Blocker(s) | Size Est. Range & Assumption |
| --- | --- | --- | --- | :-: | --- | :-: | --- | --- |
| W01 | `Quire.AutomationPrivate` | `interop.mathcadautomationprivate.dll` | C# | 0 | `51/51` decl (`0` fail) | **Yes** | None | 0 (done) |
| W01 | `Quire.Engine.Misc` | `mcmisc.dll` | C# | 0 | `131/131` exact (`0` fail) | **Yes** | None | 0 (done) |
| W01 | `Quire.Interop.Mathcad` | `interop.mathcad.dll` | C# | 0 | `523/523` (`43` ex + `480` decl, `0` fail) | **Yes** | None | 0 (done) |
| W01 | `Quire.Mpl.Emit` | `mplasb.dll` | C# | 0 | `686/686` exact (`0` fail) | **Yes** | Compiler-only `Castclass`/`Nop` gaps are in `Quire.Mpl.Compiler`/caller needs | 0 (gate done); 0–2d if `Nop` audit confirms `mplasb` needs an edge |
| W01 | `Quire.Utils` | `utilsmgd.dll` | C# | 0 | `42/42` (`37` ex + `5` decl, `0` fail) | **Yes** | None | 0 (done) |
| W01 | `Quire.Native.Mshex` | `mshex.dll` | Native | 1 | `113` ok / `0` unf (`102/380` exp; `404` `.pdata`, `12` targets) | No | `std::map<Signature, Value*>`, `DefaultEnvironment`, unexported vtable targets, D25 `/GL` layout | 15–35d (278 exp / ~290 `.pdata`; assumes D29/D30 resolves `/GL` parks) |
| W01 | `Quire.Native.Mspcons` | `mspcons.dll` | Native | 1 | `26` ok / `1` unf (`25/28` `.def` exp; `53` `.pdata`, `1` target) | No | `??_7alloc` slot 0 unfinished; `equals` blocked on RTTI `pstring`; `tagged::write` parked D25 (`/GL`) | 2–5d (3 exp / ~27 `.pdata`; needs D29/D30 for `tagged::write`) |
| W01 | `Quire.Native.Utl` | `utl.dll` | Native | 1 | `94` ok / `0` unf (`52/100` `.def` exp; `479` `.pdata`, `42` targets) | No | Remaining 48 exports blocked by STL/timer/log/error-table layouts & internal call targets | 15–35d (48 exp / ~385 `.pdata`; mid-tier native C++) |
| W02 | `Quire.Mpl` | `mplrun.dll` | C# | 0 | `2,032/2,032` (`1,867` ex + `165` decl, `0` fail) | **Yes** | None (note: `Quire.Mpl.Compiler` loads install's copy instead of this DLL) | 0 (done) |
| W02 | `Quire.Engine.Utl` | `utl-mgd.dll` | C++/CLI | 1 | `370` checked: `346` ex + `18` decl + `6` nat shape ok, `2` native fail | No | 2 `<Module>` native bodies fail: `__std_mismatch_2` (`1` unverified target) and `new` (data length `16` vs `80`); links `UTLLogging.def` stopgap | 1–3d (`2` native CRT/STL mismatches + removing `.def` stopgap once `Native.Utl` lands) |
| W02 | `Quire.Native.Engutils` | `engutils.dll` | Native | 1 | `8` ok / `0` unf (`7/18` `.def` exp; `146` `.pdata`, `1` target) | No | 10 exports parked on LTCG `std::deque`/`wstring` (D25), `parse_number` jump table, `0x4840`, `mshex` import + D25 `ErrorToString` | 4–12d (11 exp / ~138 `.pdata`; gated by D25/D30) |
| W02 | `Quire.Native.Mcaduser` | `mcaduser.dll` | Native | 1 | `5` ok / `0` unf (`5/8` `.def` exp; `188` `.pdata`, `0` targets) | No | 3 exports parked (`CreateUserErrorMessageTable`, `CreateUserFunction`, `LoadAndRegisterUserEfis`): 31 unrecorded internal targets + Rich `0x0109` `/GL` (D25/D30) | 5–12d if D30 `/GL` linked mode is enabled (~180 `.pdata`); parked otherwise |
| W02 | `Quire.Native.Msprolog` | `msprolog.dll` | Native | 1 | `9` ok / `0` unf (`6/33` `.def` exp; `645` `.pdata`, `3` targets) | No | `??_EProgram` deleting dtor, `Ruleset` vftable/`NewProgram`, `PObjParser` matcher needing `Mspcons` `pstring`/`alloc` | 20–45d (27 exp / ~636 `.pdata`; parser/ruleset heavy) |
| W03 | `Quire.Msclr` | `msclr.dll` | C++/CLI | 1 | `100` q (`95` ex + `3` decl + `2` nat ok), `0` stub, **`320` miss** (`194` `<Module>` IL + `126` `<Module>` nat) | No | `0 NamedType` missing; blocked by native `strconv` (173B vs 380B), `<Module>` CRT `new`/`delete[]`, and `mshex.def` stopgap | 8–18d (320 `<Module>` CRT/STL helpers once `Native.Mshex` + CRT policies settle) |
| W03 | `Quire.Msgen` | `msgen.dll` | C++/CLI | 1 | `466` q (`451` ex + `6` decl + `2` nat ok, **`7` stub**), **`244` miss** (`127 NamedType`, `100 <Module> IL`, `17 nat`) | No | `CtxtMod::EndCtxt` `conv.u1`, `gcroot<IlAsm^>` `@Quire@@`, `DataRep`, `MethodClo`, `Ctxt::BegCtxt`/`EndCtxt`, `std::string` CRT `new`/`delete[]`, `mshex.def` stopgap | 12–28d (251 remaining methods across 7 stubs + 127 NamedType + `<Module>`) |
| W04 | `Quire.Native.Msmpl` | `msmpl.dll` | Native | 1 | `10` ok / `0` unf (`8/14` matched, `10/14` `.def`; `1,753` `.pdata`, `2` targets) | No | Remaining 6 exports (`NewInterpreter()` 886B etc.) blocked on internal native Mpl parser/lexer/evaluator (~1,743 `.pdata` internal functions) | 40–90d (complex compiler/interpreter C++ engine + `Mshex`/`Msclr`/`Msgen`) |
| W05 | `Quire.MplModule` | `mpl.dll` | Mpl | 0 | `src`: `20` stubs; `tools/mpl`: `Mpl.mpl` iface PASS (`12` `mdM`) | No | No MSBuild/`release_il` integration for `.mpl`; interface only (no bodies in `thin-sources/`) | 1–2d (12 `mdM`, small runtime/compiler module once compiler integrates) |
| W05 | `Quire.MplPrelude` | `mplprelude.dll` | Mpl | 0 | `src`: `291` stubs; `tools/mpl`: `MplPrelude.mpl` WIP (`152` `mdM`, `43` fields) | No | Compiler `.cctor`/generated delegate fields + `Assign :=` `MirrorOf` identity (`[MirrorBlocked]`); no MSBuild wiring | 3–8d (152 `mdM`, once compiler supports `.cctor` delegates) |
| W06 | `Quire.Efiutl` | `efiutl.dll` | C++/CLI | 1 | `246` q (`172` ex + `44` decl + `2` nat ok, `11` stub, `17` pmiss/other), **`271` miss** (`134 NamedType`, `109 <Module> IL`, `28 nat`) | No | `ImcAllocator::allocate_array`, `MathcadArrayAllocate`, `Function.Invoke1..10`/`Hidden1..10`, `Utl.is_*`/`as_*` MSVC branch/keep-alive diffs (35+ verified parks in `lane-efi-cppcli`) | 18–40d (282+ remaining methods, many hit C++/CLI IL compiler diffs) |
| W06 | `Quire.Hashtable` | `hashtable.dll` | Mpl | 0 | `src`: `38` stubs; `tools/mpl`: example only (`23` `mdM`) | No | No production `.mpl` source in `thin-sources/`; no MSBuild wiring | 1–2d (23 `mdM`) |
| W06 | `Quire.McdRun` | `mcdrun.dll` | Mpl | 0 | `src`: `416` stubs; `tools/mpl`: `McdRun.mpl` WIP (`265` `mdM`, `51` fields) | No | `.cctor` lacks `check_real` delegate cache (`ldftn/newobj/ldc.i4.2`); depends on `Efiutl` (`mdM=265`) | 4–10d (265 `mdM`, once compiler `.cctor` fix lands) |
| W06 | `Quire.MplMacro` | `mplmacro.dll` | Mpl | 0 | `src`: `86` stubs; `tools/mpl`: none (`37` `mdM`, `34` fields) | No | No `.mpl` source yet; no MSBuild wiring | 1–3d (37 `mdM`) |
| W07 | `Quire.EficoreImpl` | `eficore_.dll` | C++/CLI | 0 | `91` q (`91` stubs), `3` miss; orig `1,386` `mdM`, `32` `.pdata` | No | No `MixedMode/*.vcxproj`; heavy C++/CLI templates + Mpl type/value core (`1,386` `mdM`) | 20–45d (high `mdM` count, templated core wrappers) |
| W07 | `Quire.EfisymbolicsImpl` | `efisymbolics_.dll` | C++/CLI | 0 | `60` q (`4` decl, `56` stubs), `3` miss; orig `210` `mdM`, `71` `.pdata` | No | No `MixedMode/*.vcxproj`; wraps `Native.EfisymbolicsUmgd` & Axiom bindings | 5–12d (`MixedMode` scaffold + 210 `mdM` / 71 `.pdata`) |
| W07 | `Quire.Native.Mctranslator` | `mctranslator.dll` | Native | 1 | `3` ok / `0` unf (`3/22` exp; `1,522` `.pdata`, `0` targets) | No | 19 exports blocked: 5 unexported `ModuleEnv` vtable slots, `ImportSpec`, `ModuleEnv` map/hash layouts, TLS `BindingErrorValue`, `NewInternTable` (>70 strings), `0` `internal-targets.json` | 35–80d (19 exports hiding 1,522 `.pdata` internal translation functions) |
| W08 | `Quire.EfiSymbolicsLabels` | `efisymbolicslabels.dll` | Mpl | 0 | `src`: `44` stubs; `tools/mpl`: `EfiSymbolicsLabels.mpl` (`30` `mdM`) | No | Untested in `test_thin_modules.py` run after `#17 EfiDiffEQ` failure; no MSBuild wiring | 0.5–2d (source already written) |
| W08 | `Quire.EfiSymbolicsMacros` | `efisymbolicsmacros.dll` | Mpl | 0 | `src`: `26` stubs; `tools/mpl`: subset test PASS (`23` `mdM`, `22` fields) | No | Partial subset tested only; full module + MSBuild integration pending | 1–2d (source largely authored) |
| W08 | `Quire.EfimatrixImpl` | `efimatrix_.dll` | C++/CLI | 0 | `132` q (`132` stubs), `1` miss; orig `475` `mdM`, `300` `.pdata` | No | No `MixedMode/*.vcxproj`; matrix functors + `oneMKL` (`mkl_intel_thread.2`) imports | 12–28d (`MixedMode` + 475 `mdM` + 300 `.pdata`) |
| W09 | `Quire.EfiSymbolicsMap` | `efisymbolicsmap.dll` | Mpl | 0 | `src`: `43` stubs; `tools/mpl`: none (`27` `mdM`, `18` fields) | No | No `.mpl` source; large static symbolics dispatch map (`44.9 KiB` IL `.text`) | 2–5d (27 `mdM`, map tables) |
| W10 | `Quire.EfiSymbolicsLexer` | `efisymbolicslexer.dll` | Mpl | 0 | `src`: `1,177` stubs; `tools/mpl`: none (`1,150` `mdM`, `326` types, `471` fields) | No | No `.mpl` source; massive state-machine/closure DLL (`121.7 KiB` `.text`); `.maxstack` + compiler integration | 8–20d (1,150 `mdM`; assumes scripted DFA/Mpl recovery) |
| W11 | `Quire.EfiSymbolicsParser` | `efisymbolicsparser.dll` | Mpl | 0 | `src`: `350` stubs; `tools/mpl`: none (`229` `mdM`, `30` types, `127` fields) | No | No `.mpl` source (`151.6 KiB` `.text`); heavy closure/`.maxstack` grammar parser | 5–12d (229 `mdM`) |
| W12 | `Quire.EfiSymbolicsEmitter` | `efisymbolicsemitter.dll` | Mpl | 0 | `src`: `570` stubs; `tools/mpl`: `304/311` values audit (`416` `mdM`, `190` fields) | No | **7 compiler parks** (`checkOutput`, `_preemit`, `omaptok`, `to_format`, `simplifyRealLit`, `destructure_uminus`, `.cctor`), **1 method with `2,356` `nop`s**, `.maxstack > 48`, dotted alias `$$4v8` | 6–15d (compiler lowering fixes + finishing ~105 non-`values` methods) |
| W13 | `Quire.Automationmgd` | `automationmgd.dll` | C# | 0 | `340/340` (`241` ex + `99` decl, `0` fail) | **Yes** | Gate passes against stubbed `EfiSymbolicsEmitter` signatures | 0 (done at IL gate) |
| W14 | `Quire.EngutilsMgd` | `engutils-mgd.dll` | C++/CLI | 1 | `242` q (`233` ex + `9` nat ok), `0` stub, **`27` miss** (`22 <Module> IL`, `5 nat`) | No | `0 NamedType` missing; blocked by `MplUtils` local slot, unported `Native.Engutils`/`Msmpl`/`Utl` helpers, `.def` stopgaps | 2–6d (27 `<Module>` methods + removing `.def` stopgaps) |
| W15 | `Quire.Engine` | `iengine.dll` | C++/CLI | 0 | `136` q (`28` decl ok, `19` decl bad, `80` stub, `3` bad, `7` pmiss), `3` miss; orig `218` `mdM` | No | **No `MixedMode/*.vcxproj`** (`vcx=0`); **51 `IsLong` modopt** methods require C++/CLI; `Engine.Factory.CreateFactory` uses `.NET 10`-unsupported `AppDomain.CreateInstanceAndUnwrap("mceng", "Engine.FactoryImp")`; blocked `Quire.Calculation` callers (`8` `[MirrorBlocked]`) | 4–10d (`MixedMode` scaffold, porting ~111 C++/CLI methods + maintainer AppDomain design decision) |
| W15 | `Quire.MspconsMgd` | `mspcons-mgd.dll` | C++/CLI | 1 | `125/125` (`107` ex + `16` decl + `2` nat ok, `0` fail) | **Yes** | None at IL gate (relies on `EngutilsMgd`) | 0 (done) |
| W16 | `Quire.Mcdepman` | `mcdepman.dll` | C++/CLI | 1 | `390` q (`295` ex + `87` decl + `6` nat ok, `2` stub, `1` nat diff), **`441` miss** (`410 <Module> IL`, `12 nat`, `19 NamedType`) | No | `DepManager.add_dep`/`remove_dep`/`invalidateChains`, callbacks for `PositionBase.Invalidate`, `SafeEvent`/`LabeledDictionary` cross-assembly `gcroot` in MethodAudit, `Position.previous`/`next` RTTI, `<Module>::new` data diff, `NativeUtl.targets` stopgap | 15–35d (remaining `19` `NamedType` + `422` `<Module>` + MethodAudit `gcroot` rule) |
| W16 | `Quire.Mslisp` | `mslisp.dll` | C++/CLI | 1 | `508/508` (`433` ex + `70` decl + `5` nat ok, `0` fail) | **Yes** | Gate passes on `main`; links `UTLLogging.def` stopgap until `Native.Utl` is complete | 0 at IL gate (1d link cleanup once `Native.Utl` lands) |
| W17 | `Quire.Mccore12` | `mccore12.dll` | C++/CLI | 1 | `106` q (`104` ex + `2` nat ok), **`289` miss** (`178 <Module> IL`, `109 <Module> nat`, `2 NamedType`) | No | Core interpreter loop (`mccore.cpp`) + `2 NamedType` + `287 <Module>` blocked on `Native.{Mctranslator, Msmpl, Engutils, Mcaduser, Mshex, Utl}` exports | 20–45d (`289` remaining methods; deeply tied to incomplete native DLLs) |
| W18 | `Quire.Mcfront12` | `mcfront12.dll` | C++/CLI | 1 | `264` q (`245` ex + `13` decl + `6` nat ok), **`77` miss** (`42 <Module> IL`, `32 <Module> nat`, `3 NamedType`) | No | `NodeMap.GetLastCENode`/`NewCENode`/`NewCENodeTopTop` parked (`3 NamedType`); `74 <Module>` + `Mcfront12.vcxproj` Mathcad-install `/FU` fallback for `mcdepman`/`mplrun` | 6–15d (`77` remaining methods once `Mccore12`/`Mcdepman` land) |
| W19 | `Quire.Mceng` | `mceng.dll` | C++/CLI | 1 | `159/159` (`154` ex + `5` nat ok, `0` fail, `0` miss) | **Yes** | Gate complete on `main`; links `UTLLogging.def` stopgap & requires Waves 1–18 at runtime | 0 at IL gate |

---

### 7.2 Tier 2 — Runtime-Loaded Mpl, `Efi*` Numerics, ICU 68, and `Creo3dfit` (`+66` Units: `3` Complete, `63` Incomplete)

#### 7.2.1 Non-Mpl Tier 2 Units (`26` units: `5` C#, `16` C++/CLI, `5` Native)

| Wave | Project (`src/...`) | Orig DLL | Lang | vcx | Measured Status Counts | Complete? | Named Blocker(s) | Size Est. Range & Assumption |
| --- | --- | --- | --- | :-: | --- | :-: | --- | --- |
| W01 | `Quire.Interop.VSInterfacesLib` | `interop.vsinterfaceslib.dll` | C# | 0 | `212/212` decl (`0` fail) | **Yes** | None | 0 (done) |
| W01 | `Quire.Native.Udata68` | `udata68.dll` | Native | 1 | `1` ok / `0` unf (`1/1` exp, `31` `.pdata`) | **Yes** | None (ICU 68 data DLL) | 0 (done) |
| W02 | `Quire.Native.EfisymbolicsUmgd` | `efisymbolics-umgd.dll` | Native | 1 | `2` ok / `0` unf (`1/4` exp, `296` `.pdata`, `1` target) | No | `_AxiomReinitialize`, `_RequestInterruptAxiom`, `_UnRequestInterruptAxiom` + D29-parked `sub_9390` & Axiom CAS/native engine (`296` `.pdata`) | 20–50d (depends on Axiom interface/runtime recovery + D29/D30) |
| W02 | `Quire.Native.Ucore68` | `ucore68.dll` | Native | 1 | `485/3,106` `.def` (`4,143` `.pdata`, `2,621` internal targets); *not gated* | No | Requires `<PlatformToolset>v142</PlatformToolset>` (`MSVC 14.24.28314`, D41) + WPO=true; `2,621` exports/targets remain | 5–15d (ICU 68 open-source build once `v142` 14.24.28314 toolset is wired) |
| W03 | `Quire.Native.Creo3dfit` | `creo3dfit.dll` | Native | 1 | `3` ok / `0` unf (`1/5` exp, `18,802` `.pdata`, `2` targets) | No | `internal_fit_surface` parked (D29/D31); 4 Creo exports deferred by D31 (`18,802` `.pdata` if full DLL were ever un-deferred) | 2–5d under D31 (unparking `internal_fit_surface` with D30), or 100+d if D31 overturned |
| W07 | `Quire.EfibesselImpl` | `efibessel_.dll` | C++/CLI | 0 | `40` q (`40` stubs), `0` miss; orig `974` `mdM`, `191` `.pdata` | No | No `.vcxproj` (`vcx=0`); Bessel special-function templates | 10–25d (`MixedMode` + `974` `mdM` + `191` `.pdata`) |
| W07 | `Quire.EfidebugImpl` | `efidebug_.dll` | C++/CLI | 0 | `4` q (`4` stubs), `0` miss; orig `91` `mdM`, `32` `.pdata` | No | No `.vcxproj` (`vcx=0`) | 1–3d (`MixedMode` + `91` `mdM`) |
| W07 | `Quire.EfigraphicsImpl` | `efigraphics_.dll` | C++/CLI | 0 | `12` q (`12` stubs), `1` miss; orig `158` `mdM`, `39` `.pdata` | No | No `.vcxproj` (`vcx=0`); imports `creo3dfit` | 2–5d (`MixedMode` + `158` `mdM`) |
| W07 | `Quire.EfispecialImpl` | `efispecial_.dll` | C++/CLI | 0 | `18` q (`18` stubs), `0` miss; orig `584` `mdM`, `147` `.pdata` | No | No `.vcxproj` (`vcx=0`); templated special functions | 6–15d (`MixedMode` + `584` `mdM`) |
| W07 | `Quire.Native.EfistatsciImpl` | `efistatsci_.dll` | Native | 1 | `399` ok / `0` unf (`781` exp, `2,482` `.pdata`, `10` targets; WPO=true) | No | Of `78` consumer exports (`317` closure), `69` blocked on jump tables, typed image/matrix kernels, FFT/DCT; uses `efiutl.def` stopgap | 30–70d (~382 remaining exports, `~2,083` `.pdata`, WPO regression sensitivity) |
| W08 | `Quire.EfiioCsharp` | `efiio-csharp.dll` | C# | 0 | `106` q (`105` ex, `1` stub), `0` miss | No | `XL.SetWorksheetContents` (`1` `[MirrorBlocked]` local-slot loop order) | 0.5–1.5d (`1` method) |
| W09 | `Quire.EficalculusImpl` | `eficalculus_.dll` | C++/CLI | 0 | `20` q (`20` stubs), `0` miss; orig `159` `mdM`, `39` `.pdata` | No | No `.vcxproj` (`vcx=0`); needs `Efiutl` | 2–5d (`MixedMode` + `159` `mdM`) |
| W09 | `Quire.EfidiffeqImpl` | `efidiffeq_.dll` | C++/CLI | 1 | `103` q (`100` ex + `2` nat ok, `1` stub, `1` skip), **`251` miss** (`29 NamedType`, `120 <Module> IL`, `102 nat`) | No | `PdeDims` ctor (`Object::.ctor` ordering), `PdeDims.to_int` (`GC.KeepAlive`), `pdeinterp`/`numol_help1` parked; imports `mkl_intel_thread.2` | 12–28d (`252` remaining methods, some blocked by MSVC IL ordering) |
| W09 | `Quire.EfifourierImpl` | `efifourier_.dll` | C++/CLI | 0 | `28` q (`28` stubs), `0` miss; orig `140` `mdM`, `141` `.pdata` | No | No `.vcxproj` (`vcx=0`); imports `mkl_intel_thread.2` | 3–8d (`MixedMode` + `140` `mdM` + `141` `.pdata`) |
| W09 | `Quire.EfiioImpl` | `efiio_.dll` | C++/CLI | 0 | `92` q (`92` stubs), `3` miss; orig `968` `mdM`, **`2,487` `.pdata`** (`553.9 KiB` `.text`) | No | No `.vcxproj` (`vcx=0`); imports `efistatsci_` & external `mfc140u`; huge native parser/IO core (`2,487` `.pdata`) | 35–80d (largest native code payload of any `Efi*Impl` DLL) |
| W10 | `Quire.EfiimageImpl` | `efiimage_.dll` | C++/CLI | 1 | `94` q (`87` ex + `2` nat ok, `5` stub), **`258` miss** (`127 NamedType`, `70 <Module> IL`, `61 nat`) | No | `Image.convolve_correlate`/`dct_`/`binarize_*` wait on `efistatsci_` exports; `258` unpaired | 12–26d (`263` remaining methods, unblocked once `EfistatsciImpl` consumer exports land) |
| W10 | `Quire.EfiplotImpl` | `efiplot_.dll` | C# | 0 | `354` q (`339` ex + `5` decl, `9` stub, `1` bad), `1` miss | No | `9` `[MirrorBlocked]` (`mcabs` `modopt(IsConst)`, iterators/stack retention, lambda ordinal 21), `ContourMain+NeedToTryAgainException..ctor` mismatch, `<try_calc_mt_values>b__18_0` | 2–5d (`11` remaining items, contingent on `IsConst`/Roslyn rules) |
| W10 | `Quire.EfisignalImpl` | `efisignal_.dll` | C++/CLI | 0 | `78` q (`78` stubs), `0` miss; orig `273` `mdM`, `302` `.pdata` | No | No `.vcxproj` (`vcx=0`); depends on `efistatsci_` + `efifourier_` | 6–15d (`MixedMode` + `273` `mdM` + `302` `.pdata`) |
| W10 | `Quire.EfistatisticsImpl` | `efistatistics_.dll` | C++/CLI | 0 | `100` q (`100` stubs), `0` miss; orig `1,506` `mdM`, `415` `.pdata` | No | No `.vcxproj` (`vcx=0`); depends on `efistatsci_` + `efifourier_` | 20–45d (`MixedMode` + `1,506` `mdM` + `415` `.pdata`) |
| W10 | `Quire.EfiwaveletsImpl` | `efiwavelets_.dll` | C++/CLI | 0 | `121` q (`121` stubs), `0` miss; orig `434` `mdM`, `506` `.pdata` | No | No `.vcxproj` (`vcx=0`); depends on `efifourier_` | 10–25d (`MixedMode` + `434` `mdM` + `506` `.pdata`) |
| W11 | `Quire.EfifittingImpl` | `efifitting_.dll` | C++/CLI | 0 | `85` q (`1` decl ok, `3` decl bad, `81` stubs), `3` miss; orig `272` `mdM`, `341` `.pdata` | No | No `.vcxproj` (`vcx=0`); depends on `efimatrix_` | 7–16d (`MixedMode` + `272` `mdM` + `341` `.pdata`) |
| W12 | `Quire.EfidataImpl` | `efidata_.dll` | C++/CLI | 0 | `50` q (`50` stubs), `0` miss; orig `367` `mdM`, `700` `.pdata` | No | No `.vcxproj` (`vcx=0`); depends on `efifitting_` + `efistatistics_` | 12–28d (`MixedMode` + `367` `mdM` + `700` `.pdata`) |
| W12 | `Quire.EfifinanceImpl` | `efifinance_.dll` | C++/CLI | 0 | `26` q (`26` stubs), `1` miss; orig `140` `mdM`, `76` `.pdata` | No | No `.vcxproj` (`vcx=0`) | 2–5d (`MixedMode` + `140` `mdM`) |
| W12 | `Quire.EfisolverImpl` | `efisolver_.dll` | C++/CLI | 0 | `62` q (`62` stubs), `2` miss; orig `249` `mdM`, `39` `.pdata` | No | No `.vcxproj` (`vcx=0`); imports external `knitro1510.dll` (D6) | 4–10d (`MixedMode` + `249` `mdM`) |
| W13 | `Quire.EfisixsigmaImpl` | `efisixsigma_.dll` | C# | 0 | `228` q (`222` ex + `5` decl, `1` stub), `0` miss | No | `DOE.MonteCarlo.Sample_` (`1` `[MirrorBlocked]` stack/slot layout) | 0.5–1.5d (`1` method) |
| W14 | `Quire.Componentsmgd` | `componentsmgd.dll` | C# | 0 | `147/147` (`109` ex + `38` decl, `0` fail) | **Yes** | None | 0 (done) |

#### 7.2.2 Remaining Tier 2 Mpl Units (`40` units, all Language `Mpl`, `vcx=0`, `0` Complete in `src/`)

All 40 Mpl modules below share the common blocker (**not yet wired into MSBuild/`src/`**, where `.csproj` files carry `[MirrorStub]` placeholders), plus per-module compiler/source status:

| Wave | Project (`src/...`) | Orig DLL | Orig `mdM` / `Fields` | `src/` Stubs | `tools/mpl/` State | Named Specific Blockers | Size Est. Range & Assumption |
| --- | --- | --- | --- | ---: | --- | --- | --- |
| W05 | `Quire.EfiAffine` | `efiaffine.dll` | 3 / 0 | 3 | `iface` PASS (`EfiAffine.mpl`) | `interface-sources` only; no body `.mpl` yet | 0.5–1.5d |
| W05 | `Quire.EfiBessel` | `efibessel.dll` | 3 / 0 | 3 | `iface` PASS (`EfiBessel.mpl`) | `interface-sources` only; thin Efi registration wrapper | 0.5–1.5d |
| W05 | `Quire.EfiData` | `efidata.dll` | 3 / 0 | 3 | `iface` PASS (`EfiData.mpl`) | `interface-sources` only | 0.5–1.5d |
| W05 | `Quire.EfiDebug` | `efidebug.dll` | 7 / 0 | 11 | `thin` PASS (`EfiDebug.mpl`, `--mpl`) | MSBuild/`src/` wiring only | 0.25–0.5d |
| W05 | `Quire.EfiFinance` | `efifinance.dll` | 3 / 0 | 3 | `iface` PASS (`EfiFinance.mpl`) | `interface-sources` only | 0.5–1.5d |
| W05 | `Quire.EfiFourier` | `efifourier.dll` | 3 / 0 | 3 | `iface` PASS (`EfiFourier.mpl`) | `interface-sources` only | 0.5–1.5d |
| W05 | `Quire.EfiIO` | `efiio.dll` | 3 / 0 | 3 | `iface` PASS (`EfiIO.mpl`) | `interface-sources` only | 0.5–1.5d |
| W05 | `Quire.EfiImage` | `efiimage.dll` | 3 / 0 | 3 | `iface` PASS (`EfiImage.mpl`) | `interface-sources` only | 0.5–1.5d |
| W05 | `Quire.EfiSignal` | `efisignal.dll` | 3 / 0 | 3 | `iface` PASS (`EfiSignal.mpl`) | `interface-sources` only | 0.5–1.5d |
| W05 | `Quire.EfiSixsigma` | `efisixsigma.dll` | 3 / 0 | 3 | `iface` PASS (`EfiSixsigma.mpl`) | `interface-sources` only | 0.5–1.5d |
| W05 | `Quire.EfiSpecial` | `efispecial.dll` | 3 / 0 | 3 | `iface` PASS (`EfiSpecial.mpl`) | `interface-sources` only | 0.5–1.5d |
| W05 | `Quire.EfiStatistics` | `efistatistics.dll` | 3 / 0 | 3 | `iface` PASS (`EfiStatistics.mpl`) | `interface-sources` only | 0.5–1.5d |
| W05 | `Quire.EfiWavelets` | `efiwavelets.dll` | 3 / 0 | 3 | `iface` PASS (`EfiWavelets.mpl`) | `interface-sources` only | 0.5–1.5d |
| W05 | `Quire.McdEfi` | `mcdefi.dll` | 3 / 0 | 3 | `iface` PASS (`McdEfi.mpl`) | `interface-sources` only (`22.9 KiB` interface table) | 1–2d |
| W05 | `Quire.MplConstants` | `mplconstants.dll` | 3 / 3 | 6 | `thin` PASS (`MplConstants.mpl`) | MSBuild/`src/` wiring only | 0.25d |
| W05 | `Quire.MplPrimitives` | `mplprimitives.dll` | 10 / 0 | 17 | `thin` PASS (`MplPrimitives.mpl`) | MSBuild/`src/` wiring only | 0.25d |
| W05 | `Quire.MplSexpr` | `mplsexpr.dll` | 34 / 19 | 52 | None | No `.mpl` source authored yet | 1–3d |
| W06 | `Quire.McdStaticUnitSystem` | `mcdstaticunitsystem.dll` | 27 / 152 | 203 | None | No `.mpl` source authored yet (`152` unit constants) | 1.5–4d |
| W06 | `Quire.MplUnitSystemSI` | `mplunitsystemsi.dll` | 3 / 60 | 63 | `thin` PASS (`MplUnitSystemSI.mpl`) | MSBuild/`src/` wiring only | 0.25d |
| W07 | `Quire.McdStaticUnitSystemCGS` | `mcdstaticunitsystemcgs.dll` | 13 / 184 | 207 | `thin` PASS (`McdStaticUnitSystemCGS.mpl`) | MSBuild/`src/` wiring only | 0.25d |
| W07 | `Quire.McdStaticUnitSystemNone` | `mcdstaticunitsystemnone.dll` | 4 / 9 | 14 | `thin` PASS (`McdStaticUnitSystemNone.mpl`) | MSBuild/`src/` wiring only | 0.25d |
| W07 | `Quire.McdStaticUnitSystemSI` | `mcdstaticunitsystemsi.dll` | 5 / 229 | 236 | `thin` PASS (`McdStaticUnitSystemSI.mpl`) | MSBuild/`src/` wiring only | 0.25d |
| W08 | `Quire.EfiCore` | `eficore.dll` | 32 / 33 | 92 | `thin` WIP (`EfiCore.mpl`) | Depends on `EficoreImpl` + compiler WIP finishing | 1–3d |
| W08 | `Quire.EfiGraphics` | `efigraphics.dll` | 18 / 10 | 29 | `thin` WIP (`EfiGraphics.mpl`) | Depends on `EfigraphicsImpl` + compiler WIP finishing | 1–2d |
| W08 | `Quire.McdStaticUnitSystemMKS` | `mcdstaticunitsystemmks.dll` | 12 / 1 | 22 | `thin` PASS (`McdStaticUnitSystemMKS.mpl`) | MSBuild/`src/` wiring only | 0.25d |
| W08 | `Quire.McdStaticUnitSystemUS` | `mcdstaticunitsystemus.dll` | 12 / 1 | 22 | `thin` PASS (`McdStaticUnitSystemUS.mpl`) | MSBuild/`src/` wiring only | 0.25d |
| W08 | `Quire.McdUnitSystemCGS` | `mcdunitsystemcgs.dll` | 12 / 188 | 209 | `thin` PASS (`McdUnitSystemCGS.mpl`) | MSBuild/`src/` wiring only | 0.25d |
| W08 | `Quire.McdUnitSystemNone` | `mcdunitsystemnone.dll` | 12 / 9 | 30 | `thin` PASS (`McdUnitSystemNone.mpl`) | MSBuild/`src/` wiring only | 0.25d |
| W09 | `Quire.EfiMatrix` | `efimatrix.dll` | 18 / 9 | 27 | None | No `.mpl` source; awaits `EfimatrixImpl` | 1–2d |
| W09 | `Quire.McdUnitSystemSI` | `mcdunitsystemsi.dll` | 16 / 256 | 266 | `thin` PASS (`McdUnitSystemSI.mpl`) | MSBuild/`src/` wiring only | 0.25d |
| W10 | `Quire.EfiCalculus` | `eficalculus.dll` | 20 / 4 | 41 | None | No `.mpl` source; awaits `EficalculusImpl` | 1–2d |
| W10 | `Quire.EfiDiffEQ` | `efidiffeq.dll` | 15 / 10 | 7 | `thin` **FAIL** (`EfiDiffEQ.mpl`) | Live fail in `test_thin_modules.py`: `10` missing `$$4*` delegate fields | 1–2d |
| W10 | `Quire.McdUnitSystemMKS` | `mcdunitsystemmks.dll` | 4 / 1 | 6 | `thin` PASS (`McdUnitSystemMKS.mpl`) | MSBuild/`src/` wiring only | 0.25d |
| W10 | `Quire.McdUnitSystemUS` | `mcdunitsystemus.dll` | 5 / 1 | 8 | `thin` PASS (`McdUnitSystemUS.mpl`) | MSBuild/`src/` wiring only | 0.25d |
| W11 | `Quire.EfiPlot` | `efiplot.dll` | 9 / 5 | 17 | `thin` PASS (`EfiPlot.mpl`) | MSBuild/`src/` wiring only (runtime awaits `EfiplotImpl`) | 0.25d |
| W12 | `Quire.EfiFitting` | `efifitting.dll` | 4 / 0 | 5 | `thin` PASS (`EfiFitting.mpl`) | MSBuild/`src/` wiring only (runtime awaits `EfifittingImpl`) | 0.25d |
| W13 | `Quire.EfiSolver` | `efisolver.dll` | 28 / 5 | 54 | None | No `.mpl` source; awaits `EfisolverImpl` | 1–3d |
| W13 | `Quire.EfiSymbolics` | `efisymbolics.dll` | 88 / 38 | 157 | None | No `.mpl` source (`45.4 KiB` `.text`); awaits `EfiSymbolicsEmitter` | 2–5d |
| W14 | `Quire.McdDynamicEfi` | `mcddynamicefi.dll` | 120 / 1,528 | 1,730 | None | No `.mpl` source (`180.5 KiB` `.text`, `1,528` Efi function dispatch fields); pulls all Efi modules | 4–10d |
| W15 | `Quire.McdTranslator` | `mcdtranslator.dll` | 116 / 35 | 250 | None | No `.mpl` source (`47.8 KiB` `.text`); expression translator tables/AST | 3–8d |

---

### 7.3 Tier 3 — Worksheet Host, Licensing, and Creo Native Closure (`+20` Units: `1` Complete, `19` Incomplete)

| Wave | Project (`src/...`) | Orig DLL | Lang | vcx / dir | Measured Status Counts | Complete? | Named Blocker(s) | Size Est. Range & Assumption |
| --- | --- | --- | --- | :-: | --- | :-: | --- | --- |
| W01 | `Quire.Core` | `Ptc.Core.dll` | C# | 0 / 1 | `4,898/4,898` (`4,082` ex + `816` decl, `0` fail) | **Yes** | None at IL gate (`0` failures) | 0 (done) |
| W01 | `Quire.Native.Cryptomt` | `cryptomt.dll` | Native | 1 / 1 | `700/5,527` `.def`; `11,363` `.pdata`; *not gated* | No | **NASM 3.02 blocker:** requires `nasm-3.02` in `.mirror-cache/toolchain` or `QUIRE_NATIVE_TOOLCHAIN` + WPO=true (OpenSSL `libcrypto`) | 5–15d (upstream OpenSSL config/build alignment + NASM provisioning) |
| W01 | `Quire.Native.Rtlcoremt` | `rtlcoremt.dll` | Native | 1 / 1 | `1,161` ok / `0` unf (`571/1,031` `.def`, `1,564` `.pdata`, `653` targets) | No | Remaining 460 exports blocked by internal targets & memory/RTTI/allocator structures | 20–45d (460 exports / ~403 `.pdata` remaining) |
| W01 | `Quire.Native.Xercescmt` | `xercescmt.dll` | Native | 1 / 1 | `1,192` ok / `0` unf (`1,192/7,632` `.def`, `5,696` `.pdata`, `6,440` targets) | No | Open-source Xerces-C++ with WPO=true (linked mode); remaining `6,440` exports | 8–20d (upstream Xerces-C++ source alignment under WPO) |
| W02 | `Quire.Native.Utfstrmt` | `utfstrmt.dll` | Native | 1 / 1 | `16` ok / `0` unf (`16/117` `.def`, `343` `.pdata`) | No | Remaining 101 UTF/string exports await `Rtlcoremt` | 5–12d (~101 exp / ~327 `.pdata`) |
| W03 | `Quire.Native.Baselibmt` | `baselibmt.dll` | Native | 1 / 1 | `1,186` ok / `0` unf (`1,364/7,642` `.def`, `5,844` `.pdata`, `25` targets) | No | `6,278+` exports blocked on LTCG/STL/loggers (`btkLogManager`)/allocators & `Rtlcoremt`/`Utfstrmt` | 60–150+d (`5,844` `.pdata` functions, huge Creo base library) |
| W03 | `Quire.Native.I18nmt` | `i18nmt.dll` | Native | **0 / 0** | Unstarted (`262` exp, `816` `.pdata`) | No | No project on disk (`src/Quire.Native.I18nmt` absent) | 12–28d (`816` `.pdata`) |
| W04 | `Quire.Native.Asyncoremt` | `asyncoremt.dll` | Native | **0 / 0** | Unstarted (`861` exp, `1,517` `.pdata`) | No | No project on disk; awaits `Baselibmt` | 25–60d (`1,517` `.pdata`) |
| W04 | `Quire.Native.CoretoolsSh` | `coretools_sh.dll` | Native | 1 / 1 | `93` ok / `0` unf (`93/2,725` `.def`, `6,264` `.pdata`) | No | `btkLogManager`/`btkLogger` blocked on `Baselibmt`; `CsvReader` / `pro_getpid` parked; 2,632 exports left | 70–160+d (`6,264` `.pdata`) |
| W05 | `Quire.Native.Dlmmgrmt` | `dlmmgrmt.dll` | Native | **0 / 0** | Unstarted (`177` exp, `342` `.pdata`) | No | No project on disk | 6–14d (`342` `.pdata`) |
| W05 | `Quire.Ptc.OleInterop` | `Ptc.OleInterop.dll` | C++/CLI | 1 / 1 | `161` q (`115` ex + `8` decl + `2` nat ok, `12` stub, `15` bad, `9` pmiss), `55` miss, `30` skipped | No | 12 `[MirrorBlocked]` (`OleSite` `.cctor`/opt-off `/O2` `calli` spills, `_flags` `IsConst`, `new[]` 68B vs 60B, `Save`/`Load`); depends on `CoretoolsSh` | 8–18d (`12` parks + `55` missing + `15` diffs) |
| W06 | `Quire.Native.CoreutilsSh` | `coreutils_sh.dll` | Native | 1 / 1 | `685` ok / `0` unf (`432/3,009` `.def`, `9,651` `.pdata`, `253` targets) | No | `2,577` exports left; several leaf parks (`is_ugc_inames_disk_format`, `dbmsop_action_type`, adjacent data targets) | 90–200+d (`9,651` `.pdata`, largest Creo utility DLL) |
| W06 | `Quire.Native.Srvcmgrmt` | `srvcmgrmt.dll` | Native | **0 / 0** | Unstarted (`808` exp, `729` `.pdata`) | No | No project on disk | 15–35d (`729` `.pdata`) |
| W07 | `Quire.Native.Limanifestmt` | `limanifestmt.dll` | Native | **0 / 0** | Unstarted (`99` exp, `535` `.pdata`) | No | No project on disk; awaits `Xercescmt` | 10–24d (`535` `.pdata`) |
| W08 | `Quire.Native.Licommonmt` | `licommonmt.dll` | Native | **0 / 0** | Unstarted (`192` exp, `398` `.pdata`) | No | No project on disk | 8–18d (`398` `.pdata`) |
| W09 | `Quire.Native.Liappcoremt` | `liappcoremt.dll` | Native | **0 / 0** | Unstarted (`8` exp, `67` `.pdata`) | No | No project on disk | 1.5–4d (`67` `.pdata`) |
| W09 | `Quire.Native.Lutilsmt` | `lutilsmt.dll` | Native | **0 / 0** | Unstarted (`207` exp, `525` `.pdata`) | No | No project on disk | 10–22d (`525` `.pdata`) |
| W10 | `Quire.Native.TeleconUtils` | `telecon_utils.dll` | Native | **0 / 0** | Unstarted (`10` exp, `232` `.pdata`) | No | No project on disk | 4–10d (`232` `.pdata`) |
| W11 | `Quire.Native.ExitloggerAppSh` | `exitlogger_app_sh.dll` | Native | **0 / 0** | Unstarted (`171` exp, `497` `.pdata`) | No | No project on disk; awaits `Cryptomt` + `CoreutilsSh` | 10–22d (`497` `.pdata`) |
| W12 | `Quire.License.Plpf` | `Ptc.License.Plpf.dll` | C++/CLI | **0 / 1** | `31` q (`31` stubs), `1` miss; orig `219` `mdM`, `3,488` `.pdata` | No | **No `.vcxproj`** (`vcx=0`); `LicenseImpl` `.cctor` calls native `cu_UnIndent` + `std::string` globals; imports 11 Tier-3 native DLLs (`ExitloggerAppSh` .. `Rtlcoremt`) | 25–60d (`MixedMode` + `219` `mdM` + `3,488` `.pdata` + full Tier-3 native link) |

---

### 7.4 External Non-Mirrored Binaries Referenced by Engine/Numerics (`not_mirrored`)

These 8 binaries appear in `native_imports` of Tier 1–3 assemblies and are redistributables or licensed third-party engines ([D6](../decisions.md)) supplied at runtime rather than mirrored in `src/`:
- **MSVC / .NET C++/CLI Runtime (all C++/CLI + Native):** `Ijwhost.dll`, `vcruntime140.dll`, `vcruntime140_1.dll`, `msvcp140.dll`, `vcomp140.dll` (`Creo3dfit`), `mfc140u.dll` (`EfiioImpl`).
- **Math/Solver Redistributables ([D6](../decisions.md)):** `mkl_intel_thread.2.dll` (Intel oneMKL, imported by `EfidiffeqImpl`, `EfifourierImpl`, `EfimatrixImpl`) and `knitro1510.dll` (Artelys Knitro, imported by `EfisolverImpl`).

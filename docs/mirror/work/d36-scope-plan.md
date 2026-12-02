# D38 scope plan: licensing, Creo platform and chart binaries

- Task: Orca `task_54e7eda8fc3c` (scoping only). Branch `feature/haiku-d36-scope`, based on `main` at `b675d931a`.
- Install: `C:\Program Files\PTC\Mathcad Prime 12.0.1.0` (408 DLL/EXE files). Read-only.
- Method: PE headers, import tables and export tables read directly; `ilspycmd -l c` / `-il` for the two managed
  assemblies; `docs/mirror/assembly-map.json`, `Rules.cs`, `NativeInventory.cs`, `AssemblyMap.cs`, `Emit.cs`,
  `type-map.csv` and `original-build-paths.md` read from the repo. No MirrorGen emit, no tool edits, no Release build,
  no IL or native comparison. Counts marked `~` are approximate (class counts for natives come from decorated export
  names).

## 1. Inventory of binaries not yet mirrored

### 1a. Managed and C++/CLI

| Assembly | Original language | Size | Types / methods | Depends on (Mathcad side) | Depended on by |
|---|---|---:|---|---|---|
| `Ptc.License.Plpf.dll` | C++/CLI (`/clr`, `ijwhost`) | 1,475,568 B | 1 authored class `PtcLicensePlpf.LicenseImpl`: 32 methods (several are C++/CLI marshalling stubs), 5 fields, implements `Ptc.Core` `ILicenseProvider`. About 4 Mathcad-named types in all; ~49 more are CRT/RTTI/`vc.cppcli` artefacts. `<Module>` has 173 methods, mostly CRT and compiler helpers (PTC-authored: `msg_cb`, `DevAssert`). | `Ptc.Core` (`Quire.Core`, 54 refs). Native: 15 Creo platform DLLs (direct: `liappcoremt`, `licommonmt`, `lutilsmt`, `dlmmgrmt`, `asyncoremt`, `baselibmt`, `rtlcoremt`, `coretools_sh`, `coreutils_sh`, `exitlogger_app_sh`; transitive: `telecon_utils`, `i18nmt`, `utfstrmt`, `srvcmgrmt`, `limanifestmt`). Also OSS: `cryptomt` (OpenSSL), `xercescmt` (Xerces), `ucore68`/`udata68` (ICU). | `Quire` (MathcadPrime.dll): `SpiritMainWindow.EnsureLicenseManagerInstance` does `newobj LicenseImpl` (`App.cs:57`, `SpiritMainWindow.Ordered.cs:222`; stub at `:268`). `LicenseWizard.Model.NetworkInterfaces` cctor also news it. |
| `LicenseWizard.dll` | C# (ILONLY, .NET 10, WPF, WCF) | 133,616 B | 100 IL classes including nested: ~35 authored (372 methods, 227 fields); 62 WCF proxy/contract classes (415 methods, svcutil-style); 2 WPF XAML helpers; 1 `Properties.Settings`. 10 satellite cultures. | `Ptc.Core` (115 refs), `Ptc.License.Plpf` (1 ref, `NetworkInterfaces` cctor, so this is a build dependency too), `System.ServiceModel.Http`/`Primitives` (MIT, dotnet/wcf), `PresentationFramework`/`Core`, `WindowsBase`, `System.Xaml`, `System.Management`, `System.Net.NetworkInformation`, `System.Security.Cryptography`. `LicenseWizard.deps.json` also lists NSubstitute and Castle.Core; the IL has no reference to either, so do not carry them over. | Not statically referenced by any Mathcad assembly. `Ptc.Core` `LicenseManager` starts it with `Process.Start("LicenseWizard.exe")` (`Ptc.Core.il:131754` in the local mirror cache), and `MathcadPrime` calls `LaunchLicenseWizardAtStartupIfNeeded`. |
| `LicenseWizard.exe` | Native .NET app host (`apphost.pdb`, `original-build-paths.md:166`) | 188,912 B | 0 exports; host for the DLL | `LicenseWizard.dll` | Launched by `Ptc.Core` |

### 1b. Native PTC DLLs (no CLR; outside the IL gate, D10)

Exports are from the PE export tables. C++ = decorated names; C = undecorated.

| DLL | Size | Exports (C++ / C) | PTC native imports | Used by |
|---|---:|---|---|---|
| `rtlcoremt` | 416 KB | 1,031 (335 / 696) | none (leaf) | everything below |
| `utfstrmt` | 94 KB | 117 (8 / 109) | `rtlcoremt` | `baselibmt`, `limanifestmt`, `i18nmt`, `coretools_sh` |
| `baselibmt` | 1.9 MB | 7,642 (6,970 / 672) | `utfstrmt`, `rtlcoremt` | most of the chain |
| `asyncoremt` | 528 KB | 861 (816 / 45) | `baselibmt`, `rtlcoremt` | `dlmmgrmt`, `srvcmgrmt`, `licommonmt`, `lutilsmt`, `liappcoremt`, `coreutils_sh` |
| `dlmmgrmt` | 165 KB | 177 (175 / 2) | `asyncoremt`, `baselibmt`, `rtlcoremt` | `srvcmgrmt`, `licommonmt`, `lutilsmt`, `liappcoremt`, `coreutils_sh` |
| `srvcmgrmt` | 316 KB | 808 (806 / 2) | `dlmmgrmt`, `asyncoremt`, `baselibmt`, `rtlcoremt` | `licommonmt`, `lutilsmt`, `liappcoremt` |
| `i18nmt` | 308 KB | 262 (58 / 204) | `utfstrmt`, `rtlcoremt`, ICU `ucore68` | `licommonmt`, `limanifestmt`, `coretools_sh`, `coreutils_sh` |
| `limanifestmt` | 185 KB | 99 (97 / 2) | `xercescmt` (Xerces, OSS), `srvcmgrmt`, `i18nmt`, `dlmmgrmt`, `baselibmt`, `utfstrmt`, `rtlcoremt` | `licommonmt` |
| `licommonmt` | 175 KB | 192 (177 / 15) | `limanifestmt`, `srvcmgrmt`, `i18nmt`, `dlmmgrmt`, `asyncoremt`, `baselibmt`, `rtlcoremt` | `liappcoremt`, `lutilsmt`, `exitlogger_app_sh`, Plpf |
| `lutilsmt` | 206 KB | 207 (207 / 0) | `licommonmt`, `srvcmgrmt`, `dlmmgrmt`, `asyncoremt`, `baselibmt`, `rtlcoremt` | `telecon_utils`, `exitlogger_app_sh`, Plpf |
| `telecon_utils` | 83 KB | 10 (10 / 0) | `lutilsmt`, `dlmmgrmt`, `baselibmt`, `rtlcoremt` | `exitlogger_app_sh` |
| `liappcoremt` | 35 KB | 8 (0 / 8) | `licommonmt`, `srvcmgrmt`, `dlmmgrmt`, `asyncoremt`, `baselibmt`, `rtlcoremt` | Plpf (direct) |
| `coretools_sh` | 1.58 MB | 2,725 (171 / 2,554) | `baselibmt`, `i18nmt`, `utfstrmt`, `rtlcoremt` | `Ptc.OleInterop` (mirrored already, D34), `coreutils_sh`, `exitlogger_app_sh`, `libui_sh`, `ic_sh`, Plpf |
| `coreutils_sh` | 3.3 MB | 3,009 (156 / 2,853) | `coretools_sh`, `dlmmgrmt`, `asyncoremt`, `baselibmt`, `i18nmt`, `utfstrmt`, `rtlcoremt` | `exitlogger_app_sh`, `libui_sh`, Plpf |
| `exitlogger_app_sh` | 241 KB | 171 (10 / 161) | `coreutils_sh`, `coretools_sh`, `telecon_utils`, `lutilsmt`, `cryptomt` (OpenSSL, OSS), `licommonmt`, `dlmmgrmt`, `asyncoremt`, `baselibmt`, `rtlcoremt` | Plpf |
| `prod_dcu.exe` | 52.8 MB | 94 exports (3 / 91), an EXE | Windows DLLs only; embeds Xerces XAL strings | No static or string reference from any Mathcad assembly. Usage string `prod_dcu product [-flag]`, writes `PTCHostID`. |

Totals: the 15 DLLs export 17,319 symbols (9,996 C++, 7,323 C), which matches the ~17,300 in `scope.md` §1.4.
Plpf's import closure covers all 15 DLLs.

### 1c. `chartappole_sh/` folder (55 files)

| Group | Files | Notes |
|---|---|---|
| Chart OLE server | `chartappole_sh.dll` (12.9 MB, 2 exports) | Used at run time through COM: `Ptc.Core` `OleUtils` `_chartAppOlePrime*Guid` tables; `Ptc.Controls.ExcelComponent` references `ChartAppLib.IChartAppOLE`. Not a static import, so the map's "Used by: None" is wrong. |
| Chart UI and image | `libui_sh` (4.1 MB, 486 C exports), `ic_sh` (409 KB, 221), `unifilesmt` (417 KB, 1,400 exports, 1,284 C++), `i18nxmt` (21 KB, 4) | PTC-authored. `ic_sh` imports the image libraries below. |
| Image libraries, PTC-built, open source | `libgifmt` (49 exports), `libjpegmt` (167), `libpngmt` (251, libpng 1.6.58), `libtiffmt` (201), `zlib-ngmt` (89) | OSS (scope §1.2 says dependency). |
| ICU 68, OSS | `ucore68` (3,106 exports), `udata68` (1), `ui18n68` (6,265) | Also present at root (`ucore68`, `udata68`). `creo3dfit.dll` imports root `ucore68`. |
| Commercial third party | `chartdir70.dll` (3.7 MB, 957 C exports) | ChartDirector ("Redistribute License" strings). Cannot be mirrored as PTC code; needs a substitute decision. |
| Duplicate PTC platform builds | `asyncoremt`, `baselibmt`, `coretools_sh`, `coreutils_sh`, `dlmmgrmt`, `i18nmt`, `rtlcoremt`, `utfstrmt` | Same export names as the root copies, but different bytes (`rtlcoremt` differs in 69,661 bytes; `baselibmt` in 580,533). PDB paths point to another build tree (`advapps\TK-2`). Need a variant rule. |
| Resource-only DLLs | 33 under `chartappole_sh/resources/` (locales of `chartl10n`, `chartapp`, `uitools`, `pro_default`) | Win32 resource DLLs, not code. Need a non-IL rule. |

### 1d. Closure binaries that are not PTC code (currently "not needed")

| Binary | What it is | Why it matters now |
|---|---|---|
| `cryptomt.dll` (5,527 exports) | OpenSSL (PTC-built) | In `exitlogger_app_sh`'s import closure, so in Plpf's. Current "not needed: .NET crypto" does not hold for exact native parity. |
| `xercescmt.dll` (7,632 exports) | Xerces-C 3.3 | In `limanifestmt`'s closure. |
| `ucore68`, `udata68`, `ui18n68` | ICU 68 | In `i18nmt`'s closure. |
| The five image libraries above | OSS | In `ic_sh`'s closure. |

### 1e. Existing docs and tools that disagree with the install (fix in the same landing)

- `scope.md` §1 lists 26 `deferred: licensing` rows. `type-map.csv` has zero `deferred` rows. Those 26 are `missing`, phase 3, in `Ptc.Core`.
- `decisions.md` D20 table and line 123, and `scope.md` §1.3-1.4, still say Plpf and OleInterop are deferred. D38 supersedes them.
- Project naming mismatch for `Ptc.OleInterop`: `Rules.ProjectFor` (`Rules.cs:261`) gives `Quire.OleInterop`. The real project is `src/Quire.Ptc.OleInterop`, with `source-layout.json` keyed on that name. `assembly-map.json` lists unit `Quire.OleInterop` (split false, scope "deferred / out of scope"), so the map names a project that does not exist.
- `assembly-map.md` "Used by: None" for `chartappole_sh` is wrong (COM activation, see 1c). `ucore68` is "not needed" in `NotMirrored`, but `creo3dfit` imports it.
- D38 names 9 native DLLs. The goal in the same paragraph ("every binary") and `scope.md` §1.4 cover all 15 Creo DLLs plus `prod_dcu`. This plan treats all of them as in scope.

## 2. Shared-tool changes (maintainer; none made here)

Each item names the file and line.

1. **Remove deferral.** `Rules.cs:115` (`IsDeferredAssembly`) is used at `AssemblyMap.cs:43,53` and `Emit.cs:69`. Delete the method and its callers, or return false.
2. **NotMirrored.** `Rules.cs:125-126` (chart folder and `CreoPlatform`), `:132` (`licensewizard`, `ptc.license.plpf`). Delete those arms. Add reasons for: (a) variant copies, `chartappole_sh/<name>` where `<name>` is a root native, e.g. "variant build of <name> (D38)"; (b) resource-only DLLs under `chartappole_sh/resources/`; (c) whatever the maintainer decides for the OSS and commercial items in §4. Without these, `AssemblyMap` reports "unclassified".
3. **Language table.** `Rules.cs:219-237`. Add `LicenseWizard` to the `CSharp` group. Today it has no language rule, so `LanguageOf` throws. `Ptc.License.Plpf` is already in `CppCli` (`:226`). Add the 15 Creo DLLs and `prod_dcu` to `Native` (`:236`), with names as in the `Assemblies` table.
4. **Project names.** `Rules.cs:255-261`.
   - `Ptc.License.Plpf` → `Quire.License.Plpf` by the default `ptc.` arm. No override needed.
   - `LicenseWizard` → `Quire.LicenseWizard` by the default arm, once it is in the table.
   - `Ptc.OleInterop`: pick one. Rename `src/Quire.Ptc.OleInterop` to `src/Quire.OleInterop` and remove its `source-layout.json` key, or add an explicit arm. Either way the map must agree with the folder.
5. **Native names.** `Rules.cs:206` (`NativeAssemblyName`) keeps underscores: `Coretools_sh`, `Exitlogger_app_sh`, `Telecon_utils`, `Prod_dcu`. Proposed rule: split on `_` as well, keeping the trailing-`_` → `Impl` rule for `efistatsci_`. That gives `CoretoolsSh`, `ExitloggerAppSh`, `TeleconUtils`, `ProdDcu`. No collisions found.
6. **Native inventory.** `NativeInventory.cs:18-19` hard-codes 11 DLLs. Add the 15 Creo DLLs and `prod_dcu.exe`, or they are missing from `docs/mirror/native/exports.txt` and `summary.md`.
7. **type-map.csv.** No generator exists, and the rows are reviewed by hand. Add:
   - `Ptc.License.Plpf.dll`: about 4 `missing` rows (LicenseImpl and the other Mathcad-named types) and about 49 `c++ artefact` rows. Phase 3 is a suggestion.
   - `LicenseWizard.dll`: about 100 rows. About 36 `missing` (authored), 62 WCF rows as `generated by WCF svcutil`, 2 as `generated by the WPF XAML compiler` (existing precedent), 1 as `generated by the Visual Studio settings designer`. The `generated by` prefix already maps to `Disposition.Generated` (`Rules.cs:91`), so no code change.
   - Native DLLs get no CSV rows, consistent with the existing natives.
8. **Minimal per-assembly emit: not available.** `MirrorGen emit` (`Program.cs:37`, `Emit.Run`) loads every CSV assembly and rewrites all `Generated/` trees. `tools/validation/mirror_regenerate.py` runs the whole tree and is documented as maintainer-only. A per-assembly emit needs an `--assembly <name>[,...]` filter in `Emit.Generate` that limits `mapper.Types` and the projects written. Read-only checks that are usable now: `MirrorGen scope-diff`, `MirrorGen names` (`Emit.Generate` only, writes nothing), `MirrorGen assembly-map`.
9. **Regenerate the planning map.** `tools/validation/assembly_map.py` runs `MirrorGen assembly-map` (read-only on the install) and rewrites `assembly-map.md`/`.json`. Run it after items 1-4, not an emit.
10. **Project layout.**
    - Plpf (C++/CLI): follow the `Quire.Ptc.OleInterop` pattern, a `.csproj` wrapper plus `MixedMode/<name>.vcxproj`. `production_projects` looks for `.csproj` (`release_il.py`), so a bare `.vcxproj` would fall outside the IL gate.
    - Natives: plain `.vcxproj` plus `.def`, as `Quire.Native.Creo3dfit`. `native_gate.native_projects` looks for that.
    - `LicenseWizard`: a C# project with `AssemblyName` `LicenseWizard` and an app host like `Quire` (`MathcadPrime.exe`). Check `src/Quire/*.csproj` for the exact pattern.
    - Satellites (10 cultures of `LicenseWizard`): Quire-authored resources, no project.
11. **Host wiring.** `src/Quire/Mirrored/SpiritMainWindow.Ordered.cs:268` (`EnsureLicenseManagerInstance`) can be implemented once `Quire.License.Plpf` exists. The `Quire` project then needs a `ProjectReference` to it. That is a `Quire` host change, so it belongs to the host owner.

## 3. Order and assignments

Dependency order: `rtlcoremt` → `utfstrmt` → `baselibmt` → `asyncoremt` → `dlmmgrmt` → `srvcmgrmt` → `i18nmt` → `limanifestmt` → `licommonmt` → `lutilsmt` → `telecon_utils` → `liappcoremt`. Separately: `coretools_sh` → `coreutils_sh` → `exitlogger_app_sh`. Then `Ptc.License.Plpf` → `LicenseWizard`. Chart: `libui_sh`, `ic_sh`, `unifilesmt`, `i18nxmt`, `chartappole_sh.dll` after the core natives, then the chart variant copies. `prod_dcu` is independent.

| Order | Lane | Assemblies | Language | Blocked by | Exports or size |
|---|---|---|---|---|---|
| 0 | M (maintainer) | §2 items 1-11 | tools, docs | none | n/a |
| 0 | D (decisions) | §4 questions | n/a | none | n/a |
| 1 | N1 | `rtlcoremt`, `utfstrmt` | native | none | 1,148 exports |
| 1 | N2 | `baselibmt` | native | N1 | 7,642 exports (the largest) |
| 2 | N3 | `asyncoremt`, `dlmmgrmt`, `srvcmgrmt`, `telecon_utils` | native | N1, N2 | 1,856 exports |
| 2 | N4 | `i18nmt`, `limanifestmt`, `licommonmt`, `lutilsmt`, `liappcoremt` | native | N2, N3, D (Xerces, ICU) | 768 exports |
| 3 | N5a | `coretools_sh` | native | N2, N4 (`i18nmt`), D (ICU) | 2,725 exports |
| 3 | N5b | `coreutils_sh`, `exitlogger_app_sh` | native | N5a, D (OpenSSL) | 3,180 exports |
| 4 | C1 | `Ptc.License.Plpf` (C++/CLI) | C++/CLI | N1-N5b, or D20 stopgap import libraries if the maintainer allows them for the IL gate | 1 class, 32 methods |
| 5 | C2 | `LicenseWizard` (C#), `LicenseWizard.exe`, satellites | C# | C1 (project reference) | 372 authored methods, 415 WCF methods |
| 4 | X1 | `chartappole_sh.dll`, `libui_sh`, `ic_sh`, `unifilesmt`, `i18nxmt` | native | N5a, N5b, D (image libraries, ChartDirector) | ~2,113 exports |
| 5 | X2 | 8 chart variant copies and 33 resource DLLs | native, resources | X1, variant rule | 8 variant builds |
| 6 | P1 | `prod_dcu.exe` | native EXE | D (purpose and scope) | 94 exports, 52.8 MB |

Notes: C1 can start early on the managed side if the maintainer accepts stopgap import libraries (D20). The assembly map
currently says a stopgap does not make a unit available, so that rule needs to be settled first. The OSS items (§1d and
the image libraries) are not a worker lane unless the decision below makes them one.

## 4. Decisions needed

1. **OSS in the closure.** `cryptomt` (OpenSSL), `xercescmt` (Xerces), `ucore68`/`udata68`/`ui18n68` (ICU), and the image libraries (`libgif`, `libjpeg`, `libpng`, `libtiff`, `zlib-ng`). Recommendation: treat them as dependencies pinned to the shipped versions (scope §1.2), not as mirrored code, and say so in `NotMirrored`. Mirroring them exactly would mean mirroring OpenSSL, Xerces and ICU.
2. **ChartDirector** (`chartdir70.dll`, commercial). Recommendation: substitute, or drop from chart rendering. It is not mirrored as PTC code.
3. **`prod_dcu.exe`.** Confirm whether it is in scope. No Mathcad assembly references it. Recommendation: mirror last, if at all, after the user says how it is launched.
4. **Chart duplicates** (8 platform DLLs and 1 ICU set that differ from root copies at the byte level). Recommendation: root copies are canonical. Mirror chart copies as separate variant projects after the root copies pass.
5. **Stopgap import libraries for C1.** Recommendation: allow them for the Plpf IL gate only, and say so in `assembly-map`, so C1 does not wait on all 15 DLLs.
6. **Native project names with underscores** (§2 item 5). Recommendation: the proposed PascalCase rule.

## 5. Next steps

- Maintainer lands §2 items 1-6 and 9 first, then item 7 for Plpf and LicenseWizard rows. Item 8 is a prerequisite for any worker that needs a per-assembly emit.
- Lanes N1-N2 can start as soon as the user says so. They need no shared-tool change beyond items 3 and 6.
- Nothing here changes `Generated/` or the IL/native gates. This plan only proposes the work.

# Scope: LicenseWizard.exe native host under D38 and the native gate

- Owner: Orca worker `task_1e395605a8d1` (session `dfa60d25-e1f0-4119-b7b9-7044f8fd2208`), coordinator `fdd6235e-0c22-404c-a221-3b766724035d`.
- Branch: `feature/agy-lwexe-scope`, from `main` (`7ca43fe77`). Scoping only: this doc is the only change. No `src/` or `tools/` files were edited, and no original binaries, IL, or decompiled code are committed (D15).
- Target inspected: `C:\Program Files\PTC\Mathcad Prime 12.0.1.0\LicenseWizard.exe` (188,912 bytes; SHA-256 `c757424b5c106c5bf145f21ddf8c163703ad70073e0529ca0c0fbe9f1cbee2e1`), compared against `MathcadPrime.exe` (187,888 bytes; SHA-256 `c7c9e48d56579a6473653e14a689147455441e9dc7abcb4c9a8b11e6f58ac3ae`) and the sibling `LicenseWizard.*` files in the install.

## Short answer

`LicenseWizard.exe` is **not** a custom C++ launcher or C++/CLI assembly: it is the stock **.NET 10.0.11 standalone `apphost.exe`** (`dotnet/runtime` commit `e2f47b0110ed922f21a1522da67279133ce28f32`), customized only by the .NET SDK `HostWriter` (patching `LicenseWizard.dll` into `.data` and replacing `.rsrc`) plus PTC's Authenticode signature. Its `.text` section is **byte-for-byte identical** (`0` diffs across all 99,328 raw bytes) to `MathcadPrime.exe`.

Under `third_party/native-dependencies.md` (D40), `.NET` runtime hosts (`ijwhost`, `apphost`) are vendor-built binaries used as shipped rather than rebuilt from source, matching `MathcadPrime.exe`'s classification in `Rules.NotMirrored` (`"app host: built with the Quire project"`). Attempting to mirror it as a separate `Quire.Native.LicenseWizard` `.vcxproj` under `tools/validation/native_gate.py` hits six concrete blockers, including an unpinned Microsoft CI linker (`14.44` build `35228` vs D19 `36246` / D41 `28314`), zero exports, and `.dll`-only gate assumptions.

---

## 1. What kind of binary it is

**Plain native .NET 10 standalone apphost (`apphost.exe`)**, compiled as x64 PE32+ Windows GUI.

Measured PE evidence (`tools/validation/native_bytes.py` `PeImage`, `tools/validation/release_il.py` `rich_builds`, and direct PE header/section/string parsing):

- **PE headers:** Machine `0x8664` (x64), Characteristics `0x22` (`EXECUTABLE_IMAGE | LARGE_ADDRESS_AWARE`), Subsystem `2` (Windows GUI), `DllCharacteristics` `0xc160`, Linker `14.44`, Timestamp `1784872960`, EntryPoint RVA `0x13ba0` (`wWinMainCRTStartup`).
- **CLR Directory (`DataDirectory[14]`):** `(0, 0)` — no CLR header or managed metadata (not C++/CLI).
- **Export Directory (`DataDirectory[0]`):** `(0, 0)` — `0` exports. Not listed in `docs/mirror/native/exports.txt` or `docs/mirror/native/internal-targets.json`.
- **Other Data Directories:** Import `0x256ac` (260 B), Resource `0x2c000` (17,292 B), Exception `.pdata` `0x29000` (5,316 B), Security/Authenticode `0x2b800` (10,736 B, `PTC Inc.`), BaseReloc `0x2b000` (828 B), Debug `0x21f80` (112 B), TLS `0x22180` (40 B), LoadConfig `0x21e40` (320 B), IAT `0x1a000` (1,096 B).
- **Sections (6):**
  - `.text` (`VA 0x1000`, `VSize 0x183bc`, `Raw 0x400`, `RawSize 0x18400`, `0x60000020`)
  - `.rdata` (`VA 0x1a000`, `VSize 0xc5fe`, `Raw 0x18800`, `RawSize 0xc600`, `0x40000040`)
  - `.data` (`VA 0x27000`, `VSize 0x1a40`, `Raw 0x24e00`, `RawSize 0xc00`, `0xc0000040`)
  - `.pdata` (`VA 0x29000`, `VSize 0x14c4`, `Raw 0x25a00`, `RawSize 0x1600`, `0x40000040`)
  - `.reloc` (`VA 0x2b000`, `VSize 0x33c`, `Raw 0x27000`, `RawSize 0x400`, `0x42000040`)
  - `.rsrc` (`VA 0x2c000`, `VSize 0x438c`, `Raw 0x27400`, `RawSize 0x4400`, `0x40000040`)
- **Debug Directory & Rich Header:**
  - CodeView `RSDS` PDB: `D:\a\_work\1\s\src\runtime\artifacts\obj\win-x64.Release\corehost\apphost\standalone\apphost.pdb` (GUID `e2ac36a6-5541-49c6-a940-6bdde00684ed`, age `1`; also recorded in `docs/mirror/original-build-paths.md:166`).
  - Rich header `(product, build)` pairs: `(259, 35207)`, `(260, 35207)`, `(261, 35207)`, `(147, 30729)`, `(257, 33145)`, `(1, 0)`, `(265, 35228)`, `(258, 35228)` — MSVC linker product `258` build `35228` (VS 2022 17.14 / MSVC 14.44). Local SDK `apphost.exe` copies show the same `35207`/`30729`/`33145` compiler entries with incrementing linker builds (`10.0.4` -> `35220`, `10.0.8` -> `35225`, `10.0.15` -> `35229`).
- **Strings:** UTF-16LE `App host version: 10.0.11`, `10.0.11 @Commit: e2f47b0110ed922f21a1522da67279133ce28f32`, `hostfxr.dll`, `DOTNET_ROOT`, `DOTNET_DISABLE_GUI_ERRORS`, `https://aka.ms/dotnet/app-launch-failed`; ASCII `hostfxr_main_bundle_startupinfo`, `hostfxr_main_startupinfo`, `hostfxr_main`, `hostfxr_set_error_writer`; patched app path `LicenseWizard.dll\0` at file offset `0x25160` (RVA `0x27360` in `.data`).
- **Comparison with `MathcadPrime.exe`:** Identical timestamp (`1784872960`), Rich header, CodeView PDB/GUID, import table, and **`0` differing bytes in `.text`**. Before `.rsrc` (`0x27400`), only 26 bytes differ: 10 PE header bytes (reflecting `.rsrc` size `0x438c` vs `0x3e38`, image size, and checksum) and the 16-byte app-path slot at `0x25160` (`LicenseWizard.d` + `l` vs `MathcadPrime.dl` + `\0`).

---

## 2. Imports

`LicenseWizard.exe` imports **125 symbols across 12 DLLs** — exclusively Windows system DLLs and Universal CRT API-set forwarders:

| DLL | Count | Imported symbols |
|---|---:|---|
| `KERNEL32.dll` | 58 | `TlsFree`, `CreateActCtxW`, `ActivateActCtx`, `GetLastError`, `FindResourceW`, `GetWindowsDirectoryW`, `GetProcAddress`, `GetModuleHandleW`, `FreeLibrary`, `LoadLibraryExW`, `FindFirstFileExW`, `EnterCriticalSection`, `GetFullPathNameW`, `FindNextFileW`, `GetCurrentProcess`, `GetStdHandle`, `GetModuleHandleExW`, `GetModuleFileNameW`, `LeaveCriticalSection`, `GetEnvironmentVariableW`, `FindClose`, `GetFileAttributesW`, `MultiByteToWideChar`, `GetConsoleMode`, `GetFileAttributesExW`, `LoadLibraryA`, `WriteConsoleW`, `DeleteCriticalSection`, `WideCharToMultiByte`, `IsWow64Process`, `OutputDebugStringW`, `GetCurrentProcessId`, `TlsSetValue`, `TlsGetValue`, `TlsAlloc`, `InitializeCriticalSectionAndSpinCount`, `SetLastError`, `RaiseException`, `RtlPcToFileHeader`, `RtlUnwindEx`, `InitializeSListHead`, `IsDebuggerPresent`, `IsProcessorFeaturePresent`, `TerminateProcess`, `SetUnhandledExceptionFilter`, `UnhandledExceptionFilter`, `RtlVirtualUnwind`, `RtlLookupFunctionEntry`, `RtlCaptureContext`, `GetStringTypeW`, `SwitchToThread`, `GetCurrentThreadId`, `InitializeCriticalSectionEx`, `EncodePointer`, `DecodePointer`, `LCMapStringEx`, `QueryPerformanceCounter`, `GetSystemTimeAsFileTime` |
| `ADVAPI32.dll` | 6 | `RegCloseKey`, `ReportEventW`, `RegisterEventSourceW`, `RegOpenKeyExW`, `RegGetValueW`, `DeregisterEventSource` |
| `SHELL32.dll` | 1 | `ShellExecuteW` |
| `USER32.dll` | 1 | `MessageBoxW` |
| `api-ms-win-crt-runtime-l1-1-0.dll` | 21 | `terminate`, `_register_thread_local_exe_atexit_callback`, `_c_exit`, `__p___wargv`, `__p___argc`, `_exit`, `exit`, `_initterm_e`, `_errno`, `_initterm`, `_get_initial_wide_environment`, `_initialize_wide_environment`, `_configure_wide_argv`, `_set_app_type`, `_seh_filter_exe`, `_cexit`, `_crt_atexit`, `_register_onexit_function`, `_initialize_onexit_table`, `abort`, `_invoke_watson` |
| `api-ms-win-crt-stdio-l1-1-0.dll` | 10 | `__stdio_common_vfwprintf`, `__p__commode`, `fputwc`, `__acrt_iob_func`, `__stdio_common_vswprintf`, `_set_fmode`, `_wfsopen`, `fflush`, `setvbuf`, `__stdio_common_vsnwprintf_s` |
| `api-ms-win-crt-locale-l1-1-0.dll` | 10 | `_create_locale`, `___mb_cur_max_func`, `___lc_codepage_func`, `___lc_locale_name_func`, `__pctype_func`, `_configthreadlocale`, `setlocale`, `_lock_locales`, `_free_locale`, `_unlock_locales` |
| `api-ms-win-crt-string-l1-1-0.dll` | 7 | `strlen`, `strcmp`, `wcsncmp`, `toupper`, `strcpy_s`, `_wcsdup`, `wcsnlen` |
| `api-ms-win-crt-heap-l1-1-0.dll` | 5 | `_set_new_mode`, `calloc`, `malloc`, `free`, `_callnewh` |
| `api-ms-win-crt-time-l1-1-0.dll` | 3 | `_time64`, `_gmtime64_s`, `wcsftime` |
| `api-ms-win-crt-convert-l1-1-0.dll` | 2 | `_wtoi`, `wcstoul` |
| `api-ms-win-crt-math-l1-1-0.dll` | 1 | `__setusermatherr` |

- **Creo / PTC DLLs (`liappcoremt`, `baselibmt`, `rtlcoremt`, etc.):** **None (`0` imports).** Creo licensing DLLs only load after managed `LicenseWizard.dll` invokes `Ptc.License.Plpf.dll`.
- **`.NET` `hostfxr.dll` / `hostpolicy.dll`:** **Not statically imported.** `LicenseWizard.exe` resolves `hostfxr.dll` dynamically via `LoadLibraryExW` + `GetProcAddress` (`hostfxr_main_bundle_startupinfo`, `hostfxr_main_startupinfo`, `hostfxr_main`, `hostfxr_set_error_writer`), and `hostfxr.dll` loads `hostpolicy.dll` and CoreCLR.

---

## 3. Relationship to `LicenseWizard.*` companion files

| File | Size | Relationship to `LicenseWizard.exe` |
|---|---:|---|
| `LicenseWizard.dll` | 133,616 B | Target managed assembly (`ILONLY`, `EntryPointToken 0x06000020`, `LicenseWizard.App.Main`). Its relative filename `"LicenseWizard.dll"` is patched into `LicenseWizard.exe`'s `.data` buffer at `0x25160` (RVA `0x27360`, loaded via `lea r14, [0x140027360]` at RVA `0x2557`). Its `VS_VERSION_INFO` (`InternalName`/`OriginalFilename`: `LicenseWizard.dll`, version `12.0.1.0`), icon group `32512` (4 icon entries), and Win32 manifest are embedded into `LicenseWizard.exe`'s `.rsrc`. |
| `LicenseWizard.runtimeconfig.json` | 519 B | Read by `hostfxr.dll` after `LicenseWizard.exe` locates and invokes it. Specifies `tfm: "net10.0"`, frameworks `Microsoft.NETCore.App` `10.0.0` and `Microsoft.WindowsDesktop.App` `10.0.0`, and three `configProperties` (`MetadataUpdater.IsSupported=false`, `EnableUnsafeBinaryFormatterSerialization=false`, `CSWINRT_USE_WINDOWS_UI_XAML_PROJECTIONS=false`). |
| `LicenseWizard.deps.json` | 9,007 B | Read by `hostpolicy.dll` (loaded by `hostfxr.dll`) to construct the TPA/dependency resolution map for `LicenseWizard/1.0.0` (`Ptc.Core`, `Ptc.License.Plpf`, `System.Management`, `System.ServiceModel.Http`/`Primitives`, `en-US/LicenseWizard.resources.dll`, and transitive entries). |
| `LicenseWizard.dll.config` | 2,560 B | **Not read by `LicenseWizard.exe` or `hostfxr.dll`.** Standard `.NET` XML configuration (`<system.serviceModel>` endpoints `LicenseServicePort` and `PtcAccountServicePort`, plus `<runtime><gcAllowVeryLargeObjects enabled="true"/></runtime>`) consumed in-process by `System.Configuration` / WCF clients inside `LicenseWizard.dll`. |

---

## 4. Native gate treatment, project layout, toolset, and `Rules.cs` / `type-map.csv`

### How `tools/validation/native_gate.py` treats native projects today

1. **Discovery (`native_projects`, `native_gate.py:69-72`):** Scans `src/` for `<P>.vcxproj` with no `<P>.csproj`. Existing `src/Quire.Native.*` projects (e.g. `Quire.Native.Creo3dfit`, `Quire.Native.Utl`, `Quire.Native.EfistatsciImpl`) are `<ConfigurationType>DynamicLibrary</ConfigurationType>` DLLs paired with a `.def` export file.
2. **Original lookup (`original_dll`, `native_gate.py:75-81`):** Looks up `u['name'] == project` in `docs/mirror/assembly-map.json` `units[]` and reads `u['original']['file']`. Today `LicenseWizard.exe` is **not** a unit in `assembly-map.json` (it sits at lines 14612-14617 as a non-unit entry `"file": "LicenseWizard.exe"`, `"treatment": "pending: LicenseWizard native host, mirrored under D38"`), so `native_gate.py` fails closed.
3. **Build & `.dll`-only validation (`build`, `native_gate.py:90-113`):** Runs MSBuild (`Release|x64`) and globs **`out.glob('*.dll')`**:
   - In linked mode (`WholeProgramOptimization=true`, D30), `len(dlls) != 1` raises `RuntimeError` immediately for an EXE project (`ConfigurationType=Application`), and `scan_linked` (`native_gate.py:164-176`) iterates only `c.image.exports` — which is **empty (`0` exports)** for `LicenseWizard.exe`, so linked mode would verify `0` functions.
   - In per-object mode (`WholeProgramOptimization=false`), `dlls` is empty so the `msvc_mismatch` check on outputs is silently skipped, and `native_bytes.compare_object` (`native_bytes.py:738-818`) rejects any external function not in `image.exports` (`0`) or `docs/mirror/native/internal-targets.json` (`0` entries for `LicenseWizard.exe`) with `"not an export of the original"`.

### Project name, layout, and toolset

- **If modeled as a native mirror project:** Under `Rules.ProjectFor` (`Rules.cs:279-280`), a `Language.Native` unit maps to `Quire.Native.<Name>` -> `Quire.Native.LicenseWizard`, laid out as `src/Quire.Native.LicenseWizard/Quire.Native.LicenseWizard.vcxproj` (`ConfigurationType=Application`, `SubSystem=Windows`). However, `"licensewizard"` is already mapped to the C# project `Quire.LicenseWizard` in `Rules.Assemblies` (`Rules.cs:216`) and `Rules.ProjectFor` (`Rules.cs:261`), and `Rules.NativeFile` (`Rules.cs:195-196`) + `AssemblyMap.cs:77` append `.dll` for all `Language.Native` units.
- **If modeled like `MathcadPrime.exe` (consistent with D40):** `third_party/native-dependencies.md:53-55` classifies `.NET` runtime hosts (`ijwhost`, `apphost`) as vendor-built binaries **used as shipped, not rebuilt**. Under that model, `Quire.LicenseWizard.csproj` (already created, currently a `net10.0` `Library` referencing `System.ServiceModel.*`, `System.Management`, and `Quire.License.Plpf`) sets `<OutputType>WinExe</OutputType>` (once `Quire.License.Plpf` exists and runtime packaging is wired) so the .NET SDK emits `Quire.LicenseWizard.exe` (`apphost.exe`), without a `Quire.Native.*` project. Note `src/Quire/Quire.csproj` currently keeps `<OutputType>Library</OutputType>` for IL validation.
- **Toolset (D19 vs D41):**
  - `native_gate.py:47` restricts `LEGACY_TOOLSET` (`MSVC 14.24.28314`, VS 2019 16.4, D41) exclusively to `{'Quire.Native.Ucore68', 'Quire.Native.Udata68', 'Quire.Native.Ui18n68'}`.
  - Every other native project uses the pinned D19 toolset (`MSVC 19.51.36246`, VS 2026 18.6.2), and `msvc_mismatch` (`release_il.py:813-822`) fails any binary whose Rich header linker build != `36246` or has any tool build `> 36246`.
  - `LicenseWizard.exe`'s Rich header uses **linker build `35228`** (VS 2022 17.14 / MSVC 14.44, from Microsoft's .NET 10.0.11 `dotnet/runtime` CI), matching neither D19 (`36246`) nor D41 (`28314`).

### `docs/mirror/type-map.csv` and `Rules.cs` `NotMirrored` changes

- **`docs/mirror/type-map.csv`:** No changes needed. `LicenseWizard.exe` has no CLR metadata; the 100 managed types of `LicenseWizard.dll` are already mapped in `type-map.csv` (lines 8274+).
- **`tools/Quire.Tools.MirrorGen/Rules.cs` line 129:** Currently reads:
  `"licensewizard" when path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) => "pending: LicenseWizard native host, mirrored under D38",`
  - **Option A (align with `MathcadPrime.exe` at `Rules.cs:130` and D40):** Change line 129 to `"app host: built with the Quire.LicenseWizard project"` (or `"dependency: .NET apphost (D40)"`), then regenerate `assembly-map.md`/`.json`.
  - **Option B (native `.vcxproj` mirror under D38):** Remove line 129, disambiguate `"licensewizard"` (C# `.dll`) vs `"licensewizard.exe"` (Native) in `Rules.Assemblies`, `Rules.ProjectFor`, `Rules.NativeFile`, and `AssemblyMap.cs`, add `.exe` + entry-point/no-export support to `native_gate.py` / `native_linked.py` / `native_bytes.py`, and regenerate `assembly-map.json`/`.md`.

---

## 5. Estimated size (function count and triviality)

Measured across `.text` (`99,260` virtual bytes, `27,421` disassembled instructions via pinned `dumpbin /disasm`):

- **Primary `.pdata` functions: `352`** (plus `91` chained `UNW_FLAG_CHAININFO` `.pdata` entries = `443` total `.pdata` ranges).
  - By address region (`0x12a08` entry/CRT boundary): **`188`** primary `.pdata` functions in the `apphost` code region (`< 0x12a08`, including `wWinMain` at `0x75f0` and the `hostfxr` loader/resolver) and **`164`** in the statically linked MSVC CRT / SEH / GS / intrinsic region (`>= 0x12a08`, including `wWinMainCRTStartup` at `0x13ba0`, `__scrt_common_main_seh` at `0x13a1c`, `memcpy` at `0x17ca0`, `memset` at `0x18340`).
  - By size:
    - `<= 8` bytes: **4** functions (two 1-byte `ret` stubs at `0x174a0`/`0x174b0`, one 2-byte `jmp rax` CFG dispatch at `0x17b60`, one 6-byte IAT `jmp` thunk at `0x17b80`).
    - `<= 16` bytes: **8** functions (adds `0x139f0`, `0x14f3c`, `memcpy`, `memset`).
    - `<= 32` bytes: **43** functions (small TLS/CRT getters/setters at `0x14c0c..0x14c4c` and `0x14f14..0x14f28`, `__scrt` wrappers, `int 3` noreturn stubs, and SEH filter stubs).
    - `33..128` bytes: **150** functions.
    - `> 128` bytes: **159** functions (largest three: `0x9890` at 5,011 B, `0x5420` at 4,703 B, `0x24a0` at 3,525 B).
- **Non-`.pdata` executable regions (`.text` gaps):** `306` gaps (`6,492` bytes total), of which **`68` gaps** hold non-padding code (`int 3`/`nop`/`00`-stripped), splitting on `0xCC` boundaries into:
  - **`47` IAT `jmp qword ptr [...]` import thunks** (out of `56` total IAT `jmp` thunks across `.text`), and
  - **`141` `0xCC`-delimited leaf/trampoline blocks** (trivial 1–4 instruction constant getters such as `mov eax, 0FFFFh; ret`, `lea rax, [...]; ret`, atomic refcount `lock inc`/`add`, and tail-jump stubs, plus a smaller set of inlined leaf helpers).

---

## 6. Blockers

1. **D40 vs D38 scope contradiction on `apphost`:** `third_party/native-dependencies.md:53-55` (D40) excludes `.NET` runtime hosts (`apphost`) as vendor-built binaries used as shipped, whereas `Rules.cs:129` and `assembly-map.json:14615` keep `LicenseWizard.exe` marked pending under D38.
2. **MSVC toolset mismatch (`35228` vs D19 `36246` / D41 `28314`):** `LicenseWizard.exe` is `.NET 10.0.11` `apphost.exe` linked by VS 2022 `14.44` (`35228`); neither D19 (`36246`) nor D41 (ICU-only `28314`) matches its linker Rich header or CRT static objects.
3. **`native_gate.py` `.dll`-only build checks:** `native_gate.build()` (`native_gate.py:102-109`) scans only `out.glob('*.dll')`, failing linked-mode builds (`len(dlls) != 1`) and skipping `msvc_mismatch` for `.exe` targets.
4. **Zero PE exports:** With `0` exports, `native_linked.py` / `scan_linked` verifies `0` functions, and `native_bytes.py` rejects non-manifest functions unless `internal-targets.json` entries (and an EXE entry-point comparison path) are added.
5. **`Rules.cs` and `AssemblyMap.cs` name/extension collisions:** `"licensewizard"` is already bound to `Quire.LicenseWizard` (C# `LicenseWizard.dll`), and `Rules.NativeFile` / `AssemblyMap.cs` assume `.dll` for every `Language.Native` project.
6. **Downstream packaging prerequisites in `Quire.LicenseWizard`:** `src/Quire.LicenseWizard/Quire.LicenseWizard.csproj` currently builds a `Library` (no `<OutputType>WinExe</OutputType>` or `LicenseWizard.dll.config` copy) and depends on `Quire.License.Plpf`, which has no project yet.

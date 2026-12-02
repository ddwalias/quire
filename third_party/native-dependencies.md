# Native third-party dependencies (D39)

Libraries embedded in Mathcad's native platform and chart binaries (`cryptomt`, `xercescmt`, `ucore68`/`ui18n68`/`udata68`,
and the `chartappole_sh` image libraries). They are not Mathcad's code and are **not mirrored**: Quire's native projects
reference these exact upstream versions as dependencies. `native-dependencies.json` is the same list for tools.

| Library | Exact version | Mathcad binary | vcpkg | How the version was found |
|---|---|---|---|---|
| OpenSSL | 3.5.7 | `cryptomt.dll` | not available (latest 3.6.5; 3.5.x only up to 3.5.4) | banner string 'OpenSSL 3.5.7 9 Jun 2026'; PE version 3.5.7 |
| Xerces-C++ | 3.3.0 | `xercescmt.dll` | xerces-c 3.3.0 | PE description 'Shared Library for Xerces-C++ Version 3.3.0', file version 3,3,0 (ABI namespace xercesc_3_2) |
| ICU | 68.2 | `ucore68.dll, ui18n68.dll, udata68.dll (root and chartappole_sh copies)` | not available (no 68.x; 67.1 and 69.1 only) | PE file version 68.2.0.0; data package icudt68l; build path icu-68.2 |
| libpng | 1.6.58 | `chartappole_sh/libpngmt.dll` | libpng 1.6.58 | string 'libpng version 1.6.58' |
| LibTIFF | 4.7.2 | `chartappole_sh/libtiffmt.dll` | tiff 4.7.2 | string 'LIBTIFF, Version 4.7.2' |
| zlib-ng | 2.2.4 | `chartappole_sh/zlib-ngmt.dll` | zlib-ng 2.2.4 | strings 'zlib-ng 2.2.4' and '1.3.1.zlib-ng'; PE version 1.3.1.zlib-ng |
| IJG libjpeg | 10 (25-Jan-2026) | `chartappole_sh/libjpegmt.dll` | no IJG libjpeg port found (libjpeg-turbo is a different project) | IJG banner 'Copyright (C) 2026, Thomas G. Lane, Guido Vollbeding' and release string '10  25-Jan-2026' (the Independent JPEG Group library, not libjpeg-turbo) |
| giflib | 5.2.x (5.2.2 most likely; not confirmed) | `chartappole_sh/libgifmt.dll` | giflib 5.2.2 (and 6.x) | no version string in the binary; the 49 exports are the giflib 5.x API (DGif*/EGif*/Gif*, no 4.x-only calls). 5.2.2 is the last 5.2 release. |
| ChartDirector | 7.2 (PE 7.2.0.0) | `chartappole_sh/chartdir70.dll` | n/a (commercial; kept in third_party/ChartDirector, D37) | PE version 7.2.0.0, build 2026-04-15 |

## How to reference them

- Use the version in this table, from its upstream project, not a newer one: an ABI or behaviour difference would break
  parity with the Mathcad binaries these projects mirror (`cryptomt` exports 5,527 OpenSSL symbols; `ucore68`/`ui18n68`
  export ICU 68 names, and the ICU data package is `icudt68l`).
- vcpkg has Xerces-C++ 3.3.0, libpng 1.6.58, LibTIFF 4.7.2, zlib-ng 2.2.4 and giflib 5.2.2 at the exact version. It does
  **not** have OpenSSL 3.5.7, ICU 68.2 or the IJG libjpeg, so those three must come from the upstream source at the exact
  version (or a vcpkg overlay port pinning it); do not substitute libjpeg-turbo for the IJG library.
- Do not commit these libraries' binaries or source here; a native project records the version and fetches or builds it
  outside the repo. ChartDirector is the exception (D37): its DLL, import library and headers are in
  `third_party/ChartDirector`.
- giflib's patch level is unconfirmed (no version string in the binary); confirm it against the API before relying on it.

## Built from source by PTC, so built from source by Quire (D40)

`docs/mirror/original-build-paths.md` shows which of these PTC compiles itself: a PDB path inside PTC's own build tree means
PTC has the source and builds it. Everything below has one, so Quire builds the same upstream version from source with a
native project and produces the DLL under PTC's file name (the importers load them by name):

| Quire native project (proposed) | DLL | Upstream | PTC build tree |
|---|---|---|---|
| `Quire.Native.Cryptomt` | `cryptomt.dll` (libcrypto only) | OpenSSL 3.5.7 | `x86e_win64/advapps/TK-2/obj` (`z:/o/q13`) |
| `Quire.Native.Xercescmt` | `xercescmt.dll` | Xerces-C++ 3.3.0 | same |
| `Quire.Native.Ucore68`, `Ui18n68`, `Udata68` | `ucore68`, `ui18n68`, `udata68` | ICU 68.2 | `E:/Projects/pX0-icu-68.2/x86e_win64/advapps/TK-2/release` |
| `Quire.Native.Libpngmt` | `libpngmt.dll` | libpng 1.6.58 | `system_1/x86e_win64/advapps/TK-2/obj` (`k:/q13_integ/spg`) |
| `Quire.Native.Libtiffmt` | `libtiffmt.dll` | LibTIFF 4.7.2 | same |
| `Quire.Native.Zlib-ngmt` (name rule decides) | `zlib-ngmt.dll` | zlib-ng 2.2.4 | same |
| `Quire.Native.Libjpegmt` | `libjpegmt.dll` | IJG libjpeg 10 | same |
| `Quire.Native.Libgifmt` | `libgifmt.dll` | giflib 5.2.x | same |
| ClearScript 7.5.1 (.NET) | `ClearScript.*.dll` | microsoft/ClearScript | `D:/Code/ClearScript/NetCore/.../net5.0` |

(Path separators are written as `/` here; the PDB paths use backslashes.)

Binaries PTC did **not** build (no PDB in a PTC tree) are used as shipped, not rebuilt: `chartdir70.dll` (ChartDirector, D37),
Intel oneMKL and `libiomp5md.dll` (D6), the Visual C++ runtime (`msvcp140`, `vcruntime140`, `concrt140`, `mfc140u`,
`vcomp140`), the .NET runtime hosts (`ijwhost`, `apphost`), and the Microsoft/OSS NuGet packages
(DocumentFormat.OpenXml, ObjectPool, System.Management, System.ServiceModel.*, Blend's System.Windows.Interactivity).

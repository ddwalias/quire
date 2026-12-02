# Lane N1 checkpoint: rtlcoremt and utfstrmt (D36)

- Owner: Lane N1 worker (Orca task `task_af72c80ff96e`).
- Branch: `feature/haiku-native-n1`, a worktree of `main` at `b69c9b2f5`.
- Projects: `src/Quire.Native.Rtlcoremt` and `src/Quire.Native.Utfstrmt` (native `.vcxproj` with `.def`, outside the IL gate, D10). Both are in `assembly-map.json` already; no map change.
- Build: pinned MSVC 19.51.36246 (D19/D20), Release|x64, `/EHa` (D28), outputs under `.mirror-cache`.

## Batch 1: members implemented

`rtlcoremt` (11 of 1,031 exports, ordinal in brackets; source `rtlcoremt_btk.cpp`):
`btkGetEndianess` [412], `btkGetEnvSep` [417], `btkGetPathSep` [438], `btkGetSwapSize` [449], `btkMbAcquire` [460], `btkMbFence` [461], `btkMbRead` [468], `btkMbRelease` [472], `btkMbWrite` [476], `btkUnicodeEnable` [563], `btk_fwide` [618].

`utfstrmt` (1 of 117 exports; source `utfstrmt_btk.cpp`):
`btkUtfTypeUsedAsWide` [34].

The `.def` files list only these names, with the original ordinals. Nothing else is exported.

## Gate report

`python tools/validation/native_gate.py --base main --project Quire.Native.Rtlcoremt --project Quire.Native.Utfstrmt`

- PASS: 12 functions checked, 12 exact, 0 failures, 0 regressions. Per project: rtlcoremt 11 ok, utfstrmt 1 ok.
- Originals: `rtlcoremt.dll` SHA-256 `4725d453…cf2cb`; `utfstrmt.dll` SHA-256 `758e6b20…a9a22b1`.

## Remaining

- `rtlcoremt`: 1,020 exports not implemented. Of these, 335 are C++ members and 685 are C functions.
- `utfstrmt`: 116 exports not implemented. The next ones are the `btk_u*s` and `btkStr*` families, which are jump thunks to internal functions. They need `docs/mirror/native/internal-targets.json` entries, and some call `rtlcoremt` exports.
- `utfstrmt` calls into `rtlcoremt` need an import library for `Quire.Native.Rtlcoremt`. There is no supported way to link to a sibling native project before that project builds. See the request below.

## Requests for the maintainer (tools not edited here)

1. Cross-native link: the project needs a rule for linking against a sibling native's import library, such as a stopgap import library generated from the original's export names. Blocks the `utfstrmt` batches that call `rtlcoremt`.
2. Export parity: `native_gate.py` does not run `native_bytes.compare_exports` (`--built-dll`). A `.def` that omits exports is therefore accepted silently. The gate would need a parity check if a project should list every original export.
3. Note: partial `.def` files pass today because the gate compares only the functions a project defines. Items 1 and 2 are the gaps to close before the rest of the exports land.

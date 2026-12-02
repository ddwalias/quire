# CoreutilsSh native checkpoint (2026-12-03)

- Owner: native coreutils lane; branch `feature/codex-native-coreutils-sh-20261202`.
- Selected `Quire.Native.CoreutilsSh` from the unowned candidates: `coreutils_sh.dll` has 3,009 exports, the largest candidate count.
- Batch 1: implemented 176 C getters whose exact seven-byte body is `mov eax, [global]; ret`, with their four-byte globals initialized from the original image. The `.def` preserves each source ordinal.
- Batch 2: implemented 144 simple global setters: direct argument stores, zero/input-returning stores, and prior-value-returning load/store forms. The target globals use the original initial values.
- Batch 3: implemented 28 constant-return, scalar/pointer accessor, struct-field, and direct global setter exports, plus 12 internal data targets.
- Gate: `python tools/validation/native_gate.py --base main --project Quire.Native.CoreutilsSh` passed, 560 checked (348 exports and 212 global data targets), no failures.
- Remaining: 2,661 exports; continue with additional exact accessor, wrapper and constant-return shapes, then record mismatches that need class/layout or dependency work.

# CoreutilsSh native checkpoint (2026-12-03)

- Owner: native coreutils lane; branch `feature/codex-native-coreutils-sh-20261202`.
- Selected `Quire.Native.CoreutilsSh` from the unowned candidates: `coreutils_sh.dll` has 3,009 exports, the largest candidate count.
- Batch 1: implemented 176 C getters whose exact seven-byte body is `mov eax, [global]; ret`, with their 176 four-byte globals initialized from the original image. The `.def` preserves each source ordinal.
- Gate: `python tools/validation/native_gate.py --base main --project Quire.Native.CoreutilsSh` passed, 352 checked (176 exports and 176 global data targets), no failures.
- Remaining: 2,833 exports; continue with simple constant-return and global setter/getter shapes, then record mismatches that need class/layout or dependency work.

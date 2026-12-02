# Lane N2 checkpoint: baselibmt (D36)

- Owner: Lane N2 worker (Orca task `task_b914ffb688b9`).
- Branch: `feature/codex-native-n2`.
- Project: `src/Quire.Native.Baselibmt`, mapped to `baselibmt.dll` (7,642 exports); Release|x64, MSVC v145, `/EHa`.
- Dependencies: project references to `Quire.Native.Rtlcoremt` and `Quire.Native.Utfstrmt`.

## Exact batch 1

`BtkSubXConv`: constructor, `Cleanup`, `Is2BIG`, `IsRawOp`, `Prepare`, `Set2BIG`, and `Succeeded` (7 exports). Each compiled function matches the original bytes with zero unverified targets in `native_bytes.py`.

## Remaining

`BtkSubXConv::MapRC` and the other 7,634 exports have not been implemented or parked. No Release `native_gate.py` report or lane merge has completed yet. Continue in coherent export families, recording exact batches and verified park reasons here.

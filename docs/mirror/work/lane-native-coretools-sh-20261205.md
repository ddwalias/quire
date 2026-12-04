# CoretoolsSh native checkpoint (2026-12-05)

- Owner: Orca task `task_3ff4716272a6`; branch `feature/native-coretools-sh`.
- Selected `Quire.Native.CoretoolsSh` from the unowned candidates: `coretools_sh.dll` has 2,725 exports, the largest unowned candidate.
- Initial batches implement 59 exports: constant-return helpers, field accessors and mutators, `CsvReader` helpers, `ProLogEvent` area forwarding, `html_tree` accessors, and `pfaloc_txnhint` setters.
- Release gate: `python tools/validation/native_gate.py --base main --project Quire.Native.CoretoolsSh --timeout 3600` passed with 59 checked and no failures. The report is `.mirror-cache/native-gate-e129cb38222a/native.json`.
- Remaining: 2,666 exports. Direct global accessors and setters need reviewed data targets; forwarding wrappers need their targets implemented. Continue with small leaf helpers and record exactness parks as they are investigated.

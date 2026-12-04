# CoretoolsSh native checkpoint (2026-12-05)

- Owner: Orca task `task_3ff4716272a6`; branch `feature/native-coretools-sh`.
- Selected `Quire.Native.CoretoolsSh` from the unowned candidates: `coretools_sh.dll` has 2,725 exports, the largest unowned candidate.
- Batches 1-2 implement 63 exports: constant-return helpers, field accessors and mutators, `CsvReader` helpers, `ProLogEvent` area forwarding, `html_tree` accessors, `pfaloc_txnhint` setters, and small assignment operators.
- Release gate: `python tools/validation/native_gate.py --base main --project Quire.Native.CoretoolsSh --timeout 3600` passed with 63 checked and no failures. The latest report is `.mirror-cache/native-gate-8259b31cfc8a/native.json`.
- Parked after source attempts: `CsvReader::IsCommaDel` and `CsvReader::IsTabDel` both compile to 20 bytes against the original 25-byte branch/shift/test form.
- Remaining: 2,662 exports. Direct global accessors and setters need reviewed data targets; forwarding wrappers need their targets implemented. Continue with small leaf helpers and record exactness parks as they are investigated.

# CoretoolsSh native checkpoint (2026-12-05)

- Owner: Orca task `task_3ff4716272a6`; branch `feature/native-coretools-sh`.
- Selected `Quire.Native.CoretoolsSh` from the unowned candidates: `coretools_sh.dll` has 2,725 exports, the largest unowned candidate.
- Batches 1-6 implement 72 exports: constant-return helpers, field accessors and mutators, `CsvReader` helpers, `ProLogEvent` area forwarding, `html_tree` accessors, `pfaloc_txnhint` setters, small assignment operators, wide integer parsing, and wrappers for `btk_putenv`, `xar_alloc`, `xar_free`, `getmem_area_size`, `har_access`, and the wide-character search functions.
- Release gate: `python tools/validation/native_gate.py --base main --project Quire.Native.CoretoolsSh --timeout 3600` passed with 72 checked and no failures. The latest passing report is `.mirror-cache/native-gate-399e0ff50deb/native.json`.
- Parks: `CsvReader::IsCommaDel` and `CsvReader::IsTabDel` compile to 20 bytes with the direct bit mask and 21 bytes after a volatile-load retry, against the original 25-byte branch/shift/test form. `uncompress_realloc_buffer` compiles to 20 bytes against 21 original bytes.
- Remaining: 2,653 exports. Direct global accessors and setters need reviewed data targets; several short forwarders depend on targets not yet implemented in their owning projects. Continue with small leaf helpers and record exactness parks as they are investigated.

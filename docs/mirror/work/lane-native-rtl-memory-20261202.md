# rtlcoremt memory thunk checkpoint (2026-12-02)

- Owner: memory lane worker, branch `feature/codex-rtl-memory-batch2`.
- Batches: 200 exact `48 FF 25 disp32` exports landed across two batches, with 200 slot data entries. Their 200 internal hook callers remain parked under D29 because the shared B3B0 allocator bodies are not yet reproduced.
- Release gate: `python tools/validation/native_gate.py --base main --project Quire.Native.Rtlcoremt` passed; 888 functions checked, no mismatches.
- Remaining: 116 assigned memory exports, `btkStrAlloc`, and the shared B3B0/helpers. The six stdio getter/setter exports with code after the jump and decorated allocator aliases still need a byte-exact source shape or a recorded park reason.

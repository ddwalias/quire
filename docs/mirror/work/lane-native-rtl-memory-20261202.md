# rtlcoremt memory thunk checkpoint (2026-12-02)

- Owner: memory lane worker, branch `feature/codex-rtl-memory`.
- Batch: 100 `48 FF 25 disp32` exports (ordinals 349–806), 100 slot data entries, and 100 internal hook callers parked because their shared B3B0 allocator bodies are not yet reproduced.
- Release gate: `python tools/validation/native_gate.py --base main --project Quire.Native.Rtlcoremt` passed; 588 functions checked, no mismatches.
- Remaining: 216 assigned memory exports, `btkStrAlloc`, and the underlying shared hook/helper bodies. The six stdio getter/setter exports with code after the jump and the decorated allocator aliases still need a byte-exact source shape or a recorded park reason.

# rtlcoremt memory thunk checkpoint (2026-12-02)

- Owner: memory lane worker, branch `feature/codex-rtl-memory-batch2`.
- Thunks: 309 exact `48 FF 25 disp32` exports landed with their slot entries. The batch also adds `btkStrAlloc` @508, whose zero-size normalization and tail jump to `getmem` now match the original bytes.
- Shared hook: `mem_hook_B3B0` and `mem_helper_24700` match the original. `mem_helper_42B90` also matches; its 42B54 callback probe is a recorded D29 park. `mem_helper_69E0` (3,415-byte memory-manager initialization/allocator) and `mem_helper_1790` (lock initialization callback) remain recorded D29 parks.
- Release gate: `python tools/validation/native_gate.py --base main --project Quire.Native.Rtlcoremt` passed with 1,098 checked functions.
- Remaining thunk parks: six stdio getter/setters and `win32SetVolumeLabelA` have instructions after the initial indirect jump, so their full extents are not the approved thunk-only MASM shape; they remain out of the `.def` pending a byte-exact C++ shape. The 63 decorated allocator aliases are exported through checked MASM thunks.
- Remaining internal parks: allocator and hook bodies are recorded under D29 and verify by RVA; the seven longer export extents above remain unresolved.

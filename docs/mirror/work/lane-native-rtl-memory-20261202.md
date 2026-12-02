# rtlcoremt memory thunk checkpoint (2026-12-02)

- Owner: memory lane worker, branch `feature/codex-rtl-memory-batch2`.
- Thunks: 309 exact `48 FF 25 disp32` exports and `btkStrAlloc` @508 are landed. The previous batches added 84 allocator wrappers and 156 internal allocator wrappers that preserve arguments across `mem_hook_B3B0`; this batch adds six exact initialization wrappers (`mem_target_001B40` through `mem_target_001CF0`) that run the shared initialization checks before tail-jumping through their slots.
- Shared hook: `mem_hook_B3B0`, `mem_helper_24700`, `mem_helper_246E0`, `mem_helper_1790`, and `mem_helper_42B90` match the original. `mem_helper_6790` (the callback reached by 1790), `mem_helper_42B54` (the callback registration probe), and `mem_helper_69E0` (3,415-byte memory-manager initialization/allocator) remain recorded parks.
- Release gate: `python tools/validation/native_gate.py --base main --project Quire.Native.Rtlcoremt` passed with 1,100 checked functions after this batch.
- Remaining thunk parks: six stdio getter/setters and `win32SetVolumeLabelA` have instructions after the initial indirect jump, so their full extents are not the approved thunk-only MASM shape; they remain out of the `.def` pending a byte-exact C++ shape. The 63 decorated allocator aliases are exported through checked MASM thunks.
- Remaining internal parks: allocator and hook bodies are recorded under D29 and verify by RVA; the seven longer export extents above remain unresolved.

# rtlcoremt memory thunk checkpoint (2026-12-02)

- Owner: memory lane worker, branch `feature/codex-rtl-memory-batch2`.
- Batches: 309 exact `48 FF 25 disp32` exports landed with their slot entries; 246 internal allocator/hook targets remain parked under D29 while their bodies are unresolved.
- Release gate: `python tools/validation/native_gate.py --base main --project Quire.Native.Rtlcoremt` passed; 1,089 functions checked, no mismatches. The third batch also verified all 109 export names and ordinals in the built DLL.
- Remaining thunk parks: six stdio getter/setters and `win32SetVolumeLabelA` have instructions after the initial indirect jump, so their full extents are not the approved thunk-only MASM shape; they remain out of the `.def` pending a byte-exact C++ shape. The 63 decorated allocator aliases are now exported through checked MASM thunks.
- Next: reproduce B3B0 and its `24700`, `69E0`, and `42B90` helpers so parked callers can be compared; then implement `btkStrAlloc`. The shared hook and its helper bodies are still unresolved.

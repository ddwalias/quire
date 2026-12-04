# CoreutilsSh native checkpoint (2026-12-03)

- Owner: native coreutils lane; branch `feature/codex-native-coreutils-sh-20261202`.
- Selected `Quire.Native.CoreutilsSh` from the unowned candidates: `coreutils_sh.dll` has 3,009 exports, the largest candidate count.
- Batch 1: implemented 176 C getters whose exact seven-byte body is `mov eax, [global]; ret`, with their four-byte globals initialized from the original image. The `.def` preserves each source ordinal.
- Batch 2: implemented 144 simple global setters: direct argument stores, zero/input-returning stores, and prior-value-returning load/store forms. The target globals use the original initial values.
- Batch 3: implemented 28 constant-return, scalar/pointer accessor, struct-field, and direct global setter exports, plus 12 internal data targets.
- Batch 4: implemented 9 pointer getters/setters and exact forwarding wrappers, with 10 verified pointer/string targets.
- Batch 5: implemented 13 color, string and pointer-slot address getters with 13 internal data targets.
- Batch 6: implemented six more exact getters, a constant setter, and value helpers with five backing data targets.
- Batch 7: implemented `set_msg_next_msg_ui_flush_func_ptr` and `set_msg_putwstr_func_ptr` with their two eight-byte pointer slots. Both original bodies return zero after storing the pointer.
- Batch 8: implemented `so_reinit`, which writes `-1` to its integer pointer.
- Batch 9: implemented five exact global accessors/setters: `zap_engine_stop`, `zdummy_shm_api_bound`, `zstorage_set_disallow_legacy_browser`, `obj_saved_in_cur_dir`, and `override_orig_dir`; corrected the source extents for two existing string buffers and added the reviewed adjacent data target at RVA `0x2f2d3c`.
- Batch 10: added seven exact floating point helpers (`color_resolution`, `color_resolution_square`, `deg_to_rad`, `grad_to_rad`, `pro_get_nan`, `rad_to_deg`, and `rad_to_grad`) with seven byte-matched 8-byte constants in `coreutils_float.cpp`.
- Batch 11: mirrored `??4ddtReadWriteIntf@cu@@QEAAAEAV01@AEBV01@@Z` as the class's trivial copy assignment that returns `*this`; the original body is `mov rax,rcx; ret`.
- Batch 12: implemented `AVLGetNodeData` and `AVLGetSize` as null-checked reads of fields at offsets `0x18` and `0x28`.
- Batch 13: implemented `get_surf_color_ind` as a null-checked indexed read from the object at offset `0x10`.
- Gate: `python tools/validation/native_gate.py --base main --project Quire.Native.CoreutilsSh` passed, 646 checked, no failures.
- Parked: `get_enable_occlusion_culling`; Mathcad compares the global against a zeroed EAX then sets AL, while the pinned MSVC emits an immediate compare or load/test sequence for the equivalent C++ forms tried.
- Remaining: 2,614 exports; continue with additional exact accessor, wrapper and constant-return shapes, then record mismatches that need class/layout or dependency work.

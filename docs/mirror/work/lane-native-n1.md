# Lane N1 checkpoint: rtlcoremt and utfstrmt (D36)

- Owner: Lane N1 worker (Orca task `task_f7e7fec2d4e2`; earlier batch under `task_af72c80ff96e`).
- Branch: `feature/haiku-native-n1`.
- Projects: `src/Quire.Native.Rtlcoremt` and `src/Quire.Native.Utfstrmt` (native `.vcxproj` with `.def`, outside the IL gate, D10). Both are already in `assembly-map.json`.
- Build: pinned MSVC 19.51.36246 (D19/D20), Release|x64, `/EHa` (D28). The `.def` lists exact exports with the original ordinals.
- Data globals that the candidates reference are recorded in `docs/mirror/native/internal-targets.json` under `rtlcoremt.dll` (size-bearing entries).

## Counts

| Project | Original exports | Exact and exported | Not yet implemented |
|---|---:|---:|---:|
| `Quire.Native.Rtlcoremt` | 1,031 | 130 | 901 |
| `Quire.Native.Utfstrmt` | 117 | 5 | 112 |

Gate status: every function the candidates define matches the original (`check` on the project: rtlcoremt 144/144 including data entries, utfstrmt 5/5). The full `native_gate.py` run is done by `lane_merge.py`.

## Implemented (exact)

`rtlcoremt`: constants and platform queries (`btkGetEndianess`, `btkGetEnvSep[W]`, `btkGetPathSep[W]`, `btkGetSwapSize`, `btkGetIsOSWin64`, `btkUnicodeEnable`, `btkGetMemPageSize`, `btkGetTotalMemSize`, `btkGetAvailableMemSize`, `btkGetDefaultThreadStackSize`, `btkGetBootTime`, `btkGetMinThreadStackSize`); barriers (`btkMb*`, 14 functions); atomics (`btkAoAdd32/64`, `btkAoCas32/64`, `btkAoCasPtr`, `btkAoDec32/64`, `btkAoInc32/64`, `btkAoSwap32/64`, `btkAoSwapPtr`); memory-manager settings and hooks (`get_/set_dbg_memory_config`, `*memmgr_*`, `set_debug_memory_func`, `set_memmgr_msg_func`, `SetAL`, `isALEnabled`, `swap_ints`, `swap_doubles`); thread flags (`btkThrEnv` and `btkThrCtx` set/clear/is accessors, `btkThrEnv::Setup`, `btkThrCtx::IsTjpThread`); sync wrappers (`DoesOwn*`, placement `operator new`/`delete`, private `operator==`, `btkCbStack::Clear`); queue hooks (`btkMPSCQueueBase`/`Impl` empty and counter hooks); `btkNonCopyable`/`btkLibCtx` operators, `btkLibCtx::GetCurrent`, `BaseInfoT` placement; debug stubs (`checkmem_block`, `debug_*`, `btk_vscprintf[w]`, `rtl_iswascii`, `btk_fwide`, `btkThrPushSetupCb`/`CleanupCb`).

`utfstrmt`: `btkUtfTypeUsedAsWide`, `btk_u32slen`, `btk_u32snlen`, `btk_u32mchr`, `btk_u32srchr`.

## Parked (not in the `.def`, reason recorded)

- `rtlcoremt`, 316 exports `alloc_*`, `zone_*`, `pool_*`, `btkAlloc`, ... are `jmp [slot]` thunks. Each slot holds a different internal default implementation (316 distinct targets), so the exports need the whole memory-manager body and the slot data.
- `rtlcoremt` `btkAo*And/Or/Xor` 32 and 64 (6): the CAS-retry loop, with the original's single load and reused expected value (32 bytes), was not reproduced after six source shapes (`do`/`while` with reload, `for(;;)`, `_m_prefetchw` placement, `while` with the previous value).
- `rtlcoremt` `btkMPSCQueue*`, `btkSPSCQueue`, `btkLLSCVar`, `btkMPMCQueue`: not started. These need the queue node layouts and vtable data.
- `rtlcoremt` `btkRefCountable` and `btkLibCtx::Retain`: `add` plus `jmp` into internal code, and vtables. Not started.
- `rtlcoremt` `btkThrCtx::Retain`: the original extent holds 16 bytes of `int3` after a 5-byte body, which the candidate cannot reproduce. Dropped.
- `rtlcoremt` `btkCondVariable`/`btkSRWLock`/`btkThrMutex`/`btkTlsKey` `IsInitialized` (5): the original's `movzx`, `shr 7`, `and 1` sequence (9 bytes) was not reproduced; the candidate is 7 bytes.
- `rtlcoremt` string-constant getters `btkGetEnvLibPathName[W]`, `btkGetExeExt[W]`, `btkGetLibExt[W]`, `btkGetLibPrefix[W]`, `btkGetProMachine[W]`, `btkGetEnvPathName[W]`, `btkStdMemAPI`, `btkSysMemAPI`: they return addresses of string/table data. Needs string-literal and table data entries.
- `rtlcoremt` `btkStrAlloc`/`btkStrReAlloc`/`btkStrFree` and `btkStrCopy` family: tail-jump to internal functions, and the allocator goes through a function-pointer global (`jmp [0x18005E420]`). Needed by `utfstrmt` (see next).
- `utfstrmt`: `btk_u32scpy` (store offset folded into the displacement, 47 bytes, original 35), `btk_u32scmp`, `btk_u32mcmp`, `btk_u32spcpy`, `btk_u32schr` (index-based loops; not reproduced after two shapes each). `btk_u32sclen`, `btk_u32mset`, `btk_u32sncmp` and the `btkStrUtf*` conversion family: not started. The conversion family calls internal `*ConvertSafeLow`/`*AllocLow` functions. The `btk_u*s` one-line thunks (`jmp` into internal templates) need manifest function entries.
- `utfstrmt` imports only `btkStrAlloc`, `btkStrFree`, `btkStrReAlloc` from `rtlcoremt`. The sibling `ProjectReference` is not needed until the `utfstrmt` batch that calls those exports; those exports are not implemented yet.

## Not done

- Milestone of about 200 exports is not reached (135 of 1,148 exact).
- The remaining `rtlcoremt` work is the queue family, the thread and context objects (`btkThrEnv::GetEnv`, `Recycle`, `CreateNew`), the condition-variable waits, the lock getters and the memory-manager body. The remaining `utfstrmt` work is the conversion family and the `btkStr*` allocator, which depends on `rtlcoremt`.

## Requests for the maintainer

1. `native_gate.py` has no export-set parity check. This is intentional for in-progress projects (per your answer), but needs the check before the project claims completion.
2. Sibling link: no native project in the repo uses `ProjectReference` between two native projects yet. The `utfstrmt` batch that calls `btkStrAlloc` needs `Quire.Native.Utfstrmt` to reference `Quire.Native.Rtlcoremt`. The existing pattern in `Quire.Msgen` and `Quire.Msclr` is a `BeforeTargets="Link"` `lib.exe /def:` step, which I have not used. Confirm which one to use.

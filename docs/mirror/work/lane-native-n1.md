# Lane N1 checkpoint: rtlcoremt and utfstrmt (D38)

- Owner: Lane N1 worker (Orca task `task_ce513471bc73`; earlier batches under `task_f7e7fec2d4e2` and `task_af72c80ff96e`).
- Branch: `feature/haiku-native-n1`.
- Projects: `src/Quire.Native.Rtlcoremt` and `src/Quire.Native.Utfstrmt` (native `.vcxproj` with `.def`, outside the IL gate, D10).
- Build: pinned MSVC 19.51.36246 (D19/D20), Release|x64, `/EHa` (D28). The `.def` lists exact exports with the original ordinals.
- Data globals and thunk slots that the candidates reference are recorded in `docs/mirror/native/internal-targets.json` under `rtlcoremt.dll`.

## Counts

| Project | Original exports | Exact and exported | Not yet implemented |
|---|---:|---:|---:|
| `Quire.Native.Rtlcoremt` | 1,031 | 524 | 507 |
| `Quire.Native.Utfstrmt` | 117 | 11 | 106 |

## MASM (approved by coordinator)

`src/Quire.Native.Rtlcoremt/rtlcoremt_thunks.asm` holds the 56 `48 FF 25 disp32` thunks whose slot holds a constant. The MASM use is limited to this encoding: `DB 48h` then `jmp QWORD PTR [slot]`, since no C or C++ source gives those bytes. The `masm.props`/`masm.targets` imports stay in `Quire.Native.Rtlcoremt.vcxproj`.

## Implemented (exact)

`rtlcoremt`: constants and platform queries; barriers (`btkMb*`); atomics (`btkAo*` except And/Or/Xor); memory-manager settings and hooks; thread flag accessors (`btkThrEnv`, `btkThrCtx`); sync wrappers (`DoesOwn*`, placement `operator new`/`delete`, private `operator==`); queue hooks; queue nodes and list heads (`btkLQNode` ctor and copy-assignment, `btkSPSCQueue::ListT` `PushBackNode`, `AppendNode`, `ExtractNode`, `IsEmpty`, `Scan`, and copy-assignment, `btkMPMCQueue::LLSCVarT` ctor, `btkLLSCVar` copy-assignment, `btkCbStack` ctor and `Clear`); `btkRefCountable` copy-assignment; debug stubs; 56 constant-slot thunks (MASM); 309 memory jump thunks (memory lane); `btkStrAlloc` and the checked `B3B0`/`24700`/`42B90` bodies; `btkCondVariable`/`btkThrMutex`/`btkSRWLock` `GetCV`/`GetMutex`/`GetRWLock` (state word and handle at +8); `btkIsSegDataAllowed`, `btkSetSegDataAccessCb`, `btkGetProcessorStatus` with their flag globals.

`utfstrmt`: `btkUtfTypeUsedAsWide`, `btk_u32slen`, `btk_u32snlen`, `btk_u32mchr`, `btk_u32srchr`, `btk_u32sBeginsWith`, `btk_u16sBeginsWith`, `btk_u8sBeginsWith`, `btk_u32mcpy`, `btk_u32mmove` (both use `memcpy`/`memmove` with the count scaled by four), and `btk_u32spcpy` (volatile source load preserves the required SIB encoding).

## Parked (not in the `.def`, reason recorded)

- `rtlcoremt` memory-subsystem parks remain owned by the memory lane; see [memory checkpoint](lane-native-rtl-memory-20261202.md) for the current six stdio and `win32SetVolumeLabelA` thunk parks and the seven longer hook extents. Do not edit its files.
- `rtlcoremt` `btkStrReAlloc`, `btkStrFree` and `btkStrCopy` remain dependent on the parked allocator routines; `btkStrAlloc` is now exact and landed by the memory lane.
- `rtlcoremt` `btkAo*And/Or/Xor` 32 and 64 (6): the CAS-retry loop was not reproduced after six source shapes.
- `rtlcoremt` `btkThrCtx::Retain`: the original extent holds 16 bytes of `int3` after a 5-byte body. Dropped.
- `rtlcoremt` `btkCondVariable`/`btkSRWLock`/`btkThrMutex`/`btkTlsKey` `IsInitialized` (5): the original is 9 bytes; the candidate is 7 bytes, and a bitfield variant also failed.
- `rtlcoremt` string-constant getters (`btkGetEnvLibPathName[W]`, `btkGetExeExt[W]`, `btkGetLibExt[W]`, `btkGetLibPrefix[W]`, `btkGetProMachine[W]`, `btkGetEnvPathName[W]`, `btkStdMemAPI`, `btkSysMemAPI`): they return addresses of string and table data, which needs data entries.
- `rtlcoremt` `btkRefCountable::Retain` and `btkLibCtx::Retain`: `add` plus `jmp` into internal code. Likely parked.
- `utfstrmt`: `btk_u32scpy` (47 bytes against 35), `btk_u32scmp`, `btk_u32mcmp`, `btk_u32schr` (index-based loops; not reproduced after two shapes each). `btk_u32sclen` and `btk_u32mset` remain parked after simple forms failed. The `btkStrUtf*` conversion family needs `btkStrReAlloc`/`btkStrFree`/`btkStrCopy`, which are parked above.

## Not done

- `btkMPSCQueueBase::operator=`: copies three unnamed words after the vtable pointer (28 bytes). A `memcpy` gives 22 bytes, and the words need field names whose meaning is not known yet. Parked.
- `btkTlsKey` constructor `(DWORD, unsigned int)`: 31 bytes against 34. The original returns `this` after the stores; three store orders did not reproduce it. Parked.
- `swap_pointers`: 13 bytes against 21. The original extent includes three padding bytes and an unexported 5-byte jump at +0x10, which the candidate cannot reproduce. Parked.
- `btkGetSysLimit`: the original tests `ja` against a zeroed count and uses the table by `movsxd`; the candidate laid out the branch the other way and addressed the table differently. Parked.
- `btkUnicodeIsEnabled`: the original compares the flag byte against a zeroed `al` after `xor eax,eax`; three source forms gave either an 11-byte body or a dword access. Parked.
- `btkThrEnv::Cleanup` tail-calls an internal body at `0x180023070` (globals, thread-context recursion, several hundred bytes). Parked until that body is mirrored.
- The remaining `rtlcoremt` work is the `ListT` destructor and constructor, `btkThrEnv` `Cleanup`/`GetEnv`/`CreateNew`/`FreeContext`/`GetContext`, the condition-variable and lock getters, and the memory-manager body.
- `utfstrmt`'s conversion batch needs `btkStrAlloc`, which is parked on the memory-subsystem lane. A ProjectReference to `rtlcoremt` is now present so subsequent utfstrmt work builds its dependency.

## Continuation batch (2026-12-02)

- Owner: Lane N1 worker (Orca task `task_802f784f0ecf`).
- Branch: `feature/codex-native-n1`.
- Members: `Quire.Native.Utfstrmt` project dependency; attempted `btk_u32schr`, `btk_u32scmp`, `btk_u32sncmp`, and `btkAllowSegDataAccess`, then removed the candidates because their Release extents did not match. `schr` was 36 vs 35 bytes; `scmp` was 40 vs 39 after 160 rewrite attempts; `sncmp` remained 47 vs 48 after 310 rewrite attempts (other tried shapes were 55 vs 48); `AllowSegDataAccess`'s first 68 body bytes match, but the original extent is 92 bytes and contains an additional 24-byte compiler funclet. No new export is exact in this batch.
- Release report: `python tools/validation/native_gate.py --base main --project Quire.Native.Rtlcoremt --project Quire.Native.Utfstrmt` passed before the trial candidates, 893 checked after both memory lane batches. Exact counts at current main are `rtlcoremt` 414/1,031 (includes memory lane batches 1 and 2) and `utfstrmt` 5/117; this continuation added no exact export.
- Remaining mismatches: `btk_u32schr`, `btk_u32scmp`, `btk_u32sncmp`, and `btkAllowSegDataAccess` are parked for another source shape or funclet approach; the existing parked families and memory-subsystem ownership above remain.

## Continuation batch (2026-12-02, task_385482caeb19)

- Owner: Lane N1 worker; branch `feature/codex-native-n1`.
- Added exact `btk_u32sBeginsWith`, `btk_u16sBeginsWith`, and `btk_u8sBeginsWith`; `int` returns are required for the original `mov eax,1` result encoding. Current main has 523/1,031 exact `rtlcoremt` exports (after memory lane batch 3) and this batch brings `utfstrmt` to 8/117.
- Tried `btk_u32schr` as a `for` loop with ordered early returns; the first differing byte is +0x3 (candidate's `JE` where original uses `JNE`), and the 38-byte candidate exceeds the 35-byte original. `btk_u32spcpy`'s only mismatch is +0x12 (`11` vs original `0a`, swapping the base/index order of `[rcx+rdx+4]`); 266 permutation attempts did not improve it. `btk_u32sEndsWith` (110 vs 136 bytes), `btk_u32scat` (74 vs 66), and `btk_u32sncpy` (39 vs 65) remain parked; the `sncpy` original calls an internal zero-fill helper that the candidate does not yet reproduce.
- For prior parks, `btk_u32scmp` remained 40 vs 39 bytes after 160 source rewrites; its first differing opcode is `48` vs `8B` after the compiler unrolled the candidate loop. `btk_u32sncmp` remained 47 vs 48 bytes after 310 permutation attempts (other loop shape 55 vs 48); its first scheduling mismatch is the original's source-pointer increment before comparison. `btkAllowSegDataAccess` has an exact 68-byte body, but the original extent is 92 bytes with a 24-byte compiler funclet that the candidate does not emit.
- Tried the remaining SPSC `ListT` constructor/destructor as three-pointer initialization and an empty body; their candidates were 17 vs 70 and 3 vs 168 bytes, respectively, so they remain parked pending the list's allocation/cleanup behavior.
- Tried the ordinary null-terminated copy loop for `btk_u32scpy` (36 vs 35 bytes), then a precheck-and-terminator form (42 vs 35); a short permutation run did not match. Tried simple length and counted-fill implementations for `btk_u32sclen` (33 vs 73) and `btk_u32mset` (29 vs 80); their larger original extents indicate additional behavior and both candidates were removed.
- A simple count-copy loop for `btk_u32mcpy` was 37 vs 13 bytes; changing to `memcpy(destination, source, count * sizeof(*destination))` matched. The analogous `memmove` form matched `btk_u32mmove`. A `memcmp` form for `btk_u32mcmp` was 13 vs 44 bytes and was removed.
- Reversing the `btk_u32spcpy` address expression did not affect the SIB encoding, but a volatile source load changed it to the original byte sequence and made the export exact. A fresh idiomatic difference-return loop for `btk_u32scmp` was 30 vs 39 bytes; prior loop permutations remain parked.
- Release report after rebasing to current main: `python tools/validation/native_gate.py --base main --project Quire.Native.Rtlcoremt --project Quire.Native.Utfstrmt` passed, 1,109 checked with 524/1,031 exact in `rtlcoremt` and 11/117 in `utfstrmt`.
- Tried `btk_u32mcmp` as a `memcmp` wrapper (13 vs 44 bytes), then as a bounded unsigned comparator and a bounded difference-return comparator (28 vs 44); no form matched, so it remains parked.
- Release report: `python tools/validation/native_gate.py --base main --project Quire.Native.Rtlcoremt --project Quire.Native.Utfstrmt` passed, 1,097 checked. Remaining exactness parks and the memory-lane ownership above are unchanged.

## Requests for the maintainer

1. `native_gate.py` has no export-set parity check. This is intentional for in-progress projects, but it needs the check before the project claims completion.

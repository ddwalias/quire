# Lane N1 checkpoint: rtlcoremt and utfstrmt (D38)

- Owner: Lane N1 worker (Orca task `task_ce513471bc73`; earlier batches under `task_f7e7fec2d4e2` and `task_af72c80ff96e`).
- Branch: `feature/haiku-native-n1`.
- Projects: `src/Quire.Native.Rtlcoremt` and `src/Quire.Native.Utfstrmt` (native `.vcxproj` with `.def`, outside the IL gate, D10).
- Build: pinned MSVC 19.51.36246 (D19/D20), Release|x64, `/EHa` (D28). The `.def` lists exact exports with the original ordinals.
- Data globals and thunk slots that the candidates reference are recorded in `docs/mirror/native/internal-targets.json` under `rtlcoremt.dll`.

## Counts

| Project | Original exports | Exact and exported | Not yet implemented |
|---|---:|---:|---:|
| `Quire.Native.Rtlcoremt` | 1,031 | 552 | 479 |
| `Quire.Native.Utfstrmt` | 117 | 11 | 106 |

## MASM (approved by coordinator)

`src/Quire.Native.Rtlcoremt/rtlcoremt_thunks.asm` holds the 56 `48 FF 25 disp32` thunks whose slot holds a constant. The MASM use is limited to this encoding: `DB 48h` then `jmp QWORD PTR [slot]`, since no C or C++ source gives those bytes. The `masm.props`/`masm.targets` imports stay in `Quire.Native.Rtlcoremt.vcxproj`.

## Implemented (exact)

`rtlcoremt`: constants and platform queries; barriers (`btkMb*`); all mirrored atomic operations, including the six exact `And`/`Or`/`Xor` return-value forms; memory-manager settings and hooks; thread flag accessors (`btkThrEnv`, `btkThrCtx`); sync wrappers (`DoesOwn*`, placement `operator new`/`delete`, private `operator==`); queue hooks; queue nodes and list heads (`btkLQNode` ctor and copy/move assignment, `btkSPSCQueue::ListT` `PushBackNode`, `AppendNode`, `ExtractNode`, `IsEmpty`, `Scan`, and copy-assignment, `btkMPMCQueue::LLSCVarT` ctor and copy/move assignment, `btkMPMCQueue::NodeT` copy/move assignment, `btkMPSCQueueBase` copy-assignment and `SetNonEmpty` dispatch, `btkMPSCQueueImpl` copy/move assignment, `btkLLSCVar` copy-assignment, `btkCbStack` ctor and `Clear`); `btkRefCountable` copy-assignment; `btkTlsKey::GetKey`; `btkUnicodeIsEnabled`; `btk_wcsnrchr`; debug stubs; 56 constant-slot thunks (MASM); 309 memory jump thunks (memory lane); `btkStrAlloc` and the checked `B3B0`/`24700`/`42B90` bodies; `btkCondVariable`/`btkThrMutex`/`btkSRWLock` `GetCV`/`GetMutex`/`GetRWLock` (state word and handle at +8); `btkIsSegDataAllowed`, `btkSetSegDataAccessCb`, `btkGetProcessorStatus` with their flag globals.

`utfstrmt`: `btkUtfTypeUsedAsWide`, `btk_u32slen`, `btk_u32snlen`, `btk_u32mchr`, `btk_u32srchr`, `btk_u32sBeginsWith`, `btk_u16sBeginsWith`, `btk_u8sBeginsWith`, `btk_u32mcpy`, `btk_u32mmove` (both use `memcpy`/`memmove` with the count scaled by four), and `btk_u32spcpy` (volatile source load preserves the required SIB encoding).

## Parked (not in the `.def`, reason recorded)

- `rtlcoremt` memory-subsystem parks remain owned by the memory lane; see [memory checkpoint](lane-native-rtl-memory-20261202.md) for the current six stdio and `win32SetVolumeLabelA` thunk parks and the seven longer hook extents. Do not edit its files.
- `rtlcoremt` `btkStrReAlloc`, `btkStrFree` and `btkStrCopy` remain dependent on the parked allocator routines; `btkStrAlloc` is now exact and landed by the memory lane.
- `rtlcoremt` `btkThrCtx::Retain`: the original extent holds 16 bytes of `int3` after a 5-byte body. Dropped.
- `rtlcoremt` `btkCondVariable`/`btkSRWLock`/`btkThrMutex`/`btkTlsKey` `IsInitialized` (5): the original is 9 bytes; the candidate is 7 bytes, and a bitfield variant also failed.
- `rtlcoremt` memory API getters (`btkStdMemAPI`, `btkSysMemAPI`): they return addresses of allocator tables, which need data entries; those entries and functions remain under the memory lane's ownership.
- `rtlcoremt` `btkRefCountable::Retain` and `btkLibCtx::Retain`: `add` plus `jmp` into internal code. Likely parked.
- `utfstrmt`: `btk_u32scpy` (47 bytes against 35), `btk_u32scmp`, `btk_u32mcmp`, `btk_u32schr` (index-based loops; not reproduced after two shapes each). `btk_u32sclen` and `btk_u32mset` remain parked after simple forms failed. The `btkStrUtf*` conversion family needs `btkStrReAlloc`/`btkStrFree`/`btkStrCopy`, which are parked above.

## Not done

- `btkTlsKey` constructor `(DWORD, unsigned int)`: 31 bytes against 34. The original returns `this` after the stores; three store orders did not reproduce it. Parked.
- `swap_pointers`: 13 bytes against 21. The original extent includes three padding bytes and an unexported 5-byte jump at +0x10, which the candidate cannot reproduce. Parked.
- `btkGetSysLimit`: the candidate now matches the original instructions when compared without the internal-target manifest, but strict `native_gate` reports its table address (RVA `0x5F528`, 56 zero bytes) as unverified. Park until the maintainer adds the data target to `docs/mirror/native/internal-targets.json`; do not bypass the gate.
- `btkThrMtx_Lock` and `btkThrMtx_Unlock`: virtual-dispatch forms emitted 36 bytes against 39; the first mismatch is at +4, where the candidate loads the handle into `rcx` and the original preserves it in `rdx`. Direct function-pointer dispatch emitted 33 bytes, and a volatile-state variant emitted 51. Removed these candidates; more source variants are needed.
- `btkThrMtx_TryLock`: a virtual `int` return form emitted 58 vs 73 bytes; the first mismatch is likewise +4 (`rcx` instead of `rdx`). `native_permute.py` tried 155 variants (77 did not build) without improving the 0.6957 similarity. Removed the candidate; the mutex dispatch family remains parked.
- `btkTlsKey::GetValue`: the first `TlsGetValue` form was 34 vs 36 bytes. `native_permute.py` made 305 attempts (197 did not build); its closest shape moved the first mismatch to +0x14, but exposed that the original calls `FlsGetValue`. After switching to `FlsGetValue`, the candidate is 37 vs 36 bytes with the remaining scheduling mismatch at +0x14; a second 238-attempt search did not improve it. Parked.
- `btkTlsKey::SetValue`: the virtual `+8` and `FlsSetValue` paths emitted 51 vs 75 bytes. A combined 152-attempt search for `GetValue` and `SetValue` found no match. Parked.
- `btkMPSCQueueBase` default constructor: the source initializes the three state words, but the gate found a constructor byte mismatch at +0x19 and several vtable target mismatches. Removed the candidate; the virtual table layout needs further work.
- Private copy-assignment stubs for `btkCondVariable`, `btkReRWLock`, `btkSRWLock`, `btkThrMutex`, and `btkTlsKey` produce the correct 4-byte `mov rax,rcx; ret` bodies, but the original export extents are each 104 bytes because they run through the following constructor code. The strict gate reports 4 vs 104, so the assignments remain parked until the shared extent analysis can distinguish the adjacent functions.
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
- Another `btk_u32scpy` loop shape measured 39 vs 35 bytes; `btk_u32scmp` with the null check before the equality test measured 46 vs 39. Both source trials were removed after comparison.
- `btk_u32scat`'s conventional two-loop form measured 56 vs 66 bytes; 9 permutation attempts did not find an exact source shape, so it remains parked.
- `btk_u32sncat`'s bounded append and terminator form measured 62 vs 77 bytes; 22 permutation attempts made no progress and the candidate was removed.
- `btk_u32spncpy` as a bounded copy returning the end pointer measured 42 vs 68 bytes; it was removed pending the original's additional behavior.
- `btk_u32mset` factor-four unrolling was 117 vs 80 bytes; factor two was 61 bytes and 513 permutation attempts reached 64 without a match, so it remains parked.
- An `_stosd` form for `btk_u32mset` measured 27 bytes; an SSE2 repeated-fill loop measured 77 bytes and 505 permutation attempts reached 64 bytes with no match.
- Simple `u16` search, string compare, and bounded compare loops were 27 vs 169, 60 vs 102, and 55 vs 127 bytes; they were removed pending the original helpers' additional behavior.
- The vectorized `u32mset` shape measured 77 vs 80 bytes before permutation; a 505-attempt search did not match. A default `btkLLSCVar` constructor measured 17 vs 130 bytes, so the extra state initialization remains parked.
- A while-loop/early-return `btk_u32schr` variant measured 36 vs 35 bytes; a short permutation run did not improve it.
- A load-then-advance `btk_u32sncmp` loop measured 40 vs 48 bytes; it was removed after comparison.
- A backward suffix-compare form of `btk_u32sEndsWith` measured 83 vs 136 bytes; it was removed alongside the earlier forward length/compare form.
- Another `btk_u32sncmp` form that advances both pointers after loading measured 40 vs 48 bytes; a fresh early-return `btk_u32schr` loop measured 36 vs 35 and its short permutation run did not improve it.
- Empty `btkNonCopyable` default/copy constructors were 4 vs 104 bytes each; they remain parked because the original extents include additional shared constructor behavior.
- Release report after rebasing to current main: `python tools/validation/native_gate.py --base main --project Quire.Native.Rtlcoremt --project Quire.Native.Utfstrmt` passed, 1,109 checked with 524/1,031 exact in `rtlcoremt` and 11/117 in `utfstrmt`.
- Tried `btk_u32mcmp` as a `memcmp` wrapper (13 vs 44 bytes), then as a bounded unsigned comparator and a bounded difference-return comparator (28 vs 44); no form matched, so it remains parked.

## Continuation attempts after Orca restart

- Confirmed the prior exact batches are in `main`: `rtlcoremt` 524/1,031 and `utfstrmt` 11/117. The latest clean native gate passed with 1,111 checked exports. No additional export matched in this continuation.
- `btk_u16mchr` loop (27 vs 121 bytes), `btk_u32clen` loop (33 vs 78), `btk_u16sclen` loop (33 vs 112), and `btk_u16srchr` loop (42 vs 146) were removed; original extents include behavior not represented by these ordinary scans.
- `btk_u16sEndsWith` backward comparison measured 85 vs 81 bytes; the forward length/compare form measured 112 and its bool-return form 109. Both remain parked.
- `btk_u32scpy` do/while assignment form measured 40 vs 35 bytes; a short permutation run made no exact match. It remains parked with prior loop shapes.
- Empty `btkUnicodeDisable` measured 3 vs 35 bytes. A `GetCurrentThreadId` wrapper for `btkThrGetThreadID` was 7 vs 133 bytes, a `fgetc` wrapper for `btk_fgetc` was 7 vs 47, and a global-load guess for `btkGetTotalNumOfCPUThreads` was 7 vs 192; all were removed as the original APIs do more work.
- `btk_u8sEndsWith` backward comparison measured 82 vs 79 bytes. The 45-attempt permutation run improved it to 81 bytes; splitting the backward null check did not match, and a bool-return form began with `push` where the original begins with `sub rsp`. It remains parked.
- Rechecked `btk_u32scmp` with three-way unsigned ordering (62 bytes) and explicit less/greater branches (46 vs 39); neither matched. A `btk_u32schr` early-return loop without a null-pointer guard was only 24 vs 35 bytes. A load/advance `btk_u32sncmp` loop was 40 vs 48. All were removed; the prior signedness, branch-order, and scheduling parks remain.
- Tried `btk_get_scale_31`/`63` as `1ULL << 31`/`63` constant getters; original extents were 1,018 and 2,217 bytes, so the guesses were removed.
- Rebased to current `origin/main` after unrelated main updates; counts remain `rtlcoremt` 524/1,031 and `utfstrmt` 11/117.
- Release report: `python tools/validation/native_gate.py --base main --project Quire.Native.Rtlcoremt --project Quire.Native.Utfstrmt` passed, 1,097 checked. Remaining exactness parks and the memory-lane ownership above are unchanged.

- Queue continuation: `btkMPMCQueue::LLSCVarT::operator=(LLSCVarT const&)` matches using the class's full-object copy, and `btkMPMCQueue::NodeT::operator=(NodeT&&)` matches with direct field moves. The Release native gate passed with 1,113 checked; counts on the rebased base plus this batch are `rtlcoremt` 526/1,031 and `utfstrmt` 11/117.
- Continued queue work: `btkMPSCQueueBase::operator=` now matches by copying its three 64-bit state words after the vptr. A guessed `btkMPSCQueueImpl` default constructor was removed after its extent was 21 vs 46 bytes and its emitted vtables targeted different RVAs. The native gate passes with 1,117 checked; current `main` has 527/1,031 `rtlcoremt` exports and 11/117 `utfstrmt`, with this exact assignment bringing the branch candidate to 528/1,031.
- Atomic batch: `btkAoAnd32/64`, `btkAoOr32/64`, and `btkAoXor32/64` match when each returns the post-operation value derived from the interlocked operation's prior value. The direct intrinsic returns were 30 bytes versus original 32/33; applying the corresponding bitwise operation to the returned old value adds the required bytes. `native_permute.py` had no eligible rewrites for the direct intrinsic forms (0 attempts), so the post-value forms were checked directly. Native gate passes with 1,123 checked; base counts were 528/1,031 `rtlcoremt` and 11/117 `utfstrmt`, and this batch adds six exact exports.
- Further string and I/O trials added no exact exports: `btk_wcpcpy` was 42 vs 37 bytes (one permutation attempt failed to build); `btk_u32sspn` was 83 vs 123; `btk_u16mset` as `memset` and as a per-unit loop was 11 vs 85 and 30 vs 85; and a backward `btk_u8sEndsWith` was 78 vs 79 after 181 permutation attempts (119 candidates did not build). These candidates were removed. The clean native gate passes with 1,123 checked; main remains at `rtlcoremt` 534/1,031 and `utfstrmt` 11/117, including the nine queue and atomic exports added in this continuation.
- Revisited `btkMPSCQueueImpl::operator=(const&)`: its earlier base-state plus counter and two extra words emitted 50 vs 48 bytes after 152 permutations (the one-word shape was 34 bytes). Inspecting the original instructions showed byte fields at +0x24/+0x25; modeling those fields alongside the counter produced exact copy and move assignments. The clean native gate passes with 1,125 checked; counts are `rtlcoremt` 536/1,031 and `utfstrmt` 11/117.
- More UTF width trials: `btk_u8clen` as a leading-byte classifier was 60 vs 282 bytes; the original uses more behavior than that classifier. A null-checked backward `btk_u16sEndsWith` form was 96 vs 81 bytes and was removed. A fresh clean native gate passes with 1,123 checked; current exact counts remain `rtlcoremt` 534/1,031 and `utfstrmt` 11/117.
- Permuted two more UTF C candidates: `btk_u16mcmp` as a bounded unsigned difference comparator remained 50 vs 96 bytes; `btk_u32sspn` remained 59 vs 123 bytes after 512 rewrite attempts (188 did not build). Both candidates were removed. The clean native gate passes with 1,123 checked; exact counts remain `rtlcoremt` 534/1,031 and `utfstrmt` 11/117.
- Retried the explicit `btk_u32schr` park with a null-checked early-exit loop; it was 45 vs 35 bytes, so the candidate was removed. Prior `for`, `while`, and early-return variants remain parked with their first branch mismatch noted above. Clean native gate passes with 1,123 checked; exact counts remain `rtlcoremt` 534/1,031 and `utfstrmt` 11/117.
- Retried `btk_u32scmp` with volatile operands (49 vs 39 bytes), a direct unsigned difference (30 vs 39), and a signed difference after pointer traversal (48 vs 39). These variants did not match and were removed; the earlier near forms and first-byte mismatch remain in the checkpoint above. The clean native gate passes with 1,123 checked; exact counts remain `rtlcoremt` 534/1,031 and `utfstrmt` 11/117.
- Tried `btkMPSCQueueBase` copy construction by initializing its three state words from the source; adding the constructor changed the base vtable's resolved `DoSetNonEmpty` target, so that export and candidate were removed. The clean native gate passes with 1,123 checked; exact counts remain `rtlcoremt` 534/1,031 and `utfstrmt` 11/117.
- A compact unsigned three-way `btk_u32scmp` loop was 52 vs 39 bytes and was removed. The clean native gate passes with 1,123 checked; exact counts remain `rtlcoremt` 534/1,031 and `utfstrmt` 11/117.
- Retried `btk_u32sncmp` with post-increment loads before comparison, matching the original's source-pointer increment scheduling; the candidate was 40 vs 48 bytes. A 501-attempt permutation search (344 did not build) found no exact form, so it was removed. Clean native gate passes with 1,123 checked; counts remain `rtlcoremt` 534/1,031 and `utfstrmt` 11/117.
- A null-unchecked backward `btk_u16sEndsWith` form emitted 80 vs 81 bytes; `native_permute.py` stopped after 22 attempts, 17 of which did not build, without a match. The candidate was removed. The clean native gate passes with 1,123 checked; exact counts remain `rtlcoremt` 534/1,031 and `utfstrmt` 11/117.
- Rechecked `btk_u8sEndsWith` using do/while length loops and the original internal `memcmp` thunk. The candidate was 82 vs 79 bytes; the first mismatch is at +0xb, where it saves the text base in `r9` and uses an indexed address, while the original keeps the base in `rax` and the counter in `rcx`. The remaining instructions then follow the same suffix-length, bounds-check, memcmp, and boolean-return shape shifted by three bytes. 104 permutation attempts made no match; the candidate was removed. After the MPSC assignments landed, the clean gate passes with 1,125 checked and exact counts are `rtlcoremt` 536/1,031 and `utfstrmt` 11/117.
- Retried `btkGetSysLimit` with the original `ja` branch direction, signed index extension, and a 14-element zero-initialized table. Its bytes and targets match in a linked comparison when the data target is omitted, but strict native gate rejects the unnamed table RVA `0x5F528` (56 bytes) as unverified. Removed the candidate and its export rather than bypassing the gate. After cleanup, the strict native gate passes with 1,125 checked; exact counts remain `rtlcoremt` 536/1,031 and `utfstrmt` 11/117.
- Tried `btkThrMtx_Lock`/`Unlock` as direct function-pointer and virtual-interface dispatchers. The direct form was 33/39 bytes; virtual forms were 35/39, then 36/39 after placing the methods at the original vtable slots. The first mismatch in the near form is +4 (candidate handle load to `rcx`, original to `rdx`); volatile state access expanded both to 51 bytes. Removed both exports; strict native gate passes after cleanup, with exact counts unchanged at 536/1,031 and 11/117.
- Tried `btkThrMtx_TryLock` with the original `+0x18` virtual slot and `TryEnterCriticalSection` path. The candidate was 58 vs 73 bytes; changing the virtual result from `bool` to `int` changed the call from a tail jump to a call but did not close the gap. `native_permute.py` completed 155 attempts (77 failed to build) without a byte match. Removed the candidate and its export.
- Implemented `btkTlsKey::GetKey` by checking the low state bits, returning the inline key when bit 4 is set, and otherwise loading the key from the holder at +8. The first mismatch was the branch direction at +0xa; moving the valid-state case ahead of the `-1` return produced an exact match. The candidate gate passes with 1,126 checked; counts are `rtlcoremt` 537/1,031 and `utfstrmt` 11/117.
- Tried `btkTlsKey::GetValue` with the matching state/holder layout. The closest source uses `FlsGetValue` and is 37 vs 36 bytes; `native_permute.py` searched 305 variants (197 failed to build), then 238 variants with no improvement. The remaining mismatch schedules `test al,4` before the original `mov ecx,edx`. `btkTlsKey::SetValue` was 51 vs 75 bytes; 152 combined source permutations found no match. Removed both candidates.
- Implemented the short `btkMPSCQueueBase::SetNonEmpty` virtual dispatcher by forwarding through a two-slot interface; Release emits the original `mov rax,[rcx]; jmp [rax+8]`. The strict native gate passes with 1,127 checked and exact counts are `rtlcoremt` 538/1,031 and `utfstrmt` 11/117.
- Tried `btk_atoi_C` as a null-checked decimal parser with a bottom-tested character loop. It emitted 50 vs 62 bytes; 137 `native_permute.py` attempts (76 did not build) raised similarity only to 0.1463, so I removed the candidate. Exact counts remain 538/1,031 and 11/117.
- Implemented `btkUnicodeIsEnabled` using the mapped one-byte state in the eight-byte data block at RVA `0x5D044`; the original flag bytes are `{1,0,0,0,0,0,1,0}`. Its Release body matches exactly. `btk_wcsnrchr` also matches exactly with a bounded loop that retains the last match.
- Tried `btk_wtoi_C` as a null-checked decimal parser with a bottom-tested wide-character loop; it emitted 57 vs 74 bytes and was removed. Exact counts remain 540/1,031 and 11/117.
- Retried `btk_wcpcpy` with an idiomatic post-increment copy loop; its 42-byte candidate is five bytes longer than the original 37-byte loop. Removed it; current exact counts remain 540/1,031 and 11/117.
- Tried the five lock/TLS `IsInitialized` getters together. The state-bit source emits 7 bytes against each original 9-byte body; each original adds `and al,1` after `shr al,7`. The permutation runner made no attempts, so all five remain parked. Exact counts remain 540/1,031 and 11/117.
- Implemented the string-constant getters for the narrow and wide PATH, DLL/EXE extension, empty library prefix, and `x86e_win64` processor-machine strings. The functions return mapped data targets at their original RVAs, and the strict two-project gate passes with 1,152 checked. Exact counts are now `rtlcoremt` 552/1,031 and `utfstrmt` 11/117.

## Continuation batch (2026-12-03)

- Owner: Lane N1 worker; branch `feature/codex-native-n1`.
- Added exact `btk_snwscanf`, `btk_ioctlsocket_ionread`, `btk_setsockopt_nonblock`, `btk_setsockopt_inherit`, and `btkGetUpTime`. `btk_setsockopt_nonblock` requires a volatile local to reproduce the original stack access; `btkGetUpTime` reads `boot_time` and calls `_time64`. Strict gate passed with 1,157 checked; base counts were `rtlcoremt` 552/1,031 and `utfstrmt` 11/117, and the branch candidate is 557/1,031 and 11/117.
- Tried `btkGetCPUInstrSetDisplayLabel` with a mapped pointer table and its original display strings. Strict gate rejected the data targets: the candidate's string extents differed, and placing the data also changed extents for existing environment string targets. Removed the function and target entries; it remains parked until its data layout can be reproduced without shifting existing targets.
- Tried `btk_fileno`, `btk_feof`, and `btk_ferror` wrappers, but the linker showed these are already defined by the approved thunk assembly, so removed the duplicate C definitions.
- This continuation adds five exact exports over current main (143 more than the initial 414/1,031 task count). Remaining parks and the memory-subsystem ownership above are unchanged.

## Synchronization getter batch (2026-12-03)

- Owner: Lane N1 worker; branch `feature/codex-native-n1`.
- Added exact `IsInitialized` getters for `btkCondVariable`, `btkReRWLock`, `btkSRWLock`, `btkThrMutex`, and `btkTlsKey`. The byte-sized state variants read the 64-bit state word so Release emits the original `and al, 1` mask.
- Strict two-project native gate passed with 1,162 checked. Base counts were `rtlcoremt` 557/1,031 and `utfstrmt` 11/117; candidate counts are 562/1,031 and 11/117.

## System-limit data target (2026-12-03)

- Owner: Lane N1 worker; branch `feature/codex-native-n1`.
- Added exact `btkGetSysLimit` with a 14-element zero table mapped at RVA `0x5F528` (56 bytes) in `internal-targets.json`. The `index >= 0 && index <= 13` condition emits the original `ja` branch and signed index extension.
- Strict two-project native gate passed with 1,164 checked. Base counts were `rtlcoremt` 562/1,031 and `utfstrmt` 11/117; candidate counts are 563/1,031 and 11/117. This resolves the prior data-target park.

## UTF length trials (2026-12-03)

- Tried ordinary pointer-scan forms for `btk_u16sclen` and `btk_u8sclen`; they emitted 33 vs 112 bytes and 20 vs 257 bytes. Removed both candidates; their originals perform substantially more work than a zero-terminated code-unit scan, so both remain parked pending original behavior recovery.
- Tried `btkUnicodeDisable` as a store of `1` to the mapped state byte; it emitted 8 vs 35 bytes and was removed. The original performs additional state updates or dispatch not represented by the one-byte store, so it remains parked pending source behavior recovery.
- Tried default initialization for `btkLLSCVar` and an empty `btkNonCopyable`; these emitted 17 vs 130 bytes and 4 vs 104 bytes. The `btkRefCountable` constructor candidate could not link because its vtable requires the still-unimplemented `Retain`; removed all three constructor exports and parked them pending their full object and virtual behavior.
- Recovered `btkThrMutex::Lock`/`Unlock` behavior from the original instructions: state bit 0 dispatches through vtable slot 1/2, otherwise bit 2 selects the inline handle or the holder's handle before calling the Windows critical-section API. The idiomatic interface dispatch builds to 33 vs 39 bytes; the source permutation search made two attempts and no match, so both methods remain parked pending the original register scheduling.
- Recovered the `btkCbStack` destructor state reset; the exact source body reaches the correct cleanup call but its original target is the private memory slot `mem_slot_05D030`/`mem_target_001BF0`. The slot is not externally linkable from this file, and exposing it would require changing the memory-owned `rtlcoremt_thunks.asm`; this destructor remains parked until that slot can be referenced without editing the owned assembly.
- Tried empty virtual destructors for `btkMPSCQueueBase` and `btkMPSCQueueImpl`. The base destructor's vptr sequence compiles, but the derived destructor is 26 vs 5 bytes and adding the destructor slot shifts both vtables' expected target indices; removed the candidates and parked both until the original vtable ordering is reproduced.

## Stpcpy batch (2026-12-03)

- Owner: Lane N1 worker; branch `feature/codex-native-n1`.
- Added exact `btk_stpcpy`. Its source uses a source/destination offset loop so Release preserves the original overlapping-copy address schedule and returns the terminator pointer.
- Strict two-project native gate passed with 1,165 checked. Base counts were `rtlcoremt` 563/1,031 and `utfstrmt` 11/117; candidate counts are 564/1,031 and 11/117.
- Tried the standard bounded copy/pad loop for `btk_stpncpy`; it remained 64 vs 60 bytes. `native_permute.py` searched 345 variants (281 did not build), with no exact match; removed the candidate and parked the export pending its original control-flow and memset-call scheduling.
- Added exact `btk_wcpncpy` using the original bounded source/destination offset, with zero-padding when the terminator appears before the count is exhausted. Strict two-project native gate passed with 1,166 checked; base counts were `rtlcoremt` 564/1,031 and `utfstrmt` 11/117; candidate counts are 565/1,031 and 11/117.

## UTF-32 search revisit (2026-12-03)

- Revisited `btk_u32schr` with a separate first-element check, a second loop shape, and 5 minutes of `native_permute.py` (305 attempts; 143 did not build). Builds remained 37/38 bytes against 35; inspecting the 37-byte candidate showed the first mismatch at `+0x3` (`JE` versus original `JNE`). A positive non-null guard preserved that mismatch, and the candidate was removed. The export remains parked because MSVC lays out its null return at the end instead of immediately before the scan; exact counts are unchanged at `rtlcoremt` 565/1,031 and `utfstrmt` 11/117.
- Revisited `btk_u32scmp` with an offset-based code-unit comparison. The optimizer folded the first form to a direct load, differing at byte `+0x0` (`8B` versus original `48`); making the offset and load volatile expanded it to 57 bytes against 39. Both candidates were removed; the offset-register scheduling remains parked.
- A null-initialized result-pointer form of `btk_u32schr` emitted 38 bytes against 35 and was removed; the branch-layout mismatch remains parked.
- Tried `btk_u32spncpy` with the original pointer-offset loop and `memset` padding helper. The first mismatch is the zero-fill byte count: the compiler uses an 8-byte `LEA` for `count * 4` or `count <<= 2`, while the original uses `shl r8, 2`, leaving the candidate four bytes too long (72 vs 68). Removed the candidate and parked it pending a C shape that preserves the immediate shift; counts remain 565/1,031 and 11/117.
- Tried `btkCondVariable::GrantCVOwnership` and `btkThrMutex::GrantMutexOwnership` with direct state-flag tests and conditional set/clear. Both candidates were 48 vs 50 bytes; a 5-minute two-symbol `native_permute.py` search made no exact match (199 guarded and 366 watched exports checked). The nearest builds need an IL-changing type/result-shape variant, so both bodies and export entries were removed and parked.
- Added exact `btk_u32sdup`: it scans inline, allocates `(length + 1) * 4` bytes with the original imported `malloc`, and copies only when allocation succeeds. The original allocation import and null-result branch account for the initial 100/106-byte miss; after matching both, strict two-project `native_gate.py` passes with 1,167 checked. Exact counts advance from `rtlcoremt` 565/1,031 and `utfstrmt` 11/117 to 565/1,031 and 12/117.
- Tried `btk_u32sncpy` using the same offset loop and `memset` helper. Correcting its return to the original destination reduced the candidate from 72 to 69 bytes, but the zero-fill byte-count lowering remains four bytes longer than the original 65-byte body; removed and parked it with `u32spncpy`.
- Revisited `btk_stpncpy` with `memset` padding and an early return from the terminator branch; both forms remained 64 vs 60 bytes. The original keeps a count check and places the zero-fill call before the shared return, while Release hoists the memset block after the normal return; removed the candidate.
- Revisited `btk_u32scpy` with the exact `u32spcpy` offset-loop shape and original-destination return. It reached 36 vs 35 bytes, but a 5-minute permutation run (478 attempts; 264 did not build) found no exact sequence. Removed the candidate; this copy loop remains parked at the one-byte codegen mismatch.
- Tried `btk_u32scat` with a destination-end scan and offset-based append; it compiled to 67 vs 66 bytes, and 5 minutes of `native_permute.py` (391 attempts; 212 did not build) found no match. Removed it; strcat remains parked at a one-byte codegen mismatch.
- `btkLibCtx::Retain` and `btkRefCountable::Retain` tail-jump to the same original helper at RVA `0x24700`, which belongs to the memory subsystem owner. I left that queue/refcount family untouched because it shares the owned helper.

## Requests for the maintainer

1. `native_gate.py` has no export-set parity check. This is intentional for in-progress projects, but it needs the check before the project claims completion.

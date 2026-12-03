# MspconsMgd lane checkpoint (AGY verification)

- **Owner:** AGY, Orca task `task_2e903965db2b`, dispatch `ctx_80efcad881c0`
- **Branch:** `feature/agy-hydrogen-mspconsmgd`
- **Members:** Verified complete C++/CLI port of `Quire.MspconsMgd` (`mspcons-mgd.dll`, SHA-256 `273558510a6f445422e90f3b51e28b3401ff36886f4eba9862978db5da257f01`, MVID `a6992a39-417a-4c5e-904a-45803c9ee948`) in `src/Quire.MspconsMgd/MixedMode/MspconsMgdPort.cpp` (built in Release via `src/Quire.MspconsMgd/MixedMode/Quire.MspconsMgd.vcxproj`):
  - `Engine.InternFunction` (4/4 exact)
  - `Engine.InternFunctionLabeled` (4/4 exact)
  - `Engine.TagFunction` (4/4 exact)
  - `Engine.ReaderException` (1/1 exact)
  - `Engine.PCons` (13/13 exact)
  - `Engine.ReadFunction` (4/4 exact)
  - `Engine.ReaderMacro` (1/1 exact)
  - `Engine.Reader` (13/13 exact)
  - Note: `[MirrorStub]` declarations in `src/Quire.MspconsMgd/Generated/Mirror/*.g.cs` remain only for the C# reference-assembly / Debug build (`ProduceReferenceAssembly=true`); Release replaces `Quire.MspconsMgd.dll` via `BuildMixedModeRelease` from `Quire.MspconsMgd.vcxproj`.
- **Release IL report:**
  - `python tools/validation/release_il.py --base main --project Quire.MspconsMgd`: `PASS; 109 checked` (`0` failures, `0` skipped, `0` missing, `0` unfinished, `107` exact, `6/6` `native_pairs` exact, `65` `toolset_support`; `.mirror-cache/release-il-6a97abe11bfb/release-il.json`).
  - `python tools/validation/release_il.py --base main --project Quire.MspconsMgd --all`: `PASS; 125 checked` (`0` failures, `0` skipped, `0` missing, `0` unfinished, `107` exact, `6/6` `native_pairs` exact, `65` `toolset_support`; `.mirror-cache/release-il-4599784219b5/release-il.json`).
- **Remaining mismatches:** None. No parks and no unmirrored members remain in `Quire.MspconsMgd`.

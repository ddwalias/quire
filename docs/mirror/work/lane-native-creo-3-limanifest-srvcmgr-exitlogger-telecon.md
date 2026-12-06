# Lane native-creo-3 checkpoint: limanifestmt, srvcmgrmt, exitlogger_app_sh, telecon_utils (D38)

- Owner: native lane `creo-3` (Orca task `task_4369f034ffea`).
- Branch: `feature/haiku-creo-3`, worktree `haiku-creo-3`, based on `main` `cb60e0129`.
- Projects (native `.vcxproj` with `.def`, outside the IL gate, D10; pinned MSVC v145 / 19.51.36246, D19; `/EHa`, D28):
  - `src/Quire.Native.Srvcmgrmt` (`srvcmgrmt.dll`, 808 exports; original ordinals in the `.def`).
  - `src/Quire.Native.Limanifestmt` (`limanifestmt.dll`, 99 exports).
  - `src/Quire.Native.ExitloggerAppSh` (`exitlogger_app_sh.dll`, 171 exports).
  - `src/Quire.Native.TeleconUtils` (`telecon_utils.dll`, 10 exports).
- Method: the original disassembly is dumped to the ignored `.mirror-cache/native-orig/` (D15, not committed). Each batch is one candidate that `native_gate.py --base main --project <P>` must pass for every function it adds.

## Batches

| Batch | Project | Exports added | Gate |
|---|---|---:|---|
| 1 | Quire.Native.Srvcmgrmt | 13 (`btkWorkerBase` state predicates: `IsDoneWorking`, `IsEnded`, `IsFailed`, `IsFinished`, `IsGettingInput`, `IsIdle`, `IsLoadingData`, `IsNew`, `IsProcessing`, `IsStarted`, `IsStopping`, `IsWaitingForData`, `IsWaitingForInput`) | PASS, 13 checked, 13 exact |
| 2 | Quire.Native.Srvcmgrmt | 29 message ID constants (`?ID@Svc...T@@2IB`, data exports read from the original's `.rdata`; `srvcmgrmt_ids.cpp`) | PASS, 42 checked, 42 exact |
| 3 | Quire.Native.Srvcmgrmt | 14: `btkSvcRecoveryConnector::DisableRecovery`, `btkSvcProxyImplBase` `GetClientPeer`/`EnableServiceRecovery`/`EnableServiceStatusChannel`, `btkSvcConnector` `GetSvcProcessID`/`GetSvcStartTime`/`OnQueueCallbackInfo`, `OnMsgPairClientProxy`, `OnRegisterSessionFailed`, `SvcMsgWorkerStoppingT::WriteTo`, four copy assignments (`srvcmgrmt_small.cpp`) | PASS, 56 checked, 56 exact |
| 5 | Quire.Native.Srvcmgrmt | 14 copy assignments of message and parameter records (`srvcmgrmt_copies.cpp`; field offsets from each body) | PASS, 70 checked, 70 exact |
| 6 | Quire.Native.Limanifestmt | 4: `liMfBuilder::CreateNew` (null), `liMfStmParser::operator=` (returns `*this`), `MfSvcResolveT` constructor (clears the flag at +0x60), `MfSWDBPkgBlobT` constructor (zeroes its 24 bytes) (`limanifestmt_leaf.cpp`) | PASS, 4 checked, 4 exact |

## Counts

| Project | Original exports | Exact and exported | Parked | Blocked |
|---|---:|---:|---:|---:|
| `Quire.Native.Srvcmgrmt` | 808 | 70 | 0 | 0 |
| `Quire.Native.Limanifestmt` | 99 | 4 | 1 | 0 |
| `Quire.Native.ExitloggerAppSh` | 171 | 0 | 0 | 0 |
| `Quire.Native.TeleconUtils` | 10 | 0 | 0 | 0 |

## Remaining

Work in progress: remaining exports are listed below by family as batches land.


## Landing note

The exitlogger batch (19 exports and 13 data targets, which change `internal-targets.json`) is on branch `feature/haiku-creo-3-exitlogger` (commit 1f496a618). Its first landing failed in the base Cryptomt build because the gitignored NASM toolchain is absent from the temporary clone. Coordinator's fix: land it with `QUIRE_NATIVE_TOOLCHAIN=C:/Projects/Quire/.mirror-cache/toolchain`.

## Parked

- `MfSWDBPkgBlobT::operator=` (`??4MfSWDBPkgBlobT@@QEAAAEAU0@AEBU0@@Z`, 20 bytes): a memberwise copy of a 16-byte block (`movups`) and an 8-byte field at +0x10 (`movsd` through `xmm1`). Declaring the 8-byte field as `std::uint64_t` gives `mov`, and the candidate is 18 bytes against 20. Removed the definition; the `movsd` shape is not reproduced by an integer field.

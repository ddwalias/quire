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

## Counts

| Project | Original exports | Exact and exported | Parked | Blocked |
|---|---:|---:|---:|---:|
| `Quire.Native.Srvcmgrmt` | 808 | 56 | 0 | 0 |
| `Quire.Native.Limanifestmt` | 99 | 0 | 0 | 0 |
| `Quire.Native.ExitloggerAppSh` | 171 | 0 | 0 | 0 |
| `Quire.Native.TeleconUtils` | 10 | 0 | 0 | 0 |

## Remaining

Work in progress: remaining exports are listed below by family as batches land.

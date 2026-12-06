# Lane native-creo-2 checkpoint: lutilsmt, dlmmgrmt, asyncoremt (D36, D38)

- Owner: native Creo-2 worker (Orca task `task_7e8cfa9b0a31`, dispatch `ctx_e570596eadb5`).
- Branch: `feature/haiku-creo-2` (child worktree of `main`).
- Projects: `src/Quire.Native.Lutilsmt` (`lutilsmt.dll`, 207 exports), `src/Quire.Native.Dlmmgrmt` (`dlmmgrmt.dll`,
  177), `src/Quire.Native.Asyncoremt` (`asyncoremt.dll`, 861). Native `.vcxproj` with `.def`, pinned MSVC (v145,
  Release|x64), `/EHa` (D28). No `Quire.slnx` entry: the N1/N2 native projects have none either.
- Dependencies: none referenced yet. The batches so far are self-contained, so no `ProjectReference` and no manifest
  entries. Calls into sibling DLLs (Baselibmt, Rtlcoremt, Asyncoremt for Dlmmgrmt, Licommonmt and Srvcmgrmt for
  Lutilsmt) are not yet implemented.

## Exports

| Project | Original exports | Exact (in `.def`) | Parked | Blocked | Not yet done |
|---|---:|---:|---:|---:|---:|
| `Quire.Native.Lutilsmt` | 207 | 16 | 0 | 0 | 191 |
| `Quire.Native.Dlmmgrmt` | 177 | 9 | 0 | 3 | 165 |
| `Quire.Native.Asyncoremt` | 861 | 31 | 0 | 0 | 830 |

## Exact batches

- Batch 1 (lutilsmt): `IsCommEvHandlerRestricted` (both classes), `LocalMessageProcess`, `delayProcessing`,
  `getNtfType`, `LuInterface<AppDataRegistry>::GetInterface`, `LuPrintTraceback` `GetCalls`/`SetWait`/`SetUserCB`,
  `LuIntegratedEvp` `GetAllowedMsgTypes`/`MsgProcessingIsActive`/`MsgProcessingIsPending`,
  `LuPeer2PeerSession::IsInitialized`, `AppDataRegistry::Query`/`QueryData` (16).
- Batch 1 (dlmmgrmt): `ManagedOpaqueSession` `IsAuxSession`/`IsSelfConnected`/`IsServiceConnected`/`GetOwner`/`GetURI`,
  `btkSvcSession::IsRecoveredAfterCrash`, `btkSvcIdleStateMonitor::IsQuitting`, `btkInterface`/`btkIntfFactory`
  `operator==` (9).
- Batch 1 (asyncoremt): `btkEvObject` mask accessors, `IsActive`, `CanNotifyDirectly`; `btkThrAttrs` `operator!`,
  `operator bool`, `IsDetached`, `GetName`, `GetStackSize`, `GetInitialPriority`; `btkMsgEnvelope` version/from/to
  accessors and `CreateReply`; `btkMsgPeer::CountEndpoints`; `btkCommEndpoint` `IsOnLAN`/`IsOnLocalMachine`/`IsOnWAN`/
  `IsSecure`/`SetCapsBits`/`IsInProcess`; `btkEvBaseHandler` `operator==`, `DoDisableLow`, `DoEnableLow`;
  `btkEvCompletionQueue::operator==`; `btkAsyncDoneQueue::IsPending` (31).

Class layouts are declared as padding up to the offsets the code reads (`reserved` arrays, as in N2). A class with
virtual members starts its fields after an 8-byte vptr, and the padding counts it.

## Parked and blocked

- **`ret 0` bodies (3 bytes, C2 00 00), blocker for `dlmmgrmt`'s `btkSvcClntSessionRegistry::ChannelSession`,
  `btkDlmManager::PathList` and `PropertyList` destructors.** The same 3-byte shape is shared by many void stubs and
  destructors in all three DLLs (for example `SetTransport`, every `OnXxx` handler in `lutilsmt`, and the `btkEvPump`
  and `btkConnection` destructors in `asyncoremt`). Three source shapes measured: a virtual destructor with an empty
  body (`lea rax,[vftable]; mov [rcx],rax; ret`, 11 bytes), the same with a data member, and a `__declspec(dllexport)`
  class destructor (11 bytes each). The `/EHa` and `/EHsc` models give the same bytes. The three definitions are left
  out of the `.def` and the sources until a shape reproduces `ret 0`.

Not started: everything else, including the vtable-storing constructors and destructors (`lea` of a vftable, which need
the class's whole vtable emitted), functions that tail-call an import slot or a sibling function (need manifest entries
or sibling imports), and functions that read globals (need data targets in `internal-targets.json`).

## Gate

`python tools/validation/native_gate.py --base main --project Quire.Native.Asyncoremt --project Quire.Native.Dlmmgrmt
--project Quire.Native.Lutilsmt`: PASS; 56 checked (16 + 9 + 31), no failures, no unverified targets.

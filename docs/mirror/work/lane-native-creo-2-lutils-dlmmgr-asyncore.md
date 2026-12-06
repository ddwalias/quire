# Lane native-creo-2 checkpoint: lutilsmt, dlmmgrmt, asyncoremt (D36, D38)

- Owner: native Creo-2 worker (Orca task `task_7e8cfa9b0a31`, dispatch `ctx_e570596eadb5`).
- Branch: `feature/haiku-creo-2` (child worktree of `main`).
- Projects: `src/Quire.Native.Lutilsmt` (`lutilsmt.dll`, 207 exports), `src/Quire.Native.Dlmmgrmt` (`dlmmgrmt.dll`,
  177), `src/Quire.Native.Asyncoremt` (`asyncoremt.dll`, 861). Native `.vcxproj` with `.def`, pinned MSVC (v145,
  Release|x64), `/EHa` (D28). No `Quire.slnx` entry: the N1/N2 native projects have none either.
- Dependencies: `ProjectReference`s, with `ReferenceOutputAssembly` false as in N1 and N2, follow the assembly map:
  `Quire.Native.Asyncoremt` to Rtlcoremt and Baselibmt; `Quire.Native.Dlmmgrmt` to Rtlcoremt, Baselibmt and Asyncoremt;
  `Quire.Native.Lutilsmt` to Rtlcoremt, Baselibmt, Asyncoremt, Dlmmgrmt and Srvcmgrmt. No body calls a sibling yet, so
  the references only make the import libraries available. Licommonmt has no project on main and is not referenced.

## Exports

| Project | Original exports | Exact (in `.def`) | Parked | Blocked | Not yet done |
|---|---:|---:|---:|---:|---:|
| `Quire.Native.Lutilsmt` | 207 | 21 | 0 | 1 | 185 |
| `Quire.Native.Dlmmgrmt` | 177 | 14 | 3 | 0 | 160 |
| `Quire.Native.Asyncoremt` | 861 | 59 | 2 | 2 | 798 |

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

- Batch 2 (lutilsmt): `LuPeer2Peer::IsSafeToDestroy` (three counters at +0x54, +0x7C, +0x80), `LuInterface<AppDataRegistry>`
  copy assignment, `LuInterface_AppRegistry` copy and move assignment (defaulted out of line so they are emitted),
  `LuProcessNames::GetName` (5).
- Batch 2 (dlmmgrmt): `ManagedOpaqueSession::GetID` (a 16-byte `UniIdT` returned by value) and `GetSession`,
  `btkInterface::SetFactoryInfo` (3).
- Batch 2 (asyncoremt): `btkThrAttrs` constructor (member initializer, then `name[0]`: the original's store order),
  `btkMsgPeer::GetEndpoint`, `btkMsgEnvelope` `GetSequence`/`GetReplyOnSequence`/`AccessData`, `btkEvObject::GetBaseLogger`,
  `btkThread` `BindToProcessor`/`SetPriority`, `btkThrFactory::ShutdownAll`, `btkThrGroup::DoShutdown`,
  `btkMessage` `CreateBodyStream`/`SetLinkToBody`, `btkMsgTransport` `RegisterNew`/`UnRegister` (14).

- Batch 3 (asyncoremt): `btkEvCompletionQueue` `GetFailID`/`GetQueHandler`, `btkEvBaseHandler::GetEvent`, `btkMessage::GetSize`,
  `btkMsgChannel::EnableTunneling`, `btkMsgPeer::StripNonAccessibleEndpoints` (now virtual, so its padding is 0x20),
  `EvNotifyT` `GetOpaqueBase`/`GetOpaquePayload`, C wrappers `btkThrAttrs_GetInitialPriority`/`GetStackSize`/`IsDetached`/
  `GetStackAddr`/`SetStackAddr` and `btkThread_BindToProcessor` (14). Dlmmgrmt batch 3: `btkInterface::GetImplLevel` and
  `GetMinCompatLevel` (tagged factory pointer, word at +0x90/+0x92 of `IntfFactoryEntryT`) (2).
  Shape learned: a status result that is 0 or 0x23 by a null test compiles to `xor eax; mov ecx,23h; test; cmove` only
  when written as `if (p) return 0; return 0x23;`. The `if (!p) result = 0x23;` and ternary forms gave `cmovne`.

## Parked and blocked

- **`ret 0` bodies (3 bytes, C2 00 00), blocker for `dlmmgrmt`'s `btkSvcClntSessionRegistry::ChannelSession`,
  `btkDlmManager::PathList` and `PropertyList` destructors.** The same 3-byte shape is shared by many void stubs and
  destructors in all three DLLs (for example `SetTransport`, every `OnXxx` handler in `lutilsmt`, and the `btkEvPump`
  and `btkConnection` destructors in `asyncoremt`). Three source shapes measured: a virtual destructor with an empty
  body (`lea rax,[vftable]; mov [rcx],rax; ret`, 11 bytes), the same with a data member, and a `__declspec(dllexport)`
  class destructor (11 bytes each). The `/EHa` and `/EHsc` models give the same bytes. The three definitions are left
  out of the `.def` and the sources until a shape reproduces `ret 0`.

- **`btkThrAttrs::SetDetachState` and `SetStackSize` (parked).** Both store back with a read-modify-write
  (`and dword ptr [rcx+48h]`, `or dword ptr [rcx+48h],eax`, `xor edx,[rcx+48h]`), where the original loads `attributes`
  once into a register and stores once. Three source shapes measured per setter: the masked merge with the bool first
  and with the field first, a ternary for the bool, and the xor merge written with a temporary or inline. All gave the
  same 15-byte and 22-byte bodies (original 23 and 18). Left out of the `.def`.
- **`btkThrGroup::Cancel` (blocked).** Its original extent is 20 bytes: `mov eax,1C3h; ret`, two `int3`, then the
  adjustor thunk `movsxd rax,[rcx-4]; sub rcx,rax; jmp` of the second base. D26 counts the thunk as part of the
  extent, and no candidate of Cancel alone reproduces it. Blocker name: virtual members of `btkThrGroup` whose
  extents include a second-base adjustor thunk (the same shape as `LuProcessNames::FlushNum` in `lutilsmt`).
- **`btkThrAttrs::GetStackAddr` (blocked).** The original extent is 24 bytes: `mov rax,[rcx]; ret`, `int3` padding,
  then the leaf `mov rax,[rcx+270h]; ret` that is neither exported nor in the manifest. D26 fails the length
  rather than passing in part. Blocker name: an unrecorded neighbouring leaf (the manifest needs that function first).
- **`LuProcessNames::FlushNum` (blocked).** `add dword ptr [rcx+40h],edx; ret` followed by an adjustor thunk in the
  same extent, as for `Cancel`.

Not started: everything else, including the vtable-storing constructors and destructors (`lea` of a vftable, which need
the class's whole vtable emitted), functions that tail-call an import slot or a sibling function (need manifest entries
or sibling imports), and functions that read globals (need data targets in `internal-targets.json`).

## Remaining exports, by blocker (classified at batch 2)

Each unimplemented export is counted once under the first rule its original body matches. The categories name the
blocker that has to be lifted before the body can be written and compared; they are not a verdict on the function.

| Blocker | `lutilsmt` | `dlmmgrmt` | `asyncoremt` | What lifts it |
|---|---:|---:|---:|---|
| IMP: calls or jumps through an import slot | 97 | 64 | 290 | Sibling DLL linkage (Baselibmt, Rtlcoremt, Asyncoremt, Dlmmgrmt, Licommonmt, Srvcmgrmt) and CRT imports; a `ProjectReference` each, as in N1/N2 |
| CALL: tail call or call to an internal function not yet recorded | 24 | 17 | 79 | `native_targets.py` entries for the callee once it is implemented, or a parked entry (D29) |
| VC: virtual dispatch on a class whose layout is unmodeled | 17 | 18 | 110 | Declaring the class's full virtual table in order (vtable slots) |
| VT: stores a vftable pointer (constructors, destructors) | 12 | 6 | 49 | The class's whole vtable emitted with every slot defined |
| DATA: reads or writes a global or static | 0 | 7 | 12 | Data targets in `internal-targets.json` (N1 precedent) |
| R0: `ret 0` body (3 bytes) | 20 | 3 | 76 | The shape open in the parked note above |
| BODY: self-contained, source not yet written | 16 | 50 | 200 | Ordinary batches: write, build, gate |

Totals: 186 remaining in `lutilsmt` (21 exact), 165 in `dlmmgrmt` (12 exact), 816 in `asyncoremt` (45 exact).
Only the BODY rows are unblocked work today; the rest wait on sibling DLLs, internal targets, vtable emission or the
`ret 0` shape. The two blocked adjustor-thunk exports and the parked setters are counted under the rules above.

## Gate

`python tools/validation/native_gate.py --base main --project Quire.Native.Asyncoremt --project Quire.Native.Dlmmgrmt
--project Quire.Native.Lutilsmt`: PASS; 78 checked (21 + 12 + 45), no failures, no unverified targets (batch 2 run).

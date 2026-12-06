# Lane N2 checkpoint: baselibmt (D36)

- Owner: Lane N2 worker (Orca task `task_a220788ec1cd`).
- Branch: `feature/codex-native-n2`.
- Project: `src/Quire.Native.Baselibmt`, mapped to `baselibmt.dll` (7,642 exports); Release|x64, MSVC v145, `/EHa`.
- Dependencies: project references to `Quire.Native.Rtlcoremt` and `Quire.Native.Utfstrmt`.

## Exact batches

Batch 1, landed as `cb1c5cdca`: `BtkSubXConv` constructor, `Cleanup`, `Is2BIG`, `IsRawOp`, `Prepare`, `Set2BIG`, and `Succeeded` (7 exports). The native gate checked all 7 with no failures or unverified targets.

Batch 2, landed as `e47910dbe`: the remaining `BtkSubXConv` support family plus empty/default event, logger, stream-buffer, and handle accessors (93 exports). The native gate checked all 100 exports across both batches with no failures or unverified targets.

Batch 3, landed as `69d3c10de`: property getters for stream/socket addresses, software version fields, array size, and C stream port helpers (8 exports). The native gate checked all 108 exports with no failures or unverified targets.

Batch 4, landed as `fe39c7386`: pointer conversions for auto handles, auto pointers, string wrappers, OS handles, and thread objects (33 exports). The native gate checked all 141 exports with no failures or unverified targets.

Batch 5, landed as `c78fc8829`: `btkXArrayBase`/`btkMapBase` data-pointer accessors and small object-state getters (34 exports). The native gate checked all 175 exports with no failures or unverified targets.

Batch 6, landed as `3774df9be`: `nmsRecArrCount`, three null-default file/storage accessors, and `btkBaseArray::Count` (5 exports). The native gate checked all 180 exports with no failures or unverified targets.

Batch 7, landed as `86928526b`: true-returning file, event, and network callbacks plus `btkDummyLogStream::LogMessage` (9 exports). The native gate checked all 189 exports with no failures or unverified targets.

Batch 8, landed as `af14021d7`: `btkString::IsEmpty` and `btkZString::IsNull` (2 exports). The native gate checked all 191 exports with no failures or unverified targets.

Batch 9, landed as `6f93947d7`: five false-returning file, registry, HTTP, and process callbacks (5 exports).

Batch 10, landed as `6f93947d7`: `btkSWLabel`/`btkSWVersion` `Version`, `SubVersion`, and `RevNum` field getters (6 exports). The native gate checked all 202 exports with no failures or unverified targets.

Batch 11, landed as `ae2c9b21c`: `btkObject::GetError`/`IsError` and `btkRegistryData::GetLength` (3 exports). The native gate checked all 205 exports with no failures or unverified targets.

Batch 12, landed as `ade4b6981`: `btkDNSHeader::GetId`/`SetId` and `btkNetAddress::SetPortN` (3 exports). The native gate checked all 208 exports with no failures or unverified targets.

Batch 13, landed as `00008b8e6`: eight false-returning IP address, path parsing, time parsing, stream-buffer, and process helpers. The native gate checked all 216 exports with no failures or unverified targets.

Batch 14, landed as `4207d5a8e`: `btkErrorInfo::GetCode` (1 export). The native gate checked all 217 exports with no failures or unverified targets.

Batch 15, landed as `fb2813a7c`: `btkcStream::GetPeerHost` and `btkSearchPath::GetSearchPath` (2 exports). The native gate checked all 219 exports with no failures or unverified targets.

Batch 16, landed as `473c324ac`: C API `btkcIStreamGetHost` and `btkcOStreamGetHost` (2 exports). The native gate checked all 221 exports with no failures or unverified targets.

Batch 17, landed as `797da9009`: `btkMappedRegion::Base` and `btkAnonymousPipe::fd` pointer getters (2 exports). The native gate checked all 223 exports with no failures or unverified targets.

Batch 18, landed as `a603b2c20`: `btkPropertyMap::Count` and `btkFSList::GetSize` (2 exports). The native gate checked all 225 exports with no failures or unverified targets.

Batch 19, landed as `55d983eb5`: 25 `btkXArrayBase::GetSize` template specializations (25 exports). The native gate checked all 250 exports with no failures or unverified targets.

Batch 20, landed as `8aad95d85`: nine `btkMapBase::GetSize` template specializations (9 exports). The native gate checked all 259 exports with no failures or unverified targets.

Batch 21, landed as `f32661705`: `btkQueueBase::Size`, `btkStackBase::Size`, and `btkQueueImpl::_GetSize` (3 exports). The native gate checked all 262 exports with no failures or unverified targets.

Batch 22, landed as `504ee116e`: nine `IsEmpty` specializations across map, queue, stack, and XArray templates. The native gate checked all 271 exports with no failures or unverified targets.

Batch 23, landed as `04074b23b`: six `IsEmpty` accessors for C/wide string buffers, ZString, file-system entries, paths, and lists. The native gate checked all 277 exports with no failures or unverified targets.

Batch 24, landed as `a433842f3`: protected nonvirtual `btkObject::ClearError` and `SetError` (2 exports). The native gate checked all 279 exports with no failures or unverified targets.

Batch 25, landed as `a2f12be46`: `btkNMSPingProcessor::SetOnWaitCount` and `btkNMSServerProxy::UsePortN` (2 exports). The native gate checked all 281 exports with no failures or unverified targets.

Batch 26, landed as `5dbf8f38a`: `btkSocket::GetError`, `btkProcess::GetId`, and `btkRegistryMSNode::GetMSWindowsError` (3 exports). The native gate checked all 284 exports with no failures or unverified targets.

Batch 27, landed as `1e5eae653`: `btkErrorInfo::SetInfo` and `SetInfov` (2 exports). The native gate checked all 286 exports with no failures or unverified targets.

Batch 28, landed as `eed64bfaf`: ten direct field reset/update methods for HTTP headers, spin-lock ownership, thread/event state, logger options, array iterators, and queue state. The native gate checked all 296 exports with no failures or unverified targets.

Batch 29, landed as `10428ded4`: `TreeNodeT::IsEmpty` and `btkDNSMessage::IsEmpty` (2 exports). The native gate checked all 298 exports with no failures or unverified targets.

Batch 30, landed as `29b9f2c86`: `btkFSPath::IsDenormalized` (1 export). The native gate checked all 299 exports with no failures or unverified targets. The related high-bit path flags still need a byte-matching source form.

Batch 31, landed as `7e466db27`: 11 DNS buffer/header, string buffer null, and raw buffer data accessors. The native gate checked all 310 exports with no failures or unverified targets.

Batch 32, landed as `5fc034149`: eight identity-returning event, file-entry, and network-event getters. The native gate checked all 318 exports with no failures or unverified targets.

Batch 33, landed as `b3ab92eac`: seven `btkIOSerializer::SizeOf` and seven `btkStreamBase::SizeOf` forwarding overloads (14 exports). The native gate checked all 332 exports with no failures or unverified targets.

Batch 34, landed as `a7cfafa3c`: `xfakebuf::GetBufSize` (1 export). The native gate checked all 333 exports with no failures or unverified targets.

Batch 35, landed as `163db0003`: five field accessors for `btkSelectEvent`, `btkMOEvent`, `btkWinHTTPConnection`, and `MOHandles`. The native gate checked all 338 exports with no failures or unverified targets.

Batch 36, landed as `5d52f5dfe`: `btkMFSEntry` field accessors (`GetName`, `GetParent`, `IsDir`, and existing-layout `GetFileSys`) plus `btkServerSocket::GetAcceptSocket` (5 exports). The native gate checked all 342 exports with no failures or unverified targets.

Batch 37, landed as `2d81f57e5`: `btkMemDir::GetContents`, `btkICLStream::GetIXStreamBuf`, `btkRegistryUnixNode` map accessors, and `ftpReply::GetText` (5 exports). The native gate checked all 347 exports with no failures or unverified targets.

Batch 38, landed as `f6ffbfd12`: `btkLogger::GetFullParentId` and `btkStreamBase` status/open accessors (`IsBad`, `IsGood`, `IsOpen`; 4 exports). The native gate checked all 351 exports with no failures or unverified targets. `IsEof` was removed after its bool-return code shape differed from the original.

Batch 39, landed as `1651af377`: `thrThread` data and callback getters (4 exports). The native gate checked all 355 exports with no failures or unverified targets.

Batch 40, landed as `61a0aba02`: `btkDNSHeader` opcode/response/query accessors and `btkNMSRecord::IsInternal` (4 exports). The native gate checked all 359 exports with no failures or unverified targets.

Batch 41, landed as `d868f1489`: eight stream-buffer field accessors (`fd`, `getLength`, `is_itimeout`, `is_opened`, and `is_timeout`). The native gate checked all 367 exports with no failures or unverified targets.

Batch 42, landed as `750167dd9`: seven state getters across `btkBaseEvent`, `btkFSEntryInfo`, sockets, and registry wrappers (`IsSignaled`, `IsInit`, `IsOpen`, `IsOpened`, `IsReadOnly`). The native gate checked all 374 exports with no failures or unverified targets.

Batch 43, landed as `7debf487a`: `btkNMSRecord::IsAssociated`, `btkProperties::PropField` flag getters, and `btkDNSHeader::SetQuery` (4 exports). The native gate checked all 378 exports with no failures or unverified targets.

Batch 44, landed as `ff60de3a2`: two `btkSetBase::GetSize` specializations (event-pointer and string sets). The native gate checked all 380 exports with no failures or unverified targets.

Batch 45, landed as `2829dd0a8`: three `btkFSEntryInfo` accessors (`GetFileSize`, `GetModTime`, and `IsSymbolicLink`). The native gate checked all 383 exports with no failures or unverified targets.

Batch 46, landed as `510567a99`: `btkLogger::GetId`, `btk_httpstream_event::GetInfo`, `btkNetBaseConnectionEvent::GetServer`, and `btkSocketStream::GetStreamSocket` (4 exports). The native gate checked all 387 exports with no failures or unverified targets.

Batch 47, landed as `fdfbcd6f1`: `btkICLStream::GetITimeout` and `SetWaitTick`, plus `btkNetBaseServer::GetTimeSlice` and `SetTimeSlice` (4 exports). The native gate checked all 391 exports with no failures or unverified targets.

Batch 48, landed as `3ba112151`: `btkTimeval` default constructor and copy, `int`, and `long` assignment overloads (4 exports). The native gate checked all 395 exports with no failures or unverified targets.

Batch 49, landed as `7fe5eb73e`: mutable and const `btkTimeval::operator&` (2 exports). The native gate checked all 397 exports with no failures or unverified targets.

Batch 50, landed as `ace1a84b2`: `btkTimeval::IsInfinite`, `mksec`, `nsec`, and private `usecs` (4 exports). The native gate checked all 401 exports with no failures or unverified targets.

Batch 51, landed as `7ee4add86`: three `btkTimeval` equality operators (timeval/timeval, timeval/int, and int/timeval). The native gate checked all 404 exports with no failures or unverified targets.

Batch 52, landed as `6208d7946`: `btkTimeval::operator!=(btkTimeval, int)`, which calls the exported equality overload and negates it. The native gate checked all 405 exports with no failures or unverified targets.

Batch 53, landed as `5f0b459dc`: `btkTimeval::msec`, converting seconds and microseconds to milliseconds (1 export). The native gate checked all 406 exports with no failures or unverified targets.

Batch 54, landed as `7052b4c03`: `btkTimeval::sec` (1 export). The native gate passed with 406 functions checked and no failures or unverified targets.

Batch 55, landed as `bc844e628`: `btkTimeval::GetTimeOfDay`, using the original `_ftime64` call and converting milliseconds to microseconds (1 export). The native gate checked 407 functions with no failures or unverified targets.

Batch 56, landed as `4dce07777`: `btkTimeval::ToDouble` (1 export) plus an internal-target entry for the referenced 8-byte `1,000,000.0` constant at RVA `0x1020a0`. The native gate checked 409 functions and targets with no failures or unverified targets.

Batch 57, landed as `25b80868d`: `btkTimeval::FromDouble`, converting seconds and the fractional component to microseconds (1 export). The native gate checked all 410 functions and targets with no failures or unverified targets.

Batch 58, landed as `0b11a8354`: `btkMappedRegion` default/copy constructors, destructor, copy assignment, and equality (5 exports). The native gate checked 414 functions with no failures or unverified targets.

Batch 59, landed as `d51dce07c`: `btkMappedRegion::Invalidate` (1 export). The native gate checked 415 functions with no failures or unverified targets.

Batch 60, landed as `208c390c7`: `btkMemMapping::InvalidateRegion` (1 export). The native gate checked 416 functions with no failures or unverified targets.

Batch 61, landed as `f59e48788`: `btkTimeval` copy constructor (1 export). The native gate checked 417 functions with no failures or unverified targets.

Batch 62, landed as `d7fdad620`: `btkMappedRegion::Base` and `Length` (2 exports). The native gate checked 417 functions with no failures or unverified targets.

Batch 63, landed as `6d3ff0f43`: `btkFSEntryInfo::Uninit` (1 export). The native gate checked 418 functions with no failures or unverified targets.

Batch 64, landed as `7d301554b`: constant `MapRC` overloads for `btkFLock`, `btkMutex`, `btkSemaphore`, and `btkThrEvent` (7 exports). The native gate checked 425 functions with no failures or unverified targets.

Batch 65, landed as `521a408aa`: 20 constant-return helpers across serializers, stream and HTTP callbacks, and `btkNetBaseServer` (20 exports). The native gate checked 445 functions with no failures or unverified targets.

Batch 66, landed as `45acc3e94`: `btkFLock::DoesOwnHandle`, `btkSpinLock::DoesOwnHandle`, and `btkStreamBase::GetSerializer` (3 exports). The native gate checked 448 functions with no failures or unverified targets.

Batch 67, landed as `3c3798c68`: `thrMutex::IsInitialized`, `xipipebuf::IsITimeout`, `xsocketbuf::IsITimeout`, `xstreambuf::IsEof`, and `btkWinHTTPConnection::UsesAutoProxy` (5 exports). The native gate checked 453 functions with no failures or unverified targets.

Batch 68, landed as `a8aa1670e`: `BlobImplT::Data` (1 export). The native gate checked 454 functions with no failures or unverified targets.

Batch 69, landed as `58de3a4e6`: `btkSBSFunc::clen` and `uriGetEscapedSize` (2 exports). The native gate checked 456 functions with no failures or unverified targets.

Batch 70, landed as `c5d7f591f`: `_stat64` file metadata accessors, `btkMTSession` and `btkImplLogStream` state getters, stream overflow, and storage creation (7 exports). The native gate checked 463 functions with no failures or unverified targets.

Batch 71, landed as `3fd7343cc`: `btkOPipeStream::GetOHandle`, `btkOStream::GetOStreamBuf`, and three condition/thread field wrappers (5 exports). The native gate checked 468 functions with no failures or unverified targets.

Batch 72, landed as `5071cdae8`: `dsXArray<trap>::GetDataPtr` and the `std::basic_string<char>::size` specialization (2 exports). The native gate checked 470 functions with no failures or unverified targets.

Batch 73, landed as `d36081f7a`: `std::vector<btkImplLogger*>::_Unchecked_end` (1 export). The native gate checked 471 functions with no failures or unverified targets.

Batch 74, landed as `ada793d06`: `std::_Tree<std::string, std::string>::size` (1 export). The native gate checked 472 functions with no failures or unverified targets.

Batch 75, landed as `a37ff026f`: `std::_Narrow_char_traits<char, int>::eof` (1 export). The native gate checked 473 functions with no failures or unverified targets.

Batch 76, landed as `11f5b52a2`: `dsXArray<trap>::GetSize` (1 export). The method reads its containing object's size before the adjusted subobject pointer; the native gate checked 474 functions with no failures or unverified targets.

Batch 77, landed as `21bcc634a`: standard-library pointer utilities (`std::addressof`, `std::_Unfancy`, and `std::forward`, 11 exports). Explicit template instantiations reproduce the original wrapper bodies; the native gate checked 485 functions with no failures or unverified targets.

Batch 78, landed as `46b14de78`: `std::_Get_size_of_n<true>` and `std::_Convert_size<size_t, size_t>` (2 exports). Both are identity conversions in the original; the native gate checked 487 functions with no failures or unverified targets.

Batch 79, landed as `4aa8df800`: additional `std::addressof` specializations for the map tree, tree node/value, pair, container proxy, string storage, and string buffer (8 exports). The native gate checked 495 functions with no failures or unverified targets.

Batch 80, landed as `2688b56d0`: `std::_Construct_in_place` and `std::_Destroy_in_place` specializations for pointer and tree node types (9 exports). Their original bodies reproduce through explicit template instantiation; the native gate checked 504 functions with no failures or unverified targets.

Batch 81, landed as `c7901e92a`: default and value constructors for the instantiated `btkAutoHandle` and `btkAutoPtr` types (19 exports). The native gate checked 523 functions with no failures or unverified targets.

Batch 82, landed as `cef3cf4ae`: the `btkAutoPtr` move constructor and pointer constructors for `LogStackAnchorT` and `btkLogger` specializations (4 exports). The native gate checked 527 functions with no failures or unverified targets.

Batch 83, landed as `8cb69db93`: `btkAutoHandle` and `btkAutoPtr` value/release, assignment, comparison, dereference, address, and `std::move` helpers (42 exports). The native gate checked 569 functions with no failures or unverified targets.

Batch 84, landed as `e50f28d82`: `btkUBuf` size, attachment, buffer-size, and reference-count accessors (4 exports). Their field and allocation-header reads match the original; the native gate checked 573 functions with no failures or unverified targets.

Batch 85, landed as `65fe66723`: `btkWinHTTPStreamBuf::IsITimeout` and `xbrowserstreambuf::IsITimeout` (2 exports). Both read the timeout byte at offset `0xE8`; the native gate checked 575 functions with no failures or unverified targets.

Batch 86, landed as `a0735911b`: `btkStreamBase::IsEof`, `std::vector<btkImplLogger*>::_Unchecked_begin`, three narrow-character trait helpers, `btkRefCountable::Ptr<CryptorT>` move/arrow/value wrappers, and `std::move` wrappers for tree, string, allocator, and version types (20 exports). The native gate checked 595 functions with no failures or unverified targets.

Batch 87, landed as `88ee200d0`: `std::forward` wrappers for tree nodes, strings, allocators, paths, logger pointers, and tuple helpers (16 exports). The native gate checked 611 functions with no failures or unverified targets.

Batch 88, landed as `9d03801ca`: `std::_To_address` and `std::_Get_unwrapped` wrappers for `btkFSPath**` and `btkImplLogger**` (4 exports). The native gate checked 615 functions with no failures or unverified targets.

Batch 89, landed as `b80027d05`: `std::exchange` wrappers for tree-node and container-proxy pointers (2 exports). The native gate checked 617 functions with no failures or unverified targets.

Batch 90, landed as `dca9e4f5a`: `std::_Idl_distance` for `btkFSPath**` and `std::forward_as_tuple` for empty and string rvalue tuples (3 exports). The native gate checked 620 functions with no failures or unverified targets.

Batch 91, landed as `467f6ea2f`: `std::exchange<std::_Facet_base*>` and `std::max` for `char*` and `size_t` (3 exports). The native gate checked 623 functions with no failures or unverified targets.

Batch 92, landed as `875284538`: container-proxy construction/unfancy and logger-pointer `std::_Unfancy_maybe_null` (3 exports). The native gate checked 626 functions with no failures or unverified targets.

Batch 93, landed as `6bb482b07`: `std::exchange` for a tree-node pointer lvalue (1 export). The native gate checked 627 functions with no failures or unverified targets.

Batch 94, landed as `f365f17b2`: allocator-based `std::_Destroy_range` for `std::allocator<btkImplLogger*>` (1 export). The native gate checked 628 functions with no failures or unverified targets.

Batch 95, landed as `49c654074`: `_Release` for the path-pointer and logger-pointer uninitialized-backout helpers (2 exports). The native gate checked 630 functions with no failures or unverified targets.

Batch 96, landed as `19331300f`: constructors and `_Emplace_back` for path-pointer and allocator-backed logger-pointer uninitialized-backout helpers (4 exports). The native gate checked 634 functions with no failures or unverified targets.

Batch 97, landed as `f44113fa5`: destructors for the path-pointer and allocator-backed logger-pointer uninitialized-backout helpers (2 exports). The native gate checked 636 functions with no failures or unverified targets.

Batch 98, landed as `a6dcb4d12`: pointer-range verification and `std::_Copy_memmove` for path and logger pointers (3 exports). The native gate checked 639 functions with no failures or unverified targets.

Batch 99, landed as `5333e7769`: `std::min<size_t>` and `std::forward` for facet pointers (2 exports). The native gate checked 641 functions with no failures or unverified targets.

Batch 100, landed as `0611ceba9`: `std::endl` and `std::ends` for narrow streams (2 exports). The native gate checked 643 functions with no failures or unverified targets.

Batch 101, landed as `316eea307`: allocator propagation and wrapped-iterator update for the tree allocator and path pointers (2 exports). The native gate checked 645 functions with no failures or unverified targets.

Batch 102 exploration produced no exact exports; after reverting candidates, the native gate checked 645 functions with no failures or unverified targets.

Batch 103, landed as `3cf09dac5`: uninitialized value-construction helper for path pointers (1 export). The native gate checked 647 functions with no failures or unverified targets.

Batch 104, landed as `9edd989bf`: allocator deallocation and object deletion for container proxies (2 exports). The native gate checked 649 functions with no failures or unverified targets.

Batch 105, landed as `a76b29289`: tree-node free-list release helper (1 export). The native gate checked 650 functions with no failures or unverified targets.

Batch 106, landed as `6162d08f6`: byte compare/copy/move and wide-character copy/move helpers (5 exports). The native gate checked 655 functions with no failures or unverified targets.

Batch 107, landed as `96bda07f1`: empty logging callbacks for dummy/stdout streams and logger substreams (14 exports). The native gate checked 669 functions with no failures or unverified targets.

Batch 108, landed as `ebb31a6dd`: empty cleanup callbacks for stream buffers and the no-op timeout setter (7 exports). The native gate checked 676 functions with no failures or unverified targets.

Batch 109, landed as `918131424`: empty lifecycle hooks for streams, events, sockets, iterators, and memory file systems (14 exports). The native gate checked 690 functions with no failures or unverified targets.

Batch 110, landed as `96dbb1d58`: empty string-buffer registry callbacks, empty delete helpers, and the stream timeout setter (5 exports). The native gate checked 695 functions with no failures or unverified targets.

Batch 111 exploration produced no exact exports; after reverting candidates, the native gate checked 695 functions with no failures or unverified targets.

Batch 112, landed as `e6ade9abf`: the multibyte conversion helper destructor (1 export). The native gate checked 696 functions with no failures or unverified targets.

Batch 113, landed as `a2d1b0bf3`: `ScopeGuard` and `AutoCloser` pointer assignment and detach helpers (6 exports). The native gate checked 702 functions with no failures or unverified targets.

Batch 114, landed as `5adedbb86`: stream EOF and status flag updates (3 exports). The native gate checked 705 functions with no failures or unverified targets.

Batch 115, landed as `e8076c6c5`: `btkUBuf` pointer attach and detach helpers (2 exports). The native gate checked 707 functions with no failures or unverified targets.

Batch 116, landed as `b5e54beb3`: dummy logger nested/sibling creation stubs (2 exports). The native gate checked 709 functions with no failures or unverified targets.

Batch 117, landed as `9ecafc123`: invalid process and socket stream handle sentinels (4 exports). The native gate checked 713 functions with no failures or unverified targets.

Batch 118, landed as `25ff3bac0`: software-version constant data for labels and versions (8 exports). The native gate checked 721 functions with no failures or unverified targets.

Batch 119, landed as `171beb42d`: no-op assignment operators for logging, object, memory, and property types (12 exports). The native gate checked 733 functions with no failures or unverified targets.

Batch 120, landed as `8be4b55fd`: idle and select-event callbacks (2 exports). The native gate checked 735 functions with no failures or unverified targets.

Batch 121, landed as `184c82fd0`: character conversion size accessors and the stream buffer size setter (5 exports). The native gate checked 740 functions with no failures or unverified targets.

Batch 122, landed as `114099dd0`: registry node subkey and value count accessors (2 exports). The native gate checked 742 functions with no failures or unverified targets.

Batch 123 exploration produced no exact exports; after reverting candidates, the native gate checked 742 functions with no failures or unverified targets.

Batch 124, landed as `b5ba2ca2d`: local logger release callback (1 export). The native gate checked 743 functions with no failures or unverified targets.

Batch 125, landed as `4fe0ebd52`: empty queue state predicate (1 export). The native gate checked 744 functions with no failures or unverified targets.

Batch 126, landed as `15b7a6b13`: socket stream buffer error accessor (1 export). The native gate checked 745 functions with no failures or unverified targets.
Batch 127, landed as `564a7d5cd`: `pointer_traits<char*>::pointer_to` and the char allocator copy-selection helper (2 exports). The native gate checked 747 functions with no failures or unverified targets.
Batch 128, landed as `2b82f23e6`: `btkMBStrFunc::PrintfConv::GetResult` (1 export). The native gate checked 748 functions with no failures or unverified targets.
Batch 129, landed as `2b7e4f5d8`: `btkMemMapping` copy constructor and `Event_GetWaitHandle` (2 exports). The native gate checked 750 functions with no failures or unverified targets.
Batch 130, landed as `bc6880980`: `btkProperties` default and copy constructors with the original `novtable` layout (2 exports). The native gate checked 752 functions with no failures or unverified targets.
Batch 131 exploration produced no exact exports; after reverting map indexed accessors, the native gate still checked 752 functions with no failures or unverified targets.
Batch 132, landed as `4a9c05a66`: size getters for `btkCBuf`, `btkWBuf`, `btkString`, `btkWString`, `btkWZString`, and `btkZString` (6 exports). The native gate checked 758 functions with no failures or unverified targets.
Batch 133, landed as `3cee9d72f`: `dsArrayIter<trap>::MoveToNext` and `TreeNodeT::Retain` (2 exports). The native gate checked 760 functions with no failures or unverified targets.
Batch 134, landed as `684dc3082`: narrow/wide URI `is 8-bit`, `is digit`, and `is escape` predicates (5 exports). The native gate checked 765 functions with no failures or unverified targets.
Batch 135, landed as `7ed9db01d`: narrow/wide URI hexadecimal digit predicates (2 exports). The native gate checked 767 functions with no failures or unverified targets.
Batch 136 exploration produced no exact exports; after reverting URI nibble encode/decode candidates, the native gate still checked 767 functions with no failures or unverified targets.
Batch 137, landed as `9551e0f42`: `btkHTTPStreamBase::GetStatus`, `IsChunked`, `btkPathTree::IsDangling`, and `TreeNodeT::IsRoot` (4 exports). The native gate checked 771 functions with no failures or unverified targets.
Batch 138, landed as `fc8bd6e58`: `IsEof` and `IsSuccess` status comparisons (2 exports). The native gate checked 773 functions with no failures or unverified targets.
Batch 139, landed as `f93fa83ab`: both software-version `IsDefined` predicates and `btkCheckedMemoryBuffer::setCheckBufSize` (3 exports). The native gate checked 776 functions with no failures or unverified targets.
Batch 140, landed as `c09fb4437`: `_External_Event::IsCreated`, `btkMemoryArray::IsOpen`, and `btkRegistry::IsReadOnly` (3 exports). The native gate checked 779 functions with no failures or unverified targets.
Batch 141, landed as `fe4d7cc35`: `btkFileLogStream::GetLogCount`, `btkImplLogStream::GetVerboseLevel`, and `btkRegistryKey::IsReadOnly` (3 exports). The native gate checked 782 functions with no failures or unverified targets.
Batch 142, landed as `dfc2ebb89`: `btkFileLogStream::GetFullBaseName` (1 export). The native gate checked 783 functions with no failures or unverified targets.
Batch 143, landed as `e16ba727c`: `btkHTTPStreamBase::GetRequest` (1 export). The native gate checked 784 functions with no failures or unverified targets.
Batch 144, landed as `ba4bb1c3c`: `btkHTTPStreamBase::GetResponseStream` (1 export). The native gate checked 785 functions with no failures or unverified targets.
Batch 145, landed as `3d31dea7a`: `MOHandles::GetIndex` (1 export). The native gate checked 786 functions with no failures or unverified targets.
Batch 146, landed as `49d0733c0`: `ListeningStream::IsExpired` and the private `btkDNSDomainListFactory::IsOpen` (2 exports). The native gate checked 788 functions with no failures or unverified targets.
Batch 147, landed as `ea8e10570`: `ftpReply::IsPreliminaryOk` (1 export). The native gate checked 789 functions with no failures or unverified targets.
Batch 148, landed as `efe75d37e`: `btkWinHTTPStreamBuf::GetBufSize` and `xbrowserstreambuf::GetBufSize` (2 exports). The native gate checked 791 functions with no failures or unverified targets.
Batch 149, landed as `b96e38be7`: Win32 event, process, and thread API forwarding wrappers (14 exports). The native gate checked 805 functions with no failures or unverified targets.
Batch 150, landed as `f84896415`: wide string helper and multibyte string forwarding wrappers, narrow and wide case compare, span, lower/upper, and narrow `strcspn` (16 exports). The native gate checked 821 functions with no failures or unverified targets.
Batch 151, landed as `705e039b1`: narrow and wide `strspn`, and narrow/wide string lower/upper helpers (6 exports). The native gate checked 827 functions with no failures or unverified targets.
Batch 152, landed as `8b65c56f2`: six allocator `operator new` forwarders, `btkDNSMessage::Free`, and `btkStdAllocatorBase`/`btkSysAllocatorBase::Free` (9 exports). The native gate checked 836 functions with no failures or unverified targets.
Batch 153, landed as `7f689f38f`: 30 narrow file, directory, and registry API forwarding exports (30 exports). The native gate checked 866 functions with no failures or unverified targets.
Batch 154, landed as `77bbb12a3`: the `AllocChars<char>` and wide `Strcspn` forwarders plus four byte-order conversion exports (6 exports). The native gate checked 872 functions with no failures or unverified targets.
Batch 155, landed as `8615814eb`: `btkSysAllocatorBase::ReAlloc` and native mutex `Lock`/`Unlock` (3 exports). The native gate checked 875 functions with no failures or unverified targets.
Batch 156 landed as `64c2d44de`: MASM import thunks for the two `btkAoCasPtr` specializations and `btkAoSwapPtr` (3 exports). The native gate checked 878 functions with no failures or unverified targets.

Batch 157 landed as `2f322c1a7`: 100 aliases for exports sharing an original code RVA with an already implemented body (including six allocator delete wrappers aliased to `btkSysFree`). The candidate DLL exported every alias; 94 aliases matched raw bytes and the six allocator aliases resolve to `btkSysFree` through sibling ordinal 531 (`btkSysFree @531` in Rtlcoremt). Two STL copy aliases were excluded because their helper targets differ. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (878 object functions checked).

Batch 158 landed as `237e2ee8f`: 80 more aliases for exports sharing original bodies with implemented exports. All 80 exports appeared in the candidate DLL; 77 matched raw bytes, and the three CRT jump aliases resolve to the same `memcmp`, `memcpy`, and `memmove` imports as the original. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (878 object functions checked).

Batch 159 landed as `7be4a4530`: `thrMutexNative` destructor import thunk (1 export), reproducing the seven-byte `DeleteCriticalSection` jump with a MASM thunk. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (879 object functions checked).

Batch 160 landed as `db516d9a0`: `File_GetSize` CRT import thunk (1 export), targeting `_filelengthi64` as in the original seven-byte jump. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (880 object functions checked).

Batch 161: `thrStartupInfo::operator delete` and `_mbschr` CRT import thunks (2 exports), targeting `free` and `_mbschr` as in their original seven-byte jumps. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (882 object functions checked).

Batch 162: narrow `strchr`/`strrchr` and wide `wcschr`/`wcsrchr` CRT forwarding family, including both `strrchr` exports sharing one implementation (5 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (886 object functions checked); no remaining mismatches in this run.

Batch 163: `memchr`, narrow `strstr`, and wide `wcsstr` CRT forwarding exports (3 exports), each matching the original five-byte relative jump to its CRT import thunk. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (889 object functions checked).

Batch 164: `FreeByCxxArrDelete` narrow/wide and global array/scalar delete forwarding exports, `std::_Default_allocate_traits::_Allocate`, and `btkProcess::GetCurrentId` (8 exports). The C++ operator thunks and Win32 process-ID import thunk match their original targets; `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (896 object functions checked).

Batch 165: `std::_Uninitialized_copy_unchecked` and `std::uninitialized_copy` for path pointers now alias the already verified `std::_Copy_memmove` body at the same original RVA (2 exports). The original copy body is 48 bytes and calls the `memmove` import thunk; `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (896 object functions checked).

Batch 166: three NMS record/service C forwarding exports now jump to their existing implemented methods (`GetNHeaders`, `IsAssociated`, and `UsePortN`) (3 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (899 object functions checked).

Batch 167: `btkFSPath::HasHost`, `HasTail`, and `HasVolume` use the original flag fields and predicates (3 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (902 object functions checked).

Batch 168: `DirList_Name` returns the inline `DIRLIST::name` field at offset `0x2c` (1 export). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (903 object functions checked).

Batch 169: `btkCBuf` and `btkWBuf` narrow/wide `MemCpy` and `MemMove` forwarding helpers preserve the original length conversion and CRT targets (4 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (907 object functions checked).

Batch 170: `elogStream::Disable` clears the byte at object offset 0 (1 export). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (908 object functions checked).

Batch 171: `elogStream::Enable` sets the state byte and stores its callback at offset `0x8` (1 export); the gate also rechecked `Disable`. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (909 object functions checked).

Batch 172: `btkFSPath::IsAbsolute` applies the signed flag test to `absoluteFlags` (1 export). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (910 object functions checked).

Batch 173: `thrThread::SetData` stores the pointer at offset `0x30`, and `thrThread_SetData` exports the same implementation (2 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (911 object functions checked).

Batch 174: `btkNetThread::SignalStream` and `btkPipedProcess::StdIn` return embedded stream references at offsets `0x30` and `0x28` (2 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (913 object functions checked).

Batch 175: `btkOneIPAddressFactory::Open` copies the state byte at offset `0x9` to `0x8`, and `Close` clears the byte at `0x8` (2 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (915 object functions checked).

Batch 176: `httpCookie::SetDiscard` and `SetSecure` set their flag bits and byte fields at offsets `0x28` and `0x50` (2 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (917 object functions checked).

Batch 177: narrow character equality, narrow integer-type equality, and `WouldBlock` now compare their original values (3 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (920 object functions checked).

Batch 178: `btkStreamBase::ClearState` clears the requested bits from the status field at offset `0x1C` (1 export). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (921 object functions checked).

Batch 179: `thrThread::OnExecute` and `OnUnhandled` tail-call their stored callbacks at offsets `0x10` and `0x18` (2 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (923 object functions checked).

Batch 180: `thrThread::SetOnExecute`, `SetOnTerminate`, and `SetOnUnhandled` return and replace their stored callbacks (3 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (926 object functions checked).

Batch 181: the three `thrThread_SetUser*` exports return and replace their callback pointers at offsets `0x78`, `0x88`, and `0x80` (3 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (929 object functions checked).

Batch 182: `thrThread_GetUserTerminate` and `GetUserUnhandled` read their callback pointers at offsets `0x88` and `0x80` (2 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (931 object functions checked).

Batch 183: `btkStreamBase::operator!` reports closed or failed state (1 export). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (932 object functions checked).

Batch 184: `btkStreamBase::CheckIORC` maps serializer statuses 2, 3, and 4 to stream states 1, 4, and 2; the virtual destructor declaration preserves the original `SetState` vtable slot (1 export). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (933 object functions checked).

Batch 185: `btkStreamBase::Use` stores the serializer pointer and dispatches `OnUseSerializer` (1 export). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (934 object functions checked).

Batch 187: `btkNetThread::ControlStream` and `btkPipedProcess::StdOut` return embedded stream references at offsets `0xD0` and `0xB0` (2 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (936 object functions checked).

Batch 188: `btkFSEntry::IsAbsolute` applies the signed test to the flag word at offset `0x24` (1 export). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (937 object functions checked).

Batch 189: `btkFSPath::IsRoot` checks its signed absolute flag and compares `rootFlags` with `size` (1 export). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (938 object functions checked).

Batch 190: `btkFSEntry::IsSymbolicLink` and both `btkFSPath::ParseOpaque` overloads were rechecked directly against the native exports; each Release body is exactly 3 bytes with no relocations or unverified targets. The two `btkOneIPAddressFactory` sockaddr copy members remain parked by name: `SetIPAddress(sockaddr_in6)` has a 28-byte original (20-byte memcpy and 26-byte explicit-copy candidates), and `GetNextSockAddress` has a 39-byte original (31-byte memcpy and 37-byte explicit-copy candidates). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (938 object functions checked).

Batch 191: `thrCThread::OnExecute` tail-calls its callback at object offset `0x78` (1 export, ordinal 4817). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (939 object functions checked).

Batch 192: placement `operator new(std::size_t, void*)` returns its second argument (1 export, ordinal 1787); the MASM body matches the original `mov rax, rdx; ret` four-byte sequence. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (940 object functions checked).

Batch 193: `btkOCLStream::DoInit` stores its `xstreambuf*` parameter at object offset `0x8` (1 export, ordinal 3578); the five-byte store/return matches. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (941 object functions checked).

Batch 194: `EnvDataT<char>::VarsToData` returns the header at `variables - 0x10` (1 export, ordinal 5999), matching the original five-byte LEA/RET body. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (942 object functions checked).

Batch 195: `std::deque<btkFSPath>::_Mysize` returns the size reference at object offset `0x20` (1 export, ordinal 6261); a direct MASM definition matches the original five-byte LEA/RET body after the private STL specialization did not emit the symbol. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (943 object functions checked).

Batch 196: `Cmp_integers` returns `*left - *right` (1 export, ordinal 6978), matching the original five-byte integer load/subtract/return body. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (944 object functions checked).

Batch 197: `btkNMSRecord::GetFieldName` reads the name pointer from its 16-byte field record (ordinal 3964), and `nmsRecGetFieldName` tail-jumps to it (ordinals 7372; 2 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (946 object functions checked).

Batch 198: `btkNMSRecord::GetFieldValue` reads the value pointer at offset `0x8` in its 16-byte field record, and `nmsRecGetFieldValue` tail-jumps to it (ordinals 3965 and 7373; 2 exports). `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (948 object functions checked).

Batch 199 reverified five NMS record parks by original Release extent (77–283 bytes); the native gate remained clean at 948 checked functions.

Batch 200 reverified eight NMS service-wrapper parks by original Release extents (55–533 bytes); each C wrapper is a five-byte jump into the named method, and the native gate remained clean at 948 checked functions.

Batch 201 reverified the file-entry access family and the empty-string-buffer thunk by original Release bytes; the native gate remained clean at 948 checked functions.

- `btkOneIPAddressFactory::SetIPAddress(sockaddr_in6)` and `GetNextSockAddress` remain parked: their 28- and 39-byte originals copy a 16-byte prefix and trailing scalars around an availability flag; `memcpy` candidates were 20 and 31 bytes, and explicit unaligned 16+8+4 copies were 26 and 37 bytes.
- `btkNMSRecord::Add` / `nmsRecAdd` remain parked: the 283-byte method constructs temporary strings and calls the record insertion path; the current record model has no matching conversion or allocation helpers (C wrapper ordinal 7365).
- `btkNMSRecord::Clear` / `nmsRecClear` remain parked: the 226-byte method tears down the record through virtual cleanup calls and an element loop; the current record model lacks the owned-container and destructor path (C wrapper ordinal 7369).
- `btkNMSRecord::GetFieldValueByName` / `nmsRecGetFieldValueByName` remain parked: the 164-byte method converts the search name, walks fields, and cleans up temporary strings; that conversion/search path is not modeled (C wrapper ordinal 7374).
- `btkNMSRecord::HasField` / `nmsRecHasField` remain parked: the 135-byte method converts a name and invokes the field search helper; the current record model lacks those helpers (C wrapper ordinal 7376).
- `btkNMSRecord::IsAlive` / `nmsRecIsAlive` remain parked: the 77-byte method calls a status helper with record flags and cleans up its temporary state; the required status helper is not modeled (C wrapper ordinal 7377).
- `btkNMSServerProxy::ClearConnectionCache` / `nmsServClearLocalConnCache` remain parked: the 143-byte method walks the singleton connection cache and performs cleanup; the proxy/cache layout and helpers are missing (C wrapper ordinal 7380).
- `btkNMSServerProxy::CreateByName` / `nmsServConnectByName` remain parked: the 55-byte method allocates and initializes a service instance through internal helpers; the proxy and service layouts are missing (C wrapper ordinal 7381).
- `btkNMSServerProxy::CreateLocal` / `nmsServConnectLocal` remain parked: the 185-byte method resolves and initializes a local service through internal helpers; the corresponding service state is not modeled (C wrapper ordinal 7382).
- `btkNMSServerProxy::Ping` / `nmsServPing` remain parked: the 319-byte method builds and sends a network status request; the socket and status-object path is not modeled (C wrapper ordinal 7384).
- `btkNMSServerProxy::Register` / `nmsServRegister` remain parked: the 411-byte method serializes a record and submits it through the network status path, which is not modeled (C wrapper ordinal 7386).
- `btkNMSServerProxy::Delete` / `nmsServRemove` remain parked: the 380-byte method removes a record through the network status path and updates output state; those helpers are not modeled (C wrapper ordinal 7387).
- `btkNMSServerProxy::Shutdown` / `nmsServShutdown` remain parked: the 533-byte method walks and tears down service state through internal helpers; the proxy lifecycle is not modeled (C wrapper ordinal 7389).
- `btkNMSServerProxy::Version` / `nmsServVersion` remain parked: the 354-byte method builds a version record and returns network status; the record-conversion and status helpers are not modeled (C wrapper ordinal 7390).
- `btkFSEntry::IsAccess` remains parked with `Exists`, `CanExecute`, `CanRead`, and `CanWrite`: the shared 1,150-byte method parses and checks a path; the wrappers are 7 bytes (`Exists`) or 10 bytes (the three access masks) and jump to that unmodeled logic (ordinals 4439, 3646, 3151, 3155, and 3156).
- `btkCSBuf::GetEmptyStringBuf` remains parked: its 7-byte original jumps through the function pointer at RVA `0x1B9FF0` (value `0x1800D9940`); that private target has no candidate definition or reviewed target entry (ordinal 3940).

## Parked and remaining

- `btkICLStream::SetITimeout` remains unimplemented after checking its original 62-byte body: it calls the current `xstreambuf` vtable at offset `0x48` when the buffer is non-null, then copies the timeout field. The direct field setter is only 8 bytes; revisit when the `xstreambuf` virtual layout and callback are modeled.
- `btkTimeval::Normalize` and its `int,int` and `long,long` constructors remain unimplemented as a family. Both constructors match their 29-byte bodies, but they call Normalize; the current idiomatic normalization is 88 bytes against Mathcad's 99-byte body and fails the native gate.
- `btkTimeval::operator>` for timeval/timeval and timeval/int remain unimplemented after verifying the original 16-byte and 12-byte bodies. Short-circuit and equality-first source forms emit longer branch sequences; revisit with a source shape that preserves the original compare flags.
- Eight stream-buffer/event overrides (`GetInputEvent` and `OnGetTryIBuf` for `xbrowserstreambuf`, `xfakebuf`, `xipipebuf`, and `xistdbuf`) are omitted. Their 3-byte constant-return candidates differ from original extents of 45–114 bytes, so they remain unimplemented pending their dependent state/layout.
- `btkFSEntryInfo::IsDirectory` and `IsFile` are omitted after checking the original bodies (28 and 15 bytes): idiomatic field predicates compiled to 24 and 18 bytes; explicit branches plus a volatile field compiled to 24 and 14 bytes. Revisit with a source form that matches the original branch layout and byte-sized bool load.
- The `std::basic_istream<char>::sentry` and `std::basic_ostream<char>::sentry` bool conversions are omitted after checking their 5-byte original bodies. Explicit member instantiation leaves both symbols unresolved; explicit class instantiation emits extra constructors and destructors with mismatched extents (86 vs 79 bytes, 148 vs 123 bytes, and 43 vs 36 bytes).
- `std::_Deque_val<std::_Deque_simple_types<btkFSPath>>::_Map_distance` is omitted after checking its 5-byte original body; MSVC 14.51's deque instantiation emits a different owning class symbol, leaving the original export unresolved.
- `std::addressof<const std::codecvt<char, char, std::_Mbstatet>>` remains parked: including `<locale>` to materialize it also instantiates two `time_get` overloads whose 316-byte candidates differ from their 182-byte originals. It is omitted until those dependent overloads can be modeled exactly.
- `std::_Get_unwrapped_n<btkFSPath***&, __int64>` remains parked after verifying its 5-byte original body; explicit instantiation against MSVC 14.51's iterator helpers leaves the original symbol unresolved.
- `btkUBuf::getBuffer` remains parked after its 8-byte original (`mov rax, [rcx]; sub rax, 0x18; ret`) did not resolve from the current minimal class declaration; revisit after the `btkUBufData` type and symbol ownership are modeled.
- `std::_Get_size_of_n<8/16/40/96>` remains parked: their explicit instantiations introduced 12 exception-related exports with byte mismatches or unverified call targets; removing the family restored a clean native gate.
- `std::_Destroy_range<btkFSPath**, btkFSPath**>` remains parked after explicit instantiation left the decorated export unresolved at link time.
- The five scalar `iosize` specializations remain parked: `sizeof(T)` candidates compile to 6-byte bodies, while the originals are 408–425 bytes and require the serializer's type-specific logic.
- The four `btkMapBase` indexed value accessors and four indexed key accessors remain parked: explicit template members compile to 15-byte and 10-byte bodies, respectively, against 19-byte and 11-byte originals.
- The narrow and wide URI nibble encode/decode helpers remain parked: encode candidates select the alternate base immediate at the wrong offset, and decode candidates differ in their final branch instruction.
- `std::_Zero_range<btkFSPath**>` remains parked after explicit instantiation emitted no linkable definition for the exported decorated symbol.
- `btkStrAllocatorBase::Free` remains parked because the linked Rtlcoremt project does not export `btkStrFree`.
- `std::basic_string<char>::_Construct<1/2, char const*>` remains parked: the standard-library private member was not emitted for the explicit instantiations, leaving both original exports unresolved at link time.
- `std::_Uninitialized_move` for logger pointers remains parked after explicit instantiation left the decorated export unresolved at link time.
- The 16-byte allocation/deallocation helpers remain parked: both allocation candidates differ at their overflow branch, deallocation is shorter than the original, and the family introduces exception exports with byte mismatches and unverified targets.
- The string-tree `_Kfn` key extractor remains parked after direct instantiation left its export unresolved and an explicit specialization did not match the standard-library declaration.
- `std::_Tree<...>::_Lower_bound_duplicate` remains parked after direct member instantiation did not emit the exported symbol.
- `std::_Container_base12::_Alloc_proxy<std::allocator<std::_Container_proxy>>` remains parked after explicit instantiation left its decorated export unresolved at link time.
- The tree-node `_Buyheadnode` helper remains parked: its candidate introduces exception exports with byte mismatches and an aligned allocation helper mismatch.
- The tree-node `_Freenode` helper remains parked: the candidate body is 63 bytes against the 184-byte original and also materializes a mismatching string destructor.
- `btkPrivateStorage::BlobT` and `CryptorT` destructors remain parked: empty virtual destructor candidates are 11 bytes against three-byte originals and emit deleting destructors that also mismatch (43 vs 37 bytes).
- `btkXArrayImpl::_FreeAllElems` remains parked: the empty virtual method body was not emitted from the minimal class declaration, even with a global vtable anchor.
- `btkStrBuf::EndModify` remains parked: the empty virtual method body was not emitted from the minimal class declaration, even with a global vtable anchor.
- `thrGuard::SetIdleInterval`, `btkSocketStreamBuf::set_itimeout`, and `btkIPipeSBuf::set_timeout` remain parked: the by-value `btkTimeval` parameter emits a 20-byte candidate because its copy constructor materializes a local copy, against eight-byte originals.
- `btkMemCmp<wchar_t>` remains parked: the `memcmp` candidate is 8 bytes against the 54-byte original.
- `btkStreamBase::operator void*` remains parked: its 15-byte original checks `isOpen`, then conditionally selects `this` when the status word is zero; the idiomatic conditional emitted 19 bytes, and early-return and local-result forms emitted 18 bytes rather than the original compare and conditional-move sequence.
- `thrThread::GetCurrent` and its `thrThread_GetCurrent` alias remain parked after verifying their shared 24-byte body: it reads a thread-local key at RVA `0x1c1590`, returns null when unset, and otherwise jumps through the `TlsGetValue` import. The current project models the thread ID helper only and does not have Mathcad's TLS key state to reproduce this path.
- `btkFSPath::GetRootOffs` remains parked after verifying its 162-byte body: it computes root offsets across two path objects from host, volume, and root flags and writes through an output pointer; the current path model does not reproduce that branch logic.
Named blocker: the `btkXArrayImpl` and `btkClassXArrayImpl` virtual layouts, allocation/reallocation paths, and element cleanup helpers are still unmodeled. Their shared paths are parked by name and measured in batches 203, 204, 207, 209, 217, and 221; the blocker covers only those dependent paths. Continue inventory and implementation for independent exports.
Batch 202: `btkDNSMessage::SetDataSize` stores the value at object offset `0x8`, matching its five-byte original body. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (949 object functions checked).
Batch 203 reverified and parked 74 exported container destructors at shared RVA `0x2500`: `??1?$btkMap@HPEAVbtkDatagramSocket@@@@QEAA@XZ`, `??1?$btkMap@PEBDPEAVMapPropField@btkPropertyMap@@@@QEAA@XZ`, `??1?$btkMapBase@HPEAVbtkDatagramSocket@@VbtkXArrayImpl@@VbtkMapIterImpl@@@@QEAA@XZ`, `??1?$btkMapBase@PEAVbtkImplLogger@@PEAUbtkLogTie@@VbtkXArrayImpl@@VbtkMapIterImpl@@@@QEAA@XZ`, `??1?$btkMapBase@PEBDPEAVMapPropField@btkPropertyMap@@VbtkXArrayImpl@@VbtkMapIterImpl@@@@QEAA@XZ`, `??1?$btkMapBase@PEBDW4BtkTypeT@@VbtkXArrayImpl@@VbtkMapIterImpl@@@@QEAA@XZ`, `??1?$btkSet@PEAVEvent@btkEventProcessor@@@@QEAA@XZ`, `??1?$btkSet@PEAVbtkStrBuf@@@@QEAA@XZ`, `??1?$btkSetBase@PEAVEvent@btkEventProcessor@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkSetBase@PEAVbtkStrBuf@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkStack@PEAVbtkLogger@@@@QEAA@XZ`, `??1?$btkStack@PEAX@@QEAA@XZ`, `??1?$btkStackBase@PEAVbtkLogger@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkStackBase@PEAXVbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArray@D@@QEAA@XZ`, `??1?$btkXArray@H@@QEAA@XZ`, `??1?$btkXArray@PEAUOtherHeader@httpOtherHeaders@@@@QEAA@XZ`, `??1?$btkXArray@PEAUbtkLogArea@@@@QEAA@XZ`, `??1?$btkXArray@PEAUbtkMPHeader@btkMPHeaders@@@@QEAA@XZ`, `??1?$btkXArray@PEAUthrOnExitFuncReg@@@@QEAA@XZ`, `??1?$btkXArray@PEAUthrStartupInfo@@@@QEAA@XZ`, `??1?$btkXArray@PEAV?$btkXArray@PEAX@@@@QEAA@XZ`, `??1?$btkXArray@PEAVEvent@btkEventProcessor@@@@QEAA@XZ`, `??1?$btkXArray@PEAVbtkAlwaysEvent@@@@QEAA@XZ`, `??1?$btkXArray@PEAVbtkAppEvent@@@@QEAA@XZ`, `??1?$btkXArray@PEAVbtkEvent@@@@QEAA@XZ`, `??1?$btkXArray@PEAVbtkFSEntryInfo@@@@QEAA@XZ`, `??1?$btkXArray@PEAVbtkImplLogger@@@@QEAA@XZ`, `??1?$btkXArray@PEAVbtkMFSEntry@@@@QEAA@XZ`, `??1?$btkXArray@PEAVbtkMOEvent@@@@QEAA@XZ`, `??1?$btkXArray@PEAVbtkMTSession@@@@QEAA@XZ`, `??1?$btkXArray@PEAVbtkNMSRecord@@@@QEAA@XZ`, `??1?$btkXArray@PEAVbtkNetAsyncRequest@@@@QEAA@XZ`, `??1?$btkXArray@PEAVbtkSelectEvent@@@@QEAA@XZ`, `??1?$btkXArray@PEAVbtkSocketStream@@@@QEAA@XZ`, `??1?$btkXArray@PEAVthrLocalObject@@@@QEAA@XZ`, `??1?$btkXArray@PEAVthrMutex@@@@QEAA@XZ`, `??1?$btkXArray@PEAX@@QEAA@XZ`, `??1?$btkXArray@ULogOpT@@@@QEAA@XZ`, `??1?$btkXArray@Usockaddr_in6@@@@QEAA@XZ`, `??1?$btkXArrayBase@DVbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@HVbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAUOtherHeader@httpOtherHeaders@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAUbtkLogArea@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAUbtkLogTie@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAUbtkMPHeader@btkMPHeaders@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAUthrOnExitFuncReg@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAUthrStartupInfo@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAV?$btkXArray@PEAX@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVEvent@btkEventProcessor@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVbtkAlwaysEvent@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVbtkAppEvent@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVbtkEvent@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVbtkFSEntryInfo@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVbtkImplLogSubStream@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVbtkImplLogger@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVbtkLogConfig@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVbtkLogStream@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVbtkMFSEntry@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVbtkMOEvent@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVbtkMTSession@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVbtkNMSRecord@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVbtkNetAsyncRequest@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVbtkSelectEvent@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVbtkSocketStream@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVthrLocalObject@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAVthrMutex@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@PEAXVbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@ULogOpT@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@Usockaddr_in6@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1List@btkEvent@@QEAA@XZ`, `??1PropMap@btkPropertyMap@@QEAA@XZ`, `??1btkTieLogArray@@QEAA@XZ`, `??1btk_httpstream_list@@QEAA@XZ`. Three measured representatives (`??1?$btkMap@HPEAVbtkDatagramSocket@@@@QEAA@XZ`, `??1?$btkSet@PEAVEvent@btkEventProcessor@@@@QEAA@XZ`, and `??1?$btkXArray@D@@QEAA@XZ`) each contain the same five-byte jump to the 39-byte `btkXArrayImpl` cleanup target at RVA `0x44730`; that target dispatches through unmodeled container cleanup state. The native gate remained clean at 949 checked functions.
Batch 204 reverified and parked 31 `btkXArrayBase::Append` exports: `?Append@?$btkXArrayBase@DVbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBD@Z`, `?Append@?$btkXArrayBase@HVbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBH@Z`, `?Append@?$btkXArrayBase@PEADVbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAD@Z`, `?Append@?$btkXArrayBase@PEAUOtherHeader@httpOtherHeaders@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAUOtherHeader@httpOtherHeaders@@@Z`, `?Append@?$btkXArrayBase@PEAUbtkLogArea@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAUbtkLogArea@@@Z`, `?Append@?$btkXArrayBase@PEAUbtkLogTie@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAUbtkLogTie@@@Z`, `?Append@?$btkXArrayBase@PEAUbtkMPHeader@btkMPHeaders@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAUbtkMPHeader@btkMPHeaders@@@Z`, `?Append@?$btkXArrayBase@PEAUthrOnExitFuncReg@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAUthrOnExitFuncReg@@@Z`, `?Append@?$btkXArrayBase@PEAUthrStartupInfo@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAUthrStartupInfo@@@Z`, `?Append@?$btkXArrayBase@PEAV?$btkXArray@PEAX@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAV?$btkXArray@PEAX@@@Z`, `?Append@?$btkXArrayBase@PEAVbtkAlwaysEvent@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkAlwaysEvent@@@Z`, `?Append@?$btkXArrayBase@PEAVbtkAppEvent@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkAppEvent@@@Z`, `?Append@?$btkXArrayBase@PEAVbtkEvent@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkEvent@@@Z`, `?Append@?$btkXArrayBase@PEAVbtkFSEntryInfo@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkFSEntryInfo@@@Z`, `?Append@?$btkXArrayBase@PEAVbtkImplLogSubStream@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkImplLogSubStream@@@Z`, `?Append@?$btkXArrayBase@PEAVbtkImplLogger@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkImplLogger@@@Z`, `?Append@?$btkXArrayBase@PEAVbtkLogConfig@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkLogConfig@@@Z`, `?Append@?$btkXArrayBase@PEAVbtkMFSEntry@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkMFSEntry@@@Z`, `?Append@?$btkXArrayBase@PEAVbtkMOEvent@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkMOEvent@@@Z`, `?Append@?$btkXArrayBase@PEAVbtkMTSession@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkMTSession@@@Z`, `?Append@?$btkXArrayBase@PEAVbtkNMSRecord@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkNMSRecord@@@Z`, `?Append@?$btkXArrayBase@PEAVbtkNetAsyncRequest@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkNetAsyncRequest@@@Z`, `?Append@?$btkXArrayBase@PEAVbtkSelectEvent@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkSelectEvent@@@Z`, `?Append@?$btkXArrayBase@PEAVbtkSocketStream@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkSocketStream@@@Z`, `?Append@?$btkXArrayBase@PEAVthrLocalObject@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVthrLocalObject@@@Z`, `?Append@?$btkXArrayBase@PEAVthrMutex@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVthrMutex@@@Z`, `?Append@?$btkXArrayBase@PEAXVbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAX@Z`, `?Append@?$btkXArrayBase@ULogOpT@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBULogOpT@@@Z`, `?Append@?$btkXArrayBase@Usockaddr_in6@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBUsockaddr_in6@@@Z`, `?Push@?$btkStackBase@PEAVbtkLogger@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkLogger@@@Z`, `?Push@?$btkStackBase@PEAXVbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAX@Z`. Three measured element shapes (char, int, and char pointer) each have the same five-byte jump to `btkXArrayImpl::_Append` at RVA `0x44ab0`; the 93-byte target grows the array and calls its allocator path, which is not modeled. The native gate remained clean at 949 checked functions.
Batch 205 reverified and parked 23 FTP command destructors: `??1ftpCmdAbort@@QEAA@XZ`, `??1ftpCmdAccount@@QEAA@XZ`, `??1ftpCmdAppend@@QEAA@XZ`, `??1ftpCmdChDir@@QEAA@XZ`, `??1ftpCmdChDirUp@@QEAA@XZ`, `??1ftpCmdDelete@@QEAA@XZ`, `??1ftpCmdList@@QEAA@XZ`, `??1ftpCmdMkDir@@QEAA@XZ`, `??1ftpCmdNoop@@QEAA@XZ`, `??1ftpCmdPassive@@QEAA@XZ`, `??1ftpCmdPassword@@QEAA@XZ`, `??1ftpCmdPort@@QEAA@XZ`, `??1ftpCmdPrintDir@@QEAA@XZ`, `??1ftpCmdQuit@@QEAA@XZ`, `??1ftpCmdRenameFrom@@QEAA@XZ`, `??1ftpCmdRenameTo@@QEAA@XZ`, `??1ftpCmdRestartFrom@@QEAA@XZ`, `??1ftpCmdRetrieve@@QEAA@XZ`, `??1ftpCmdRmDir@@QEAA@XZ`, `??1ftpCmdStore@@QEAA@XZ`, `??1ftpCmdStoreUnique@@QEAA@XZ`, `??1ftpCmdType@@QEAA@XZ`, `??1ftpCmdUser@@QEAA@XZ`. Three measured representatives share the five-byte jump at RVA `0x722a0` to the 121-byte destruction routine at `0xc070`; the command-specific cleanup path is not modeled. The native gate remained clean at 949 checked functions.
Batch 206 reverified and parked the four queue destructor exports `??1?$btkQueue@PEAUbtkLogArea@@@@QEAA@XZ`, `??1?$btkQueue@PEAX@@QEAA@XZ`, `??1?$btkQueueBase@PEAUbtkLogArea@@VbtkQueueImpl@@VbtkQueueIterImpl@@@@QEAA@XZ`, `??1?$btkQueueBase@PEAXVbtkQueueImpl@@VbtkQueueIterImpl@@@@QEAA@XZ`: all share the five-byte jump at RVA `0x4fc90` to the 21-byte `btkQueueImpl` destruction body at `0x44710`, which reads the queue cleanup member at object offset `0x10` and jumps through its allocation slot. The current queue model lacks that destruction state. Three members were measured directly; the native gate remained clean at 949 checked functions.
Batch 207 reverified and parked 16 class-backed map/set destructors: `??1?$btkMapBase@PEBDPEAUbtkLogArea@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@QEAA@XZ`, `??1?$btkMapBase@PEBDPEAVbtkImplLogger@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@QEAA@XZ`, `??1?$btkMapBase@PEBDPEAVbtkLogStream@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@QEAA@XZ`, `??1?$btkMapBase@PEBDUintStruct@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@QEAA@XZ`, `??1?$btkMapBase@VbtkString@@PEADVbtkClassXArrayImpl@@VbtkMapIterImpl@@@@QEAA@XZ`, `??1?$btkMapBase@VbtkString@@PEAVbtkRegistryData@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@QEAA@XZ`, `??1?$btkMapBase@VbtkString@@PEAVbtkRegistryUnixNode@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@QEAA@XZ`, `??1?$btkMapBase@VbtkString@@V1@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@QEAA@XZ`, `??1?$btkMapBase@VbtkString@@V?$btkStringMap@VhttpCookie@@@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@QEAA@XZ`, `??1?$btkMapBase@VbtkString@@VhttpCookie@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@QEAA@XZ`, `??1?$btkMapBase@VbtkString@@W4LogLevelT@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@QEAA@XZ`, `??1?$btkSetBase@VbtkString@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkSortedXArrayBase@VhttpCookie@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@ULogOp@btkImplLogger@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@UbtkNMSServiceInfo@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`, `??1?$btkXArrayBase@VbtkString@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@QEAA@XZ`. Three measured members share the five-byte jump at RVA `0xc050` to the 39-byte `btkClassXArrayImpl` destructor at `0x446e0`; its vtable and cleanup dispatch are not modeled (the helper is only forward-declared). The native gate remained clean at 949 checked functions.
Batch 208: `btkEventProcessor::Event::SetEvent` stores its event pointer at object offset `0x8`, matching the original five-byte body. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (950 object functions checked).
Batch 209 reverified and parked 13 `btkXArrayBase::Clear` exports: `?Clear@?$btkXArrayBase@HVbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXXZ`, `?Clear@?$btkXArrayBase@PEAUOtherHeader@httpOtherHeaders@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXXZ`, `?Clear@?$btkXArrayBase@PEAUbtkMPHeader@btkMPHeaders@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXXZ`, `?Clear@?$btkXArrayBase@PEAUthrOnExitFuncReg@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXXZ`, `?Clear@?$btkXArrayBase@PEAVEvent@btkEventProcessor@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXXZ`, `?Clear@?$btkXArrayBase@PEAVbtkFSEntryInfo@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXXZ`, `?Clear@?$btkXArrayBase@PEAVbtkImplLogSubStream@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXXZ`, `?Clear@?$btkXArrayBase@PEAVbtkLogStream@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXXZ`, `?Clear@?$btkXArrayBase@PEAVbtkMTSession@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXXZ`, `?Clear@?$btkXArrayBase@UbtkNMSServiceInfo@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@QEAAXXZ`, `?Clear@?$btkXArrayBase@UftpEntry@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@QEAAXXZ`, `?Clear@?$btkXArrayBase@Usockaddr_in6@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXXZ`, `?Clear@?$btkXArrayBase@VbtkString@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@QEAAXXZ`. Three measured shapes (int, event pointer, and `btkString`) share the five-byte jump at RVA `0x13020` to the 59-byte clear routine at `0x44b50`; it uses virtual element cleanup and resets array storage, which is not modeled. The native gate remained clean at 950 checked functions.
Batch 210 reverified and parked nine event destructors: `??1AcceptEvent@btkServerSocket@@UEAA@XZ`, `??1Event@btkICLStream@@UEAA@XZ`, `??1Event@btkOCLStream@@UEAA@XZ`, `??1ExitEvent@btkNetBaseThread@@UEAA@XZ`, `??1ExitEvent@btkProcess@@UEAA@XZ`, `??1OOBEvent@btkSocketStream@@UEAA@XZ`, `??1RdEvent@btkSocket@@UEAA@XZ`, `??1btkPipeEvent@@UEAA@XZ`, `??1btk_httpstream_event@@UEAA@XZ`. Three measured members share the five-byte jump at RVA `0x23680` to the 32-byte `btkEvent` destructor at `0x154d0`; it installs the event vtable and dispatches cleanup through the handle at offset `0x8`, which is not modeled. The native gate remained clean at 950 checked functions.
Batch 211 reverified and parked six event destructors: `??1PipeEventImpl@@UEAA@XZ`, `??1btkAlwaysEvent@@UEAA@XZ`, `??1btkExSOCKETEvent@@UEAA@XZ`, `??1btkRdSOCKETEvent@@UEAA@XZ`, `??1btkSOCKETEvent@@UEAA@XZ`, `??1btkWrSOCKETEvent@@UEAA@XZ`. Three measured members share the five-byte jump at RVA `0x711c0` to the 11-byte `btkBaseEvent` vtable setup at `0x154c0`; the concrete event vtables and destructor methods are not emitted by the current source model. The native gate remained clean at 950 checked functions.
Batch 212 reverified and parked four `btkUniId` compare exports: `?Compare@btkUniId@@SAHAEBV1@0@Z`, `?Compare@btkUniId@@SAHPEBV1@0@Z`, `?CompareTo@btkUniId@@QEBAHAEBUUniIdT@@@Z`, `?CompareTo@btkUniId@@QEBAHAEBV1@@Z`. Three measured signatures share the five-byte jump at RVA `0x66750` to the 357-byte comparison body at `0xce540`; it compares identifier fields and invokes conversion helpers, while the project has only an empty `UniIdT` declaration. The native gate remained clean at 950 checked functions.
Batch 213 reverified and parked five serializer destructors: `??1btkAsciiSerializer@@UEAA@XZ`, `??1btkBinarySerializer@@UEAA@XZ`, `??1btkByteSerializer@@UEAA@XZ`, `??1btkUtfSerializer@@UEAA@XZ`, `??1btkXDRSerializer@@UEAA@XZ`. Three measured members share the five-byte jump at RVA `0xafe00` to the 11-byte `btkIOSerializer` vtable setup at `0xb80e0`; the current serializer class instead models an explicit table pointer at offset `0x0`, so the required virtual layout is not represented. The native gate remained clean at 950 checked functions.
Batch 214 reverified and parked three standard stream operator forwarders: `??$?5U?$char_traits@D@std@@@std@@YAAEAV?$basic_istream@DU?$char_traits@D@std@@@0@AEAV10@AEAC@Z`, `??$?6U?$char_traits@D@std@@@std@@YAAEAV?$basic_ostream@DU?$char_traits@D@std@@@0@AEAV10@C@Z`, `??6@YAAEAV?$basic_ostream@DU?$char_traits@D@std@@@std@@AEAV01@AEBVbtkString@@@Z`. Their measured five-byte jumps target 213-byte character extraction, 574-byte character output formatting, and an eight-byte `btkZString` output helper; the project does not model the iostream conversion/formatting paths. The native gate remained clean at 950 checked functions.
Batch 215 reverified and parked three static event/guard destructors: `??1MT_CLASS_GUARD@@QEAA@XZ`, `??1MT_LIBRARY_GUARD@@UEAA@XZ`, `??1_External_Events@@QEAA@XZ`. All three measured bodies are five-byte jumps to the 254-byte shared destructor at `0xef1c0`, which updates global event lists, waits on synchronization objects, and releases thread-local/global state absent from the project model. The native gate remained clean at 950 checked functions.
Batch 216 reverified and parked four configuration/manager destructors: `??1btkLogManager@@MEAA@XZ`, `??1btkRegistryKeyBase@@UEAA@XZ`, `??1btkLogConfig@@UEAA@XZ`, `??1btkLogLevel2Config@@UEAA@XZ`. Three measured shapes show the shared five-byte forwarders: `btkLogManager` and `btkRegistryKeyBase` target an 11-byte type-specific vtable installer, while both config destructors target a 130-byte entry cleanup loop that dispatches through config-owned vtables. These class layouts and cleanup paths are not modeled. The native gate remained clean at 950 checked functions.
Batch 217 reverified and parked four class-array append exports: `?Append@?$btkXArrayBase@ULogOp@btkImplLogger@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBULogOp@btkImplLogger@@@Z`, `?Append@?$btkXArrayBase@UbtkNMSServiceInfo@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBUbtkNMSServiceInfo@@@Z`, `?Append@?$btkXArrayBase@UftpEntry@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBUftpEntry@@@Z`, `?Append@?$btkXArrayBase@VbtkString@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBVbtkString@@@Z`. Three measured element types share the five-byte jump at RVA `0xc7a0` to the 88-byte `btkClassXArrayImpl::_Append` body at `0x44a50`; its capacity growth, element-size arithmetic, and virtual allocator/append dispatch are absent from the model. The native gate remained clean at 950 checked functions.
Batch 218 reverified and parked `?btkPsEnumByLoadpoint@@YA?AW4BtkErrorT@@PEAPEAKPEA_KPEB_W@Z`, `btkPsEnumByLoadpointW`, and `?btkDlmGetProcessImagePath@@YA?AW4BtkErrorT@@PEAXPEA_W_K@Z`. Three measured five-byte jump stubs target a 645-byte process enumeration body at RVA `0xa79a0` and a 220-byte image-path body at `0x41410`; process/module enumeration and image-path state are not modeled. The native gate remained clean at 950 checked functions.
Batch 219 reverified and parked ten `btkString` exports: `??8@YA_NAEBVbtkString@@0@Z` (41-byte target), `?GetNWords@btkString@@QEBAIPEBDH@Z` (660), `?Pos@btkString@@QEBAHPEBD@Z` (72), `?plusCS@btkString@@CAXAEAVbtkZString@@PEBDAEBV1@@Z` (166), `?plusSC@btkString@@CAXAEAVbtkZString@@AEBV1@PEBD@Z` (172), `?plusSS@btkString@@CAXAEAVbtkZString@@AEBV1@1@Z` (150), `??8@YA_NAEBVbtkString@@PEBD@Z` (43), `??9@YA_NPEBDAEBVbtkString@@@Z` (41), `?Substitute@btkString@@QEAAIPEBD0II@Z` (1,066), and `?Match@btkString@@QEBA_NPEBD@Z` (8). Three measured five-byte forwarders confirm the bodies dispatch to string search, comparison, and conversion helpers that require the unmodeled `btkString` storage/allocation path. The native gate remained clean at 950 checked functions.
Batch 220 reverified and parked three `btkFSPath` exports: `?Append@btkFSPath@@QEAA_NAEBV1@@Z` (322-byte target), `?Concat@btkFSPath@@QEAA_NAEBV1@@Z` (361), and `?GetRootOffs@btkFSPath@@AEBAHAEBV1@PEAH@Z` (162). Their five-byte stubs reach path-buffer append/normalization helpers and output-offset calculations that are not modeled. The native gate remained clean at 950 checked functions.
Batch 221 reverified three `btkXArrayImpl` shapes: `_GetDataPtr` remains the exact five-byte load from offset `0x8`, `_GetSize` remains the exact four-byte load from `0x14`, and `_SetMaxSize` remains parked by name after measuring its 35-byte body. `_SetMaxSize` tail-dispatches through vtable slots `+0x20` and `+0x8`; the current minimal type has no corresponding virtual layout. The native gate remained clean at 950 checked functions.
Batch 222 reverified and parked three process environment exports: `?btkPutEnv@@YA_NPEBD0@Z` (199-byte target), `?btkEnvSet@@YAPEAPEA_WPEB_W0PEAPEAPEA_W@Z` (1,032), and `btkEnvAppend` (404). Their measured five-byte jumps reach narrow/wide environment parsing and process-state helpers absent from the model. The native gate remained clean at 950 checked functions.
Batch 223 reverified and parked the five `btkUserRegistry` exports: `??0btkUserRegistry@@QEAA@XZ` (112 bytes), `??1btkUserRegistry@@UEAA@XZ` (63 bytes), `??_GbtkUserRegistry@@UEAAPEAXI@Z` (98 bytes), `?Close@btkUserRegistry@@UEAA_NXZ` (5 bytes), `?Open@btkUserRegistry@@QEAA_NW4OpenMode@btkRegistry@@@Z` (15 bytes). These measured bodies initialize/reset registry vtables and handles, dispatch to a 5-byte `Close` target, and marshal `OpenMode`; the current source has no user-registry object or OS key cleanup path. The native gate remained clean at 950 checked functions.
Batch 225: explicitly instantiated `EnvDataT<wchar_t>::VarsToData` and added export ordinal 6000. Its Release body matches the original five-byte `this - 0x10` calculation; `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures (951 object functions checked).
Batch 226 reverified and parked nine `btkEnv` exports: `btkEnvAppendW` (432-byte target), `btkEnvFind` (449-byte target), `btkEnvFindW` (476-byte target), `btkEnvPrepend` (405-byte target), `btkEnvPrependW` (435-byte target), `btkEnvStrip` (659-byte target), `btkEnvStripW` (717-byte target), `btkEnvUnflatten` (512-byte target), `btkEnvUnflattenW` (541-byte target). Three measured stubs cover narrow/wide lookup, prepend, and mutation; the targets depend on internal environment parsing, flattening, and process-state helpers absent from the project. The native gate remained clean at 951 checked functions.
Batch 227 reverified and parked `?CallServiceHandler@btkServiceInstanceBase@@KAXPEAVbtkService@@K@Z` (413-byte target) and `?CallServiceMain@btkServiceInstanceBase@@KAXPEAVbtkService@@PEAUSERVICE_STATUS_HANDLE__@@KPEAPEAD@Z` (443-byte target). Both originals are five-byte jumps into Windows service callback/dispatcher bodies, and the current project has no `btkServiceInstanceBase` or service dispatcher model. The native gate remained clean at 951 checked functions.
Batch 228 reverified and parked 18 string exports: `??8@YA_NAEBVbtkString@@PEB_W@Z` (277-byte target), `??8@YA_NPEB_WAEBVbtkString@@@Z` (292-byte target), `??9@YA_NAEBVbtkString@@0@Z` (41-byte target), `??9@YA_NAEBVbtkString@@PEB_W@Z` (277-byte target), `??9@YA_NPEB_WAEBVbtkString@@@Z` (292-byte target), `??M@YA_NAEBVbtkString@@PEB_W@Z` (264-byte target), `??M@YA_NPEB_WAEBVbtkString@@@Z` (314-byte target), `??N@YA_NAEBVbtkString@@PEB_W@Z` (306-byte target), `??N@YA_NPEB_WAEBVbtkString@@@Z` (312-byte target), `??O@YA_NAEBVbtkString@@PEB_W@Z` (264-byte target), `??O@YA_NPEB_WAEBVbtkString@@@Z` (266-byte target), `??P@YA_NAEBVbtkString@@PEB_W@Z` (306-byte target), `??P@YA_NPEB_WAEBVbtkString@@@Z` (312-byte target), `?GetLength@btkString@@QEBAHXZ` (20-byte target), `?ToInt@btkString@@QEAA_NAEAH@Z` (8-byte target), `?Substitute@btkWString@@QEAAIPEB_W0II@Z` (1100-byte target), `?plusSS@btkWString@@CAXAEAVbtkWZString@@AEBV1@AEBVbtkString@@@Z` (395-byte target), `?plusSS@btkWString@@CAXAEAVbtkWZString@@AEBVbtkString@@AEBV1@@Z` (393-byte target). Three measured operators cover string/wide-string comparison, numeric conversion, and concatenation; the targets depend on absent shared-string backing, encoding conversion, and allocation helpers. The native gate remained clean at 951 checked functions.
Batch 229 reverified and parked eight process inspection exports: `?btkPsGetWorkDir@@YA?AW4BtkErrorT@@PEAXAEAVbtkString@@@Z` (470-byte target), `?btkPsGetWorkDir@@YA?AW4BtkErrorT@@PEAXAEAVbtkWString@@@Z` (467-byte target), `btkPsGetParentProcessID` (280-byte target), `btkPsEnumByName` (941-byte target), `btkPsEnumByNameW` (941-byte target), `btkPsEnumDlmPathsByLoadpoint` (737-byte target), `btkPsEnumDlmPathsByLoadpointW` (737-byte target), `btkGenMiniDump` (461-byte target). Three measured stubs cover work-directory lookup, name/module enumeration, and parent-process lookup; these require process handles, module enumeration, and platform path helpers absent from the project. The native gate remained clean at 951 checked functions.
Batch 230 reverified and parked three string-runtime exports: `??9@YA_NAEBVbtkString@@PEBD@Z` (43-byte target), `?CreateBoundary@OMPStream@@SAXAEAVbtkString@@@Z` (134-byte target), `?SetMBMode@btkZString@@SAX_N@Z` (116-byte target). Their five-byte jumps reach comparison, stream boundary creation, and multibyte-mode helpers; the current source lacks the shared string backing, OMP stream formatting, and locale state required by those bodies. The native gate remained clean at 951 checked functions.
Batch 231: reverified 15 existing scalar getters directly against the original: `ftpReply::GetCode`; both `btkSWLabel`/`btkSWVersion::Style` getters; `MOHandles::GetSize`; `btkRegistryData::GetType`; and the paired `Version`, `PointRelease`, `SubVersion`, `RevNum`, and `SpinNum` getters (ordinals 3661–6003). All bodies are exact 3- or 4-byte Release functions with no relocations or unverified targets. The next batch continues with the remaining unclassified exports.
Batch 232: reverified `btkObject::operator==`, `btkMappedRegion::operator==`, and `btkMemMapping::operator==`; all three existing constant-false bodies exactly match their original three-byte Release exports with no relocations or unverified targets. Remaining unclassified exports continue in the next batch.
Batch 233: reverified the copy constructors and copy assignments for `btkMappedRegion` and `btkMemMapping`; all four existing bodies exactly match their original four-byte Release exports with no relocations or unverified targets. Remaining unclassified exports continue in the next batch.
Batch 234 reverified and parked 50 `btkXArrayImpl`/`btkClassXArrayImpl` shared-path exports under the named blocker. Group V (34): `??1Iter` destructors whose 11-byte bodies store the iterator vtable (`lea rax,[rip]; mov [rcx],rax; ret`); the vtable is part of the unmodeled virtual layout. Group D (15): `Append`, `InsertAt`, `RemoveAt`, and `SetLast` bodies that tail-dispatch through XArrayImpl vtable slots (`jmp [rax]`, `jmp [rax+8]`, or `jmp [rax+10h]`). Group J (1): `SetMaxSize` five-byte jump to the shared `_SetMaxSize` body at RVA `0x45f70`. Names: `??1Iter@?$btkMapBase@HPEAVbtkDatagramSocket@@VbtkXArrayImpl@@VbtkMapIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkMapBase@PEBDPEAUbtkLogArea@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkMapBase@PEBDPEAVMapPropField@btkPropertyMap@@VbtkXArrayImpl@@VbtkMapIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkMapBase@PEBDPEAVbtkImplLogger@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkMapBase@PEBDUintStruct@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkMapBase@VbtkString@@PEADVbtkClassXArrayImpl@@VbtkMapIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkMapBase@VbtkString@@PEAVbtkRegistryData@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkMapBase@VbtkString@@PEAVbtkRegistryUnixNode@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkMapBase@VbtkString@@V1@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkMapBase@VbtkString@@VhttpCookie@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkMapBase@VbtkString@@W4LogLevelT@@VbtkClassXArrayImpl@@VbtkMapIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkSetBase@PEAVEvent@btkEventProcessor@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkSetBase@VbtkString@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkSortedXArrayBase@VhttpCookie@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAUOtherHeader@httpOtherHeaders@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAUbtkMPHeader@btkMPHeaders@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAUthrStartupInfo@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAV?$btkXArray@PEAX@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAVbtkAlwaysEvent@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAVbtkAppEvent@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAVbtkEvent@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAVbtkFSEntryInfo@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAVbtkImplLogSubStream@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAVbtkLogStream@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAVbtkMFSEntry@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAVbtkMOEvent@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAVbtkMTSession@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAVbtkNetAsyncRequest@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAVbtkSelectEvent@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAVthrLocalObject@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@PEAXVbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@UbtkNMSServiceInfo@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@Usockaddr_in6@@VbtkXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`, `??1Iter@?$btkXArrayBase@VbtkString@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@UEAA@XZ`; `?Append@?$btkXArrayBase@PEAVbtkFSEntryInfo@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBV1@@Z`, `?Append@?$btkXArrayBase@VbtkString@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBV1@@Z`, `?InsertAt@?$btkXArrayBase@PEAVbtkFSEntryInfo@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXIAEBV1@@Z`, `?InsertAt@?$btkXArrayBase@VbtkString@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@QEAAXIAEBV1@@Z`, `?RemoveAt@?$btkXArrayBase@HVbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXII@Z`, `?RemoveAt@?$btkXArrayBase@PEAUbtkLogTie@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXII@Z`, `?RemoveAt@?$btkXArrayBase@PEAUthrStartupInfo@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXII@Z`, `?RemoveAt@?$btkXArrayBase@PEAVbtkFSEntryInfo@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXII@Z`, `?RemoveAt@?$btkXArrayBase@PEAVbtkImplLogger@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXII@Z`, `?RemoveAt@?$btkXArrayBase@PEAVbtkSocketStream@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXII@Z`, `?RemoveAt@?$btkXArrayBase@PEAVthrLocalObject@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXII@Z`, `?RemoveAt@?$btkXArrayBase@PEAVthrMutex@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXII@Z`, `?RemoveAt@?$btkXArrayBase@ULogOp@btkImplLogger@@VbtkClassXArrayImpl@@VbtkIterImpl@@@@QEAAXII@Z`, `?RemoveAt@?$btkXArrayBase@ULogOpT@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXII@Z`, `?SetLast@?$btkStackBase@PEAVbtkLogger@@VbtkXArrayImpl@@VbtkIterImpl@@@@QEAAXAEBQEAVbtkLogger@@@Z`; `?SetMaxSize@?$btkMapBase@PEBDPEAVMapPropField@btkPropertyMap@@VbtkXArrayImpl@@VbtkMapIterImpl@@@@QEAAXI@Z`. The named blocker covers only these dependent paths; the native gate is unchanged.
Batch 235: `btkXArrayBase::operator[]` for 20 element types (`int`, 18 pointer types on `btkXArrayImpl`, and `btkString` on `btkClassXArrayImpl`; 20 exports at ordinals 2114-2137). The member is declared in the class with explicit specializations before the explicit instantiations; the other instantiations are wrapped in a C4661 push/pop because they have no `operator[]` export. The original body is `mov rax,[rcx+8]`, index zero-extension, and `lea` with the element scale, which the definition reproduces. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures and 0 regressions (971 functions checked, all 20 new exports among them). Remaining from the XArray family: the `Iter` vtable stores, virtual-dispatch wrappers, and `SetMaxSize` (batch 234), and the class-element `operator[]` variants that need the `ULogOp`/`NMSServiceInfo`/`ftpEntry` layouts.
Batch 236: `operator!() const` for eight handle wrappers (`btkFLock`, `btkFile`, `btkMemMapping`, `btkMutex`, `btkSemaphore`, `btkShMem`, `btkSpinLock`, `btkThrEvent`; 8 exports at ordinals 1996-2005). Each body compares the leading pointer-sized handle with zero (`cmp qword [rcx],0; sete al`), which the definition reproduces as `handle == nullptr`. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures and 0 regressions (979 functions checked, all 8 new exports among them).
Correction to batch 236: the eight `??7` handle exports (`btkFLock`, `btkFile`, `btkMemMapping`, `btkMutex`, `btkSemaphore`, `btkShMem`, `btkSpinLock`, `btkThrEvent`) were already exported as `IsDangling` aliases on the same ordinals (1996-2005), so the added `.def` lines duplicated them. Those duplicate lines are removed; the `operator!` members stay as unexported functions, and the aliases keep the exports.
Batch 237: `btkIterBase<Element>` forwarders for 122 iterator exports (`SetAtFirst`, `Finished`, `MoveToNext`, `Current`, `RemoveCurrent`) over an abstract `btkIterImplBase<Element>` whose virtual order matches the original slots 0, 8h, 10h, 18h, 28h. The explicit instantiations cover 31 element types; `intStruct` is the mangled `UintStruct` type. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures and 0 regressions (1101 functions checked, all 122 new exports among them).
Batch 238: `btkXArrayBase::operator[]` for the four class element types: `btkImplLogger::LogOp` (stride 24, ClassXArrayImpl), `LogOpT` (stride 16, XArrayImpl), `btkNMSServiceInfo` (stride 152, ClassXArrayImpl), and `ftpEntry` (stride 48, ClassXArrayImpl). The element sizes are read from each original body's index scaling; the structs are opaque `reserved` byte arrays of that size, because no layout metadata exists for these native types. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures and 0 regressions (1105 functions checked, all 4 new exports among them).
Batch 239: `btkMapIterBase<Key,Value>` `Current` and `CurrentKey` (19 exports, ordinals 3463-3483 excluding gaps). The impl interface's slot 4 returns the key reference, and `Current` reads the value 8 bytes after it (`call [rax+20h]; add rax,8` in the original). Slots 0-3 and 5 of the map impl interface are not used by these forwarders; they keep the iterator family's order as a placeholder. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures and 0 regressions (1124 functions checked, all 19 new exports among them).
Batch 240: nine `btkPair<Key,Value>` constructors over pointer, `int`, and enum/struct values (key at offset 0, value at offset 8; `intStruct` is a four-byte value); `ftpReply::IsOk` and `IsIntermediateOk` (unsigned range tests on the reply code); `btkHTTPStreamBase::AllowRedirect`, `AllowRetry`, `SetConnectionFailed`, and `SetNoDiskSpace`, whose flags sit at offsets `0x2C5` and `0x2C4` and whose status writes are `-2` and `-7`; and five `btkUniId` constructors and assignments over a 16-byte `UniIdT`. The class declares virtual functions, so its implicit vtable pointer is at offset 0 and the declared offsets are measured offsets minus eight. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures and 0 regressions (1144 functions checked, all 20 new exports among them).
Batch 241: `btkMapBase<Key,Value>::GetKeyByIndex` for four map instantiations (ordinals 4037-4040), and `btkDDtorPtr` constructor, assignment, and equality for `wchar_t*` and `void` (ordinals 352, 353, 1817, 1818, 2012, 2013). The `btkDDtorPtr` layout is a destructor pointer at offset 0 and the value at offset 8 under the virtual-free class model. `native_gate.py --base main --project Quire.Native.Baselibmt --timeout 7200` passed with 0 failures and 0 regressions (1154 functions checked, all 10 new exports among them). Named blocker, not landed: `btkMapBase<Key,Value>::GetByIndex` (ordinals 3857-3860). The original body computes `data + 8` first and then steps the index by 16 with the index zero-extended in a second register (19 bytes). MSVC reassociates the same source into `data[index].value` with the `+8` folded last (15 bytes), and the source forms tried so far all produce that shape, so the four exports stay parked until the original's arithmetic can be reproduced from source.

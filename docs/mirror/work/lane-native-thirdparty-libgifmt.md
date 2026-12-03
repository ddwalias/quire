# Native third-party lane: libgifmt

- Owner: dispatched native image-library lane; branch `feature/native-thirdparty-20261202`.
- Project: `Quire.Native.Libgifmt`, upstream giflib 5.2.2, PTC output `libgifmt.dll`.
- Release gate: `python tools/validation/native_gate.py --base main --project Quire.Native.Libgifmt`; PASS, 11 checked exports, report `.mirror-cache/native-gate-8c8950bd05df/native.json`.
- Original DLL SHA-256: `03f42dbc1e98962cb7ccc5f71422b1757bba92436504162acef692ced598f4ab`; its 49 exported names match the recorded 5.2.x patch selection evidence, with 5.2.2 selected.
- Rich linker record 33811 places the original in the same toolset family as rtlcoremt and baselibmt; the earlier 19.24.33731 interpretation came from older object entries. Candidate uses `/O2 /Ob2 /DNDEBUG`, `/GL`, and `/MD`.
- The PTC DLL uses a shifted GIF write-error namespace: upstream `E_GIF_ERR_*` values 1 through 10 correspond to PTC values 201 through 210 (`0xC9` through `0xD2`). Byte inspection saw, for example, `EGifCloseFile` store 209 instead of upstream 9 and `EGifPutCode` store 202 instead of upstream 2. The patch file [`giflib-5.2.2-ptc-error-code.patch`](../../../third_party/patches/giflib-5.2.2-ptc-error-code.patch) increments those ten header constants by 200 in a build-only copy under `.mirror-cache/third-party-patched`; the committed upstream archive and verified extraction remain untouched. After the patch, 16 of 49 exports match in the full comparison; 5 failed when retained dependencies were removed, so the passing exact closure is 11 exports, including 7 newly exact exports over the previous lane.
- 38 exports remain parked and are omitted from the `.def`; no gate exemption was used.

## Parked exports

- `DGifCloseFile`
- `DGifGetCode`
- `DGifGetCodeNext`
- `DGifGetExtension`
- `DGifGetExtensionNext`
- `DGifGetGifVersion`
- `DGifGetImageDesc`
- `DGifGetImageHeader`
- `DGifGetLZCodes`
- `DGifGetLine`
- `DGifGetPixel`
- `DGifGetScreenDesc`
- `DGifOpen`
- `DGifOpenFileHandle`
- `DGifOpenFileName`
- `DGifSavedExtensionToGCB`
- `DGifSlurp`
- `EGifGCBToSavedExtension`
- `EGifGetGifVersion`
- `EGifOpen`
- `EGifOpenFileHandle`
- `EGifOpenFileName`
- `EGifPutComment`
- `EGifPutImageDesc`
- `EGifPutLine`
- `EGifPutPixel`
- `EGifPutScreenDesc`
- `EGifSetGifVersion`
- `EGifSpew`
- `GifAddExtensionBlock`
- `GifApplyTranslation`
- `GifBitSize`
- `GifErrorString`
- `GifFreeExtensions`
- `GifFreeSavedImages`
- `GifMakeMapObject`
- `GifMakeSavedImage`
- `GifUnionColorMap`

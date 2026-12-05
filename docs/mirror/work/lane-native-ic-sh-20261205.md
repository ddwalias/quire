# Native lane checkpoint: ic_sh

- Owner: Codex worker, `feature/native-ic-sh`.
- Members: `chartappole_sh/ic_sh.dll` (221 exports); no native project or active checkpoint exists on `main`.
- Release native gate: not run; no exact export batch is ready to build.
- Parked: all 221 exports. The DLL exposes PTC `IC_Img`/`IC_Img_MEM` C++ methods and imports PTC image/file helpers plus the separately mirrored gif, jpeg, tiff, and zlib libraries. The repository has no `ic_sh` source or project, and its recorded PDB path is under Creo's `system_1\x86e_win64\obj`; no exact implementation subset could be grounded in the available inventory. Resume when the PTC implementation/PDB or a reconstructable exact subset is available.

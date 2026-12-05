# Native lane checkpoint: libui_sh

- Owner: Codex worker, `feature/native-libui-sh`.
- Members: `chartappole_sh/libui_sh.dll` (486 exports); no native project or active checkpoint exists on `main`.
- Release native gate: not run; no exact export batch is ready to build.
- Parked: all 486 exports. The DLL exports PTC `_ui_*` C functions, its recorded implementation/PDB is in Creo's `system_1\x86e_win64\obj`, and that PDB is absent from the Mathcad install; the repository has no source project. Resume when the implementation/PDB or a reconstructable exact subset is available.

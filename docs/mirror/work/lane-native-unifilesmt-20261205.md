# Native lane checkpoint: unifilesmt

- Owner: Codex worker, `feature/native-unifilesmt`.
- Members: `chartappole_sh/unifilesmt.dll` (1,400 exports, including 1,284 C++ exports); no native project or active checkpoint exists on `main`.
- Release native gate: not run; no exact export batch is ready to build.
- Parked: all 1,400 exports. The implementation is PTC's `TK-2` subsystem (`system_1\\x86e_win64\\advapps\\TK-2\\obj\\unifilesmt.pdb`); the recorded PDB is absent from the Mathcad install and the repository has no source project. With no source or symbol data, no exact implementation subset is currently grounded. Resume when Creo's implementation/PDB or a reconstructable exact subset is available.

# Native lane checkpoint: chartappole_sh

- Owner: Codex worker, `feature/native-chartappole-sh`.
- Members: `chartappole_sh/chartappole_sh.dll` (2 exports); no native project or active checkpoint exists on `main`.
- Release native gate: not run; no exact export batch is ready to build.
- Parked: `DllCanUnloadNow` and `DllGetClassObject`. The latter requires the private Chart OLE COM class implementation; the DLL also depends on the separately built ChartDirector runtime. The recorded Creo PDB path (`system_1\\x86e_win64\\obj\\chartappole_sh.pdb`) is absent from the Mathcad install, and no source project is present in the repository.

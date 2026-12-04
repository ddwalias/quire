# Native I18nxmt lane checkpoint

- Owner: dispatched lane `task_2bbcc829bc48`; branch `feature/native-i18nxmt`.
- Closed subset: all 4 original exports (`btkUCol_CreateNew`, `btkUCol_Dispose`, `btkUCol_SetAttribute`, `btkUCol_WStrColl`) are byte exact; `.def` retains their original ordinals.
- Release native gate: `python tools/validation/native_gate.py --base main --project Quire.Native.I18nxmt --timeout 3600` passed, 4 checked, report `.mirror-cache/native-gate-87ba0a343854/native.json`.
- Remaining exports: none. The subset links through generated import libraries for mapped I18nmt, Ui18n68, and Baselibmt dependencies; those dependency bodies are outside this project batch.

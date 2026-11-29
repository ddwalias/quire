# Quire root leftovers

- Owner: codex-root-left; branch `feature/codex-root-left`.
- Members in this batch: `DropDownSelector.CurrentValueProperty`, `DropDownSelector.CheckedValueProperty`, `DropDownSelector.AddMeasuredDuplicateElemToHeaderDict`, and `AddonsCollection.GetDisplayTitle`.
- Release IL report: `.mirror-cache/release-il-919c7e12d0a6/release-il.json` — PASS, 2,781 checked, zero failures. `python tools/lint/lint.py --base main` passed.
- Remaining mismatches: `DropDownSelector` constructor, `SubscribeElementToClickEvent`, `UpdateHeaderFromChildItem`, and `SelectionChanged` still have generated stubs; Mathcad binds these through `DevComponents.WpfRibbon.ButtonDropDown`, while Quire maps the base to `Fluent.DropDownButton`. Other assigned root types remain pending.

# Quire root leftovers

- Owner: codex-root-left; branch `feature/codex-root-left`.
- Members in this batch: `DropDownSelector.CurrentValueProperty`, `DropDownSelector.CheckedValueProperty`, `DropDownSelector.CurrentDisplayLabelProperty`, `DropDownSelector.CurrentLabelProperty`, `DropDownSelector.CurrentDisplayLabel`, `DropDownSelector.CurrentLabel`, `DropDownSelector.AddMeasuredDuplicateElemToHeaderDict`, `LabelDropDown.HandleButtonExChecked`, `LabelDropDown.HandleCurrentValueChange`, `AddonsCollection.GetDisplayTitle`, and the six AddonsCollection fields.
- Release IL report: `.mirror-cache/release-il-179faf8af0e9/release-il.json` — PASS, 2,788 checked, zero failures. `python tools/lint/lint.py --base main` passed.
- Remaining mismatches: `DropDownSelector` constructor, `SubscribeElementToClickEvent`, `UpdateHeaderFromChildItem`, and `SelectionChanged` still have generated stubs; Mathcad binds these through `DevComponents.WpfRibbon.ButtonDropDown`, while Quire maps the base to `Fluent.DropDownButton`. Other assigned root types remain pending.

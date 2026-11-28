# WpfRibbon core lane checkpoint

- Owner: claude-ribbon2; branch `feature/claude-ribbon2`.
- Members: Ribbon, RibbonWindow, AdvWindow, RibbonBar, RibbonTab, RibbonTabPanel, RibbonBarPanel, Qat, QatBorder, ApplicationMenu (nested `RibbonBarPanel.ResizeOrderComparer` already mirrored; no closure or iterator types in scope).
- Release IL: `release_il.py --project Quire.DevComponents.WpfRibbon` PASS at landing; 5 of the 17 members parked earlier are now exact.
- Blocked (MirrorStub + MirrorBlocked placeholders):
  - AdvWindow.UpdateRegion(bool,int,int): Mathcad body is 4 instructions longer in the rounded-region block; cause not found.
  - RibbonWindow.UpdateWindowStyle: Mathcad emits callvirt on `new WindowInteropHelper(this).Handle` with no helper local slot; Roslyn emits call.
  - RibbonWindow.WindowMessageHandler: Mathcad starts with a discarded `ldarg/ldc 533/pop/pop`; no source form reproduces it.
  - RibbonWindow.WmNcCalcSize: Mathcad evaluates the chained `rgrc1 = rgrc0 = value` right side before the struct address.
  - Ribbon.GetRibbonTabIndex: Mathcad has one instruction fewer in the early-return paths.
  - Ribbon.SetupCustomizeContextMenu: Roslyn normalizes the `!AutoExpand` conditional; Mathcad keeps the negated brtrue layout.
  - Ribbon.GetQatLayoutDescription: Mathcad emits `?? throw` without the pop Roslyn adds.
  - Ribbon.SetQatLayoutDescription: one fewer local slot before the out-var `parentTab`; cause not found.
  - Ribbon.CreateQatItemCopy: Mathcad stores and reloads the ItemCopy local where Roslyn emits dup.
  - Ribbon.MergeDictionary: one more instruction in the Resources conditional; source form not found.
  - Ribbon.GetColorTable: Mathcad keeps the dead null initializer of an unused local.
  - Ribbon.InternalPreviewMouseButtonDown: one more instruction than any nesting of the early returns.

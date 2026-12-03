# WpfRibbon lane checkpoint (haiku)

- Owner: haiku worker, task task_98998b976efe. Branch `feature/haiku-wpfribbon-20261203`.
- Batch 1 members (exact, Release IL PASS, 1707 checked):
  - ContextGroup: all members, including the static OnStockColorChanged handler and the UpdateLabelGlassEffect guard form.
  - ButtonEx: constructor, explicit IPopupParentControl.IsPopupMode and QueryMouseCapturePopupClose, OnIsDefaultChanged, OnIsCancelChanged, SetPopupMode, IsItemItsOwnContainerOverride, OnIsSelectedChanged, InternalMouseButtonUp, OnInternalMenuModeChanged, GetBorderRenderState.
  - Interfaces IPopupParentControl, IButtonCommandParameter, IButtonDropDownCommandExtender: member declarations.
  - QatPanel: constructor-level fields, IsCompleteOverflow, GeneratedChildren, OverflowPanel, VisualChildrenCount, HasOnlyCustomizeItem, Children, MeasureOverride, OnItemsChanged, GetVisualChild.
  - RibbonContentPanel: all members except MeasureOverride and ArrangeOverride (parked).
  - RibbonBorder, RibbonTabBorder, WinApi.MONITORINFO: constructors.
  - Properties.Resources.ResourceManager, Properties.Settings static initializer, XAML GeneratedInternalTypeHelper (all five overrides and constructor).
- Parked (MirrorStub + MirrorBlocked, re-verified this batch):
  - QatPanel.ArrangeOverride: Mathcad reuses the DesiredSize struct in a local slot and orders Arrange arguments differently; alternate forms did not match.
  - QatPanel.GenerateChildren: Mathcad calls List.Add before GenerateNext; alternate while forms did not match.
  - RibbonContentPanel.MeasureOverride: Mathcad reads RibbonBackgroundChrome.TitleChromeHeight by callvirt on the field before Math.Max; local hoisting did not reproduce it.
  - RibbonContentPanel.ArrangeOverride: local slot and constant placement differ; source form not found.
- Remaining mismatches / not yet done (for the next batch):
  - Static registration constructors (no Quire counterpart, so still unverified): ButtonEx, ContextGroup, ButtonCommandParameter, RibbonContentPanel, WindowBorder, NavigationPaneLocalization (field initializers), Ribbon.
  - Stubs still open: ButtonDropDown (9), Ribbon (9), RibbonWindow (3), RibbonBackgroundChrome (2), PaneItem (2), Gallery (1), AdvWindow (1), ParentPopupControlImpl.OnLostMouseCapture, RibbonContentPanel earlier stubs done.
  - The earlier parks in ButtonDropDown, Ribbon, RibbonWindow, PaneItem, Gallery, RibbonBackgroundChrome, AdvWindow and RibbonTabBorder are unverified and have not been retried yet.

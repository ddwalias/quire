# WpfRibbon lane checkpoint (haiku)

- Owner: haiku worker, task task_006f4f0e41a2 (continues task_98998b976efe). Branch `feature/haiku-wpfribbon-20261203`.
- Landed on main: batch 1 `f98ad1ac1` with lint rename `9df87c4e7`; batch 2 `883bf2c87`; batch 3 Ribbon static constructor `39dbd1eb8`.

## Exact members (Release IL PASS)
- ContextGroup: all members, including the static OnStockColorChanged handler, UpdateLabelGlassEffect in guard form, and the static constructor.
- ButtonEx: constructor, explicit IPopupParentControl members, OnIsDefaultChanged, OnIsCancelChanged, SetPopupMode (local form), IsItemItsOwnContainerOverride, OnIsSelectedChanged (local form), InternalMouseButtonUp (early-return form), OnInternalMenuModeChanged, GetBorderRenderState, static constructor.
- Interfaces IPopupParentControl, IButtonCommandParameter, IButtonDropDownCommandExtender: member declarations.
- QatPanel: IsCompleteOverflow, GeneratedChildren, OverflowPanel (local form), VisualChildrenCount, HasOnlyCustomizeItem, Children, MeasureOverride, OnItemsChanged, GetVisualChild.
- RibbonContentPanel: all members except MeasureOverride and ArrangeOverride (parked below), static constructor.
- RibbonBorder, RibbonTabBorder, WinApi.MONITORINFO: constructors.
- Properties.Resources.ResourceManager, Properties.Settings static initializer, XAML GeneratedInternalTypeHelper.
- Static constructors: ButtonEx, ContextGroup, ButtonCommandParameter, RibbonContentPanel, WindowBorder, Ribbon; NavigationPaneLocalization by field initializers.
- Ribbon.GetQatLayoutDescription (explicit null check form).

## Parked (MirrorStub + MirrorBlocked), re-verified this batch
- QatPanel.ArrangeOverride: Mathcad reuses a DesiredSize struct slot and orders Arrange arguments differently; declared-outside variant did not match.
- QatPanel.GenerateChildren: Mathcad calls List.Add before GenerateNext; bottom-tested `as` while form tried, still differs at the first stloc.
- RibbonContentPanel.MeasureOverride: one callvirt on the TitleChromeHeight field read before Math.Max; if/else Size form and local hoisting tried.
- RibbonContentPanel.ArrangeOverride: local slot and constant placement differ; source form not found.
- PaneItem.OnMouseLeftButtonUp: Mathcad initializes the Rect with newobj plus stloc; Roslyn emits an in-place ctor call for every local assignment form tried.
- PaneItem.LoadImage: Mathcad keeps the dead image=null store and its try-local layout; Roslyn drops the store and reorders slots.
- RibbonBackgroundChrome.StartWindowDragMove: Mathcad's Rect, Point and Screen locals occupy different slots (first stloc at 11); Roslyn allocates in declaration order.
- RibbonBackgroundChrome.GetSystemCaptionHeight: Mathcad keeps an unused System.Drawing.Size local (maxstack 2, initlocals); Roslyn drops unused locals.
- RibbonTabBorder.MeasureOverride: Mathcad initializes the Size with newobj plus stloc; Roslyn emits an in-place ctor call.
- Gallery.GeneratePopupGalleryItems: bottom-tested while matches now; the pattern-local slots (category, renderSize) differ from Roslyn's declaration order; pattern and as forms tried.
- Ribbon.GetRibbonTabIndex: Mathcad has one instruction fewer on the early-return paths (bgt.s at #19); no source form reproduced it.
- Ribbon.SetupCustomizeContextMenu: Roslyn emits one fewer conditional branch than Mathcad (23 vs 24) for the AutoExpand visibility; both if and ternary forms tried.
- Ribbon.CreateQatItemCopy: Mathcad stores and reloads the ItemCopy local where Roslyn emits dup.
- Ribbon.MergeDictionary: Mathcad reads Application.Current.Resources with a different call and branch layout; direct, local and null-initialized forms tried.
- Ribbon.GetColorTable: Mathcad keeps the dead null initializer of an unused local; Roslyn drops it.
- Ribbon.InternalPreviewMouseButtonDown: Mathcad's first conditional branch on the OriginalSource cast has the opposite sense; direct as-cast and local forms tried.
- Ribbon.SetQatLayoutDescription, RibbonWindow (3), ButtonDropDown (9), AdvWindow.UpdateRegion, ParentPopupControlImpl.OnLostMouseCapture: not yet re-verified (see remaining).

## Remaining (not yet attempted in this lane)
- Ribbon.SetQatLayoutDescription, RibbonWindow.UpdateWindowStyle, WindowMessageHandler, WmNcCalcSize, ButtonDropDown's nine parks, AdvWindow.UpdateRegion, ParentPopupControlImpl.OnLostMouseCapture.
- Retry of the four recorded QatPanel and RibbonContentPanel parks with bool-local and bottom-tested-loop shapes was attempted above; the parks stand.

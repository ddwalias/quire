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
- Ribbon.SetQatLayoutDescription: Mathcad has one fewer local before the out var parentTab slot (ldloca 9 vs 10 at #74); the rest matches.
- RibbonWindow.UpdateWindowStyle: Mathcad uses callvirt on WindowInteropHelper.get_Handle where Roslyn emits call; no helper-local form reproduces it.
- RibbonWindow.WindowMessageHandler: Mathcad starts with a discarded ldc 533 and pop pair that the switch-based source does not produce.
- RibbonWindow.WmNcCalcSize: Mathcad loads the ref handled argument (ldarg.s 4) at #8 where Roslyn loads this for the glass test.
- AdvWindow.UpdateRegion(bool,int,int): Mathcad's rounded-region block is four instructions longer (first branch difference at #68).
- ButtonDropDown.OnKeyDown: the original's bool-to-FocusNavigationDirection conversion through the bit-mask form does not compile to the same shape (CS0030 on the enum cast).
- ButtonDropDown.OpenOnLoad: the lambda is <OpenOnLoad>b__236_0 in Mathcad and b__330_0 here; the closure ordinal depends on lambdas in other ButtonDropDown members.
- ButtonDropDown.OnAccessKeyPressed: Mathcad tests the source with isinst UIElement before any DependencyObject conversion; castclass DependencyObject at #5 differs.
- ButtonDropDown.OnParentControlIsSelectedChanged: Mathcad loads e.OriginalSource (ldarg.1) before the sender cast; the sender-first and source-first forms differ at #0 or #1.
- ButtonDropDown.GetBorderRenderState (protected virtual): Mathcad has one more instruction in the Rect and ternary block (br 79 vs 78 at #7).
- ButtonDropDown.UpdateInlineExpandParent: Mathcad calls InlineUIContainer.set_Child through callvirt where Roslyn emits call (#15).
- ButtonDropDown.SetInlineExpandVisibility: Mathcad has one more instruction before the PropertyInfo test (brtrue 71 vs 70 at #13).
- ButtonDropDown.UpdateKeyTipsState: Mathcad calls ShowKeyTipsForContext through callvirt after reading RibbonTab.ParentRibbon (call differs at #15).
- Ribbon.GetRibbonTabIndex, SetupCustomizeContextMenu, CreateQatItemCopy, MergeDictionary, GetColorTable, InternalPreviewMouseButtonDown: unchanged from the previous batch (reasons above).


## Remaining (not yet re-verified)
- ParentPopupControlImpl.OnLostMouseCapture: not attempted this batch.
- Retry of the four recorded QatPanel and RibbonContentPanel parks with bool-local and bottom-tested-loop shapes: the earlier parks stand; the retry in this batch has not run.
- Note: park.py leaves [MirrorVerified("Release IL")] above [MirrorStub]/[MirrorBlocked] on parked members; the docs treat MirrorVerified as provisional metadata, so the gate is unaffected. Flagged to the coordinator.

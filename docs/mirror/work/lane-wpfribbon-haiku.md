# WpfRibbon lane checkpoint (haiku)

- Owner: haiku worker, task task_006f4f0e41a2. Branch `feature/haiku-wpfribbon-20261203`.
- Landed on main earlier: batches through `f5c28f939` (Ribbon static constructor and re-verified parks).
- Local, not yet landed: QatPanel.GenerateChildren (exact), QatPanel.ArrangeOverride (exact), and the re-verified parks below.

## Exact this session (Release IL PASS)
- QatPanel.GenerateChildren: named overflow-panel local (`QatOverflowPanel overflowPanel = OverflowPanel;`) and `while ((uIElement = itemGenerator.GenerateNext() as UIElement) != null)`; the assignment condition gives Mathcad's dup/stloc/brtrue shape.
- QatPanel.ArrangeOverride: bottom-tested `for` over m_Children with Arrange(new Rect(num2, 0.0, width, Math.Max(height, finalSize.Height))).

## Parked (MirrorStub + MirrorBlocked), each re-verified this session against the Release IL gate or the Mathcad IL
- AdvWindow.cs: `private void UpdateRegion(bool redraw, int width, int height)` — Mathcad's rounded-region block is four instructions longer (first branch difference at #68, beq 283 vs 279)
- ButtonDropDown.cs: `private static void OnAccessKeyPressed(object sender, AccessKeyPressedEventArgs e)` — Mathcad tests the source with isinst UIElement before any DependencyObject conversion; the castclass DependencyObject at #5 differs and the as-cast and loop forms tried keep it
- ButtonDropDown.cs: `protected virtual eButtonRenderingState GetBorderRenderState()` — Mathcad has one more instruction in the Rect and ternary block (br 79 vs 78 at #7); the expression-statement Rect form and the ternary forms tried do not produce it
- ButtonDropDown.cs: `private void UpdateInlineExpandParent()` — Mathcad calls InlineUIContainer.set_Child through callvirt on a new object where Roslyn emits call (first difference at #15); no source form reproduces it
- ButtonDropDown.cs: `private void SetInlineExpandVisibility(Visibility v)` — Mathcad has one more instruction before the PropertyInfo test (brtrue 71 vs 70 at #13); the pattern-local and single-exit forms tried do not add it
- ButtonDropDown.cs: `private void UpdateKeyTipsState()` — Mathcad calls ShowKeyTipsForContext on the Ribbon receiver through callvirt after reading RibbonTab.ParentRibbon (call differs at #15); the null-conditional and guard forms tried differ
- ButtonDropDown.cs: `private static void OnParentControlIsSelectedChanged(object sender, RoutedPropertyChangedE` — Mathcad loads e.OriginalSource (ldarg.1) before it casts sender (castclass at #0 vs ldarg.1 at #1); the sender-first form tried still differs at #1, and the source-first form differs at #0
- ButtonDropDown.cs: `private void OpenOnLoad(object sender, RoutedEventArgs e)` — Its lambda is named <OpenOnLoad>b__330_0 where Mathcad has b__236_0, so the closure ordinal depends on lambdas in other ButtonDropDown members that are not yet in Mathcad order
- ButtonDropDown.cs: `protected override void OnKeyDown(KeyEventArgs e)` — The original converts a bool-valued modifier test to FocusNavigationDirection through an int-width form that the C# source does not express directly; the bit-mask and enum-cast forms tried do not compile to the same shape
- Gallery.cs: `private void GeneratePopupGalleryItems(Panel p)` — Mathcad's first loop calls ArrayList.Add before GenerateNext (calls differ at #10), and the second loop's pattern cast is castclass ContentPresenter where Roslyn emits isinst UIElement
- PaneItem.cs: `protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)` — Mathcad initializes the Rect with newobj plus stloc; Roslyn emits an in-place ctor call for the Rect local (first difference at #12)
- PaneItem.cs: `private Image LoadImage(string imageSource)` — Mathcad keeps the dead image = null store before the try (ldnull at #7); Roslyn drops the store
- ParentPopupControlImpl.cs: `public static void OnLostMouseCapture(object sender, MouseEventArgs e)` — Mathcad branches the first Mouse.Captured == popupParentControl return to a shared exit at offset 243 (beq 243 at #5) and tests IInputElement with isinst where Roslyn tests FrameworkElement at #19; the method is four instructions longer (252 vs 248)
- Ribbon.cs: `private int GetRibbonTabIndex(int start, int direction)` — Mathcad has one instruction fewer on the early-return paths (bgt.s at #19, Mathcad 25 vs Roslyn 26); the while and early-return forms tried do not change it
- Ribbon.cs: `private void SetupCustomizeContextMenu(ContextMenu cm, FrameworkElement elem)` — Roslyn emits one fewer conditional branch than Mathcad (23 vs 24) for the AutoExpand visibility; first difference at #61 brfalse.s vs brtrue.s
- Ribbon.cs: `private void SetQatLayoutDescription(string layoutDesc)` — Mathcad has one fewer local before the out var parentTab slot (ldloca 9 vs 10 at #74); the rest of the method matches
- Ribbon.cs: `public object CreateQatItemCopy(object element)` — Mathcad stores and reloads the ItemCopy local (stloc.1 at #38) where Roslyn emits dup
- Ribbon.cs: `private void MergeDictionary(ResourceDictionary rd)` — Mathcad starts with ldnull where Roslyn calls Application.get_Current (first difference at #0)
- Ribbon.cs: `private static ResourceDictionary GetColorTable(eRibbonVisualStyle colorTable)` — Mathcad keeps the dead null initializer of an unused local (ldnull at #0); Roslyn drops it
- Ribbon.cs: `private void InternalPreviewMouseButtonDown(MouseButtonEventArgs e)` — Mathcad tests the OriginalSource with isinst Popup first where Roslyn casts to DependencyObject (type operations differ at #1); the first conditional branch also has the opposite sense
- RibbonBackgroundChrome.cs: `private bool StartWindowDragMove(bool handlingMouseDownEvent)` — Mathcad's Rect, Point and Screen locals occupy different slots (first stloc at 11 where Roslyn uses 6 at #46); Roslyn allocates in declaration order
- RibbonBackgroundChrome.cs: `private int GetSystemCaptionHeight()` — Mathcad keeps an unused System.Drawing.Size local (maxstack 2, initlocals); Roslyn drops unused locals and emits maxstack 8 (header differs at #2)
- RibbonContentPanel.cs: `protected override Size MeasureOverride(Size availableSize)` — Mathcad calls InternalChildren first and keeps the collection on the evaluation stack while the Size locals are initialized and GetIsMinimumSized is called; C# evaluates the foreach operand after those statements, so the first difference is at #0
- RibbonContentPanel.cs: `protected override Size ArrangeOverride(Size finalSize)` — Mathcad loads InternalChildren before the three null stores and keeps it on the stack (249 vs 248 entries from #0), which a foreach cannot express; the WindowBorderThickness read order also differs at #24
- RibbonTabBorder.cs: `protected override Size MeasureOverride(Size constraint)` — Mathcad initializes the Size result with newobj plus stloc; Roslyn emits an in-place ctor call for the new Size(...) local (first difference at #1)
- RibbonWindow.cs: `private void UpdateWindowStyle()` — Mathcad uses callvirt on WindowInteropHelper.get_Handle where Roslyn emits call (first difference at #9)
- RibbonWindow.cs: `private nint WindowMessageHandler(nint hwnd, int msg, nint wParam, nint lParam, ref bool h` — Mathcad loads ldarg.2 first and uses constant 132 where Roslyn loads ldsfld Zero and 131 (first difference at #0)
- RibbonWindow.cs: `private nint WmNcCalcSize(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)` — Mathcad loads the ref handled argument (ldarg.s 4) at #8 where Roslyn loads this for the glass test

## Notes
- park.py leaves [MirrorVerified("Release IL")] above [MirrorStub]/[MirrorBlocked] on parked members; the docs treat MirrorVerified as provisional, so the gate is unaffected. Flagged to the coordinator.
- Each full gate lists every mismatching member; the "re-verified" reasons above are its first differences, not earlier notes.

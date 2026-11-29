# Quire root 2 — ribbon bars and small controls

- Owner: claude (Orca task `task_fa8e37bc97e2`), branch `feature/claude-root2`.
- Scope: root-project types with stubs other than SpiritMainWindow and the root1 types.

## Batch 1

- TabManager (all members except those blocked by nothing; DockWindow now the original `DevComponents.WpfDock.DockWindow`), WindowTabTupleData (`Wnd`, `Header`), Controls.CustomNumericUpDown, Controls.ExcelGrid, Controls.ColorPicker, StatusBarControls.StatusRibbonBar, Behaviors.BaseUIFunctionalityAttachedBehavior (members not touching the `Behavior<T>` base).
- XAML-compiler members (fields typed with the original `DevComponents.WpfRibbon` types, `InitializeComponent`, `_CreateDelegate`, both `Connect`s) of the 36 ribbon-bar types and ColorPicker/CustomNumericUpDown/ExcelGrid/StatusRibbonBar.
- Blocked: every ribbon-bar `.ctor` (generated base is `Fluent.RibbonGroupBox`, Mathcad calls `DevComponents.WpfRibbon.RibbonBar::.ctor`); BaseUI `OnAttached`/`OnLoaded`/`AddTrialAndFreemiumToolTip`/`.ctor` (generated base is `Microsoft.Xaml.Behaviors.Behavior<T>`, Mathcad calls `System.Windows.Interactivity.Behavior<T>`); `ColorPicker.HandleDisplayCustomColorPickerDialog` (callvirt `ShowDialog` on a newobj receiver).

## Batch 3 (root project)

Owner: claude-root2. Branch: `feature/claude-root2`. XAML-compiler members (fields, `InitializeComponent`,
`_CreateDelegate`, `Connect`) and handlers for ~24 more XAML-backed types (CustomColorCanvas, CustomColorPicker, Zoom,
DimensionsEditDialog, MathFormatWithDebugTab, VCardDisplay, dictionaries, etc.). TabManager drag closure guard fixed
(`!(Math.Abs(delta) > MouseMoveSensitivity)`).

Remaining mismatches (blocked on the generated base classes, report to maintainer): ctors of the ribbon bars,
ApplicationMenuControl, DropDownSelector(Item), LabelDropDown, QatControl, MathFormatWithDebugTab,
MultiLineBinaryLinearNodeDebugFormat (generated base is Fluent.*, Mathcad's is DevComponents.WpfRibbon.*); BaseUI
`Behavior<T>` members; ColorPicker ShowDialog and TextStyles Execute (Roslyn emits `call` for a newobj receiver).

## Batch 4 (root project)

Mirrored: FontSizeComboBox, FontFamilyComboBox, TextStyleComboBox, NumberOfPointsComboBox, OptOutQualityAgentHandler,
FindUserProperties, FlexingStackPanel, ScrollViewerGrid, FunctionLabel, FunctionBrowser, FreemiumAboutBox,
PrintInProgressDialog (XAML members + handlers).

Blocked (kept as `[MirrorStub, MirrorBlocked]`): FontSizeComboBox.UpdateTagFontSizeDataSource and
OptOutQualityAgentHandler.UpdateIsReportSendingEnabled (Mathcad materializes the comparison chain as a bool before
branching), FlexingStackPanel.MeasureOverride (Where result kept on the eval stack across statements),
FunctionBrowser.GetNotFocusedChildLabel (call vs callvirt), FunctionBrowser.DoMoveFocus (synthesized Control temp for the
pattern switch), FunctionLabel Execute shape matches via a switch on Command.

Batch 4 landed on main (4946284b8, fb48dbeb9). Follow-up: UniqueTextStyleNameHelper.TextStyleNamesProperty.
Parked: LocalizedFontNameConverter and SaveAndSyncErrorWarningDialog.Show need the whole class in one partial in Mathcad
order (local-function / closure ordinals); remaining base-dependent members wait for the DevComponents consumer switch.

## Batch 6 (root project)

Exact: MathcadPrimeClassFactory, MathcadPrimeClassFactoryObsolete, MathcadPrimeEngNoteClassFactory,
MathcadPrimeEngNotePlusClassFactory (18 members), AllFunctionsBrowserTreeViewUIFunctionalityAttachedBehavior (8 members),
AutomationServiceEngNote/EngNotePlus CMathcadPrimeApplication (91 members in total across both).

Blocked stubs: AllFunctionsBrowser OnLoaded and PerformActionForEachTreeViewCategoryItem (Behavior<T> base:
AssociatedObject comes from Microsoft.Xaml.Behaviors), its FunctionBrowserFunctionViewByCategoryViewRefreshed,
UpdateElementBehavior and CollapseAllLockedCategories (closure ordinal one higher than Mathcad), GetItemCategoriesFunctionalityKeys
(Mathcad reuses the pattern local for the second unbox); CMathcadPrimeApplication Subscribes/Unsubscribes, OnPingClient, Quit,
DoTryToCloseMathcadPrime, Open, CloseAll (closure ordinals).

Open question for the maintainer: the closure ordinal of b__N_M equals the member's index in the class's member list (field and
method order), so the explicit constructor in the generated partial shifts every later ordinal by one. Moving the constructor
to the end of the hand-written file was not tested.

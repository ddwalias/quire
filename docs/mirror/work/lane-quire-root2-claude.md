# Quire root 2 — ribbon bars and small controls

- Owner: claude (Orca task `task_fa8e37bc97e2`), branch `feature/claude-root2`.
- Scope: root-project types with stubs other than SpiritMainWindow and the root1 types.

## Batch 1

- TabManager (all members except those blocked by nothing; DockWindow now the original `DevComponents.WpfDock.DockWindow`), WindowTabTupleData (`Wnd`, `Header`), Controls.CustomNumericUpDown, Controls.ExcelGrid, Controls.ColorPicker, StatusBarControls.StatusRibbonBar, Behaviors.BaseUIFunctionalityAttachedBehavior (members not touching the `Behavior<T>` base).
- XAML-compiler members (fields typed with the original `DevComponents.WpfRibbon` types, `InitializeComponent`, `_CreateDelegate`, both `Connect`s) of the 36 ribbon-bar types and ColorPicker/CustomNumericUpDown/ExcelGrid/StatusRibbonBar.
- Blocked: every ribbon-bar `.ctor` (generated base is `Fluent.RibbonGroupBox`, Mathcad calls `DevComponents.WpfRibbon.RibbonBar::.ctor`); BaseUI `OnAttached`/`OnLoaded`/`AddTrialAndFreemiumToolTip`/`.ctor` (generated base is `Microsoft.Xaml.Behaviors.Behavior<T>`, Mathcad calls `System.Windows.Interactivity.Behavior<T>`); `ColorPicker.HandleDisplayCustomColorPickerDialog` (callvirt `ShowDialog` on a newobj receiver).

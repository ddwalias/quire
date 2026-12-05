using Quire.Controls.ControlAdorners;
using Quire.Wpf;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.Controls.InputControls;
using Quire.EquationEditor.View;
using Quire.Matrices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using Quire.EquationEditor.Tree;
using System;
using System.ComponentModel;

namespace Quire.Controls.InputControls;

[global::Quire.Mirror.MirrorOf("Ptc.Controls.InputControls.EditableComboBoxVisualTable, Ptc.Controls.EquationControl")]
public partial class EditableComboBoxVisualTable : global::Quire.Controls.Core.VisualTableContents, global::Quire.EquationEditor.View.IEditableComboBoxVisualTable, global::Quire.Wpf.ICanBlockUndoRedo, global::System.Windows.Markup.IComponentConnector
{
    private global::System.Nullable<global::System.Windows.Point> _mouseDownPoint;
    private global::System.Nullable<global::System.Windows.Point> _lastPositionCellSelectionWasCreated;
    private global::Quire.Controls.ControlAdorners.OvertypeAdorner _overtypeAdorner;
    private readonly global::Quire.Controls.InputControls.EditableComboBoxViewModel _viewModel;
    private int _rows;
    private bool _contentLoaded;
    internal EditableComboBoxVisualTable(global::Quire.Controls.InputControls.EditableComboBoxViewModel viewModel, global::Quire.Controls.InputControls.EditableComboBoxTableCellsFontFormats cellsFontFormats, global::Quire.Controls.Core.ExtendedFont operatorFormat) : base(new EditableComboBoxLayoutManager())
    {
        _viewModel = viewModel;
        DataContext = _viewModel;
        InitializeComponent();
        Loaded += (object sender, global::System.Windows.RoutedEventArgs args) =>
        {
            GetChildElemAtRowColumn(_viewModel.SelectedTableRowIndex, 0)?.Focus();
        };
        Focusable = true;
        ColumnSpacing = 4d;
        RowSpacing = 3d;
        Padding = new global::System.Windows.Thickness(6d, 4d, 6d, 4d);
        Margin = new global::System.Windows.Thickness(0d);
        ColumnAlignment = global::Quire.Controls.Core.ColumnAlignments.CenterAlign;
        BindCommands();
        AddHandler(global::System.Windows.UIElement.GotFocusEvent, (global::System.Windows.RoutedEventHandler)((object sender, global::System.Windows.RoutedEventArgs args) =>
        {
            _viewModel.SelectedTableRowIndex = GetCellDataFromTextBox(args.Source, out _)?.Row ?? _viewModel.SelectedTableRowIndex;
        }), true);
        AddHandler(global::System.Windows.Controls.Primitives.TextBoxBase.TextChangedEvent, (global::System.Windows.Controls.TextChangedEventHandler)((object sender, global::System.Windows.Controls.TextChangedEventArgs args) =>
        {
            FireContentChanged();
        }));
        AddOrRemoveLostFocusHandler(true);
        _viewModel.CellsAdded += HandleNewCellsAdded;
        _viewModel.RowsDeleted += HandleRowsDeleted;
        _viewModel.ColumnsDeleted += HandleColumnsDeleted;
        _viewModel.PropertyChanged += OnPropertyChanged;
        IsVisibleChanged += OnIsVisibleChanged;
        Refresh(cellsFontFormats, operatorFormat);
    }
        public override int Rows => _rows;
        public override int CellCount => Columns * Rows;
        bool ICanBlockUndoRedo.BlockUndoRedo => true;
    public IEditableComboBoxViewModel ViewModel => _viewModel;
    public bool IsActive => IsVisible;
    public ExtendedFont OperatorFormat
    {
        get;
        private set;
    }
    private EditableComboBoxTableCellsFontFormats CellsFontFormats
    {
        get;
        set;
    }
    private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == "SelectedCells" && IsMeasureValid && IsArrangeValid)
        {
            UpdateAdornerLocationToSelectedCells();
        }
    }
    public void Refresh(global::Quire.Controls.InputControls.EditableComboBoxTableCellsFontFormats newCellsFontFormats, global::Quire.Controls.Core.ExtendedFont operatorFormat)
    {
        CellsFontFormats = newCellsFontFormats;
        OperatorFormat = operatorFormat;
        if (IsVisualDataEqualsViewModelTableData())
        {
            return;
        }
        Children.Clear();
        UpdateRowsColumnsIndex();
        _viewModel.AllCells.Each((global::Quire.Controls.InputControls.ICellData cellData) =>
        {
            Children.Add(BuildTextBoxControl(cellData));
        });
        global::Quire.DebugTools.DevAssert(IsCellCountValid(), null);
    }
        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorBlocked("re-checked with a third shape: predeclaring Thickness margin and Size result, then assigning them, gives Mathcad's first two slots but adds a third double local for the new Size constructor and reads Margin once before both midpoint calls. Mathcad reloads Margin at each use and keeps the Size returned by base.MeasureOverride on the evaluation stack through the remaining statements; Roslyn materializes locals instead. Earlier natural and expression-assignment forms also mismatch the two target slots.")]
        protected override Size MeasureOverride(Size availableSize) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
        protected override Size ArrangeOverride(Size finalSize)
        {
            Size result = base.ArrangeOverride(finalSize);
            UpdateAdornerLocationToSelectedCells();
            return result;
        }
    private bool IsCellCountValid()
    {
        return Rows == _viewModel.Rows && Columns == _viewModel.Columns && Children.Count == Rows * Columns;
    }
    private void UpdateRowsColumnsIndex()
    {
        _rows = _viewModel.Rows;
        Columns = _viewModel.Columns;
    }
    public event global::System.Action ContentChanged;
    private void FireContentChanged()
    {
        ContentChanged?.Invoke();
    }
        private void BindCommands()
        {
            CommandBindings.Add(new CommandBinding(EquationCommands.InsertRow, HandleInsertRow, CanInsertRow));
            CommandBindings.Add(new CommandBinding(EquationCommands.InsertColumn, HandleInsertColumn, CanInsertColumn));
            CommandBindings.Add(new CommandBinding(EquationCommands.DeleteRow, HandleDeleteRows, CanDeleteRows));
            CommandBindings.Add(new CommandBinding(EquationCommands.DeleteColumn, HandleDeleteColumns, CanDeleteColumns));
            CommandBindings.Add(new CommandBinding(EquationCommands.Delete, HandleOnDeleteSelection, CanDeleteSelection));
            CommandBindings.Add(new CommandBinding(EquationCommands.ClearCells, HandleOnClearSelectedCells, CanClearSelectedCells));
            CommandBindings.Add(new CommandBinding(EditingCommands.EnterParagraphBreak, OnCloseEditMode));
            CommandBindings.Add(new CommandBinding(EditingCommands.TabForward, ForwardTabNavigate, CanTabNavigate));
            CommandBindings.Add(new CommandBinding(EditingCommands.TabBackward, BackwardTabNavigate, CanTabNavigate));
            CommandBindings.Add(new CommandBinding(EditableComboBoxCommands.CloseEditingMode, OnCloseEditMode));
            WpfUtils.AddPreemptiveCommandBinding(this, EditingCommands.MoveLeftByCharacter, OnPreviewMoveLeftByCharacter, null, bindingMarksEventAsHandled: false);
            WpfUtils.AddPreemptiveCommandBinding(this, EditingCommands.MoveRightByCharacter, OnPreviewMoveRightByCharacter, null, bindingMarksEventAsHandled: false);
            WpfUtils.AddPreemptiveCommandBinding(this, EditingCommands.MoveUpByLine, OnPreviewMoveUpByLine, null, bindingMarksEventAsHandled: false);
            WpfUtils.AddPreemptiveCommandBinding(this, EditingCommands.MoveDownByLine, OnPreviewMoveDownByLine, null, bindingMarksEventAsHandled: false);
            AddGivenCommandKeyGesturesToInstanceInputBinding(ApplicationCommands.Undo);
            AddGivenCommandKeyGesturesToInstanceInputBinding(ApplicationCommands.Redo);
        }
    private void AddGivenCommandKeyGesturesToInstanceInputBinding(global::System.Windows.Input.RoutedCommand command)
    {
        InputBindings.AddRange(global::Quire.Controls.EquationCommands.GetCommandKeyGestures(command)
            .Select((global::System.Windows.Input.KeyGesture keyGesture) => new global::System.Windows.Input.KeyBinding(command, keyGesture))
            .ToList());
    }
        private void CanInsertRow(object sender, CanExecuteRoutedEventArgs e)
        {
            bool canExecute = false;
            if (!_viewModel.AreThereSelectedCells && IsTextBoxDataContextIsCellData(e.Source, out var cellData, out var _))
            {
                canExecute = cellData == null || cellData.Row != 0 || !(e.Parameter is Direction direction) || direction != Direction.Up;
            }
            e.CanExecute = canExecute;
        }
        private void HandleInsertRow(object sender, ExecutedRoutedEventArgs e)
        {
            if (IsTextBoxDataContextIsCellData(e.Source, out var cellData, out var textBox))
            {
                Direction direction;
                object parameter = e.Parameter;
                if (parameter is Direction)
                {
                    direction = (Direction)parameter;
                }
                else
                {
                    direction = ((cellData.Row > 0 && textBox.CaretIndex == 0 && textBox.Text.IsNotEmpty()) ? Direction.Up : Direction.Down);
                }
                if (_viewModel.InsertRow(cellData, direction))
                {
                    MoveFocusFromElementAfterRowColumnWereInserted((FocusNavigationDirection)((direction == Direction.Down) ? 7 : 6), cellData);
                }
                DebugTools.DevAssert(IsCellCountValid(), null);
                e.Handled = true;
            }
            else
            {
                DebugTools.FailAssertion(null, Array.Empty<object>());
            }
            FireContentChanged();
        }
        private void CanInsertColumn(object sender, CanExecuteRoutedEventArgs e)
        {
            bool canExecute = false;
            if (!_viewModel.AreThereSelectedCells && IsTextBoxDataContextIsCellData(e.Source, out var cellData, out var _))
            {
                canExecute = cellData == null || cellData.Column != 0 || !(e.Parameter is Direction direction) || direction != Direction.Left;
            }
            e.CanExecute = canExecute;
        }
        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorBlocked("re-checked with four measured shapes: ternary and if/else emit brfalse to the Right arm at IsNotEmpty where Mathcad branches true to Left; the negated && form reverses that branch; a named isAtTextStart bool produces extra ceq/branch instructions and duplicates the Direction local. Mathcad uses exactly four locals (IReadonlyCellData, TextBox, Direction, object), stores the direction once at the join, and lets Right fall through.")]
        private void HandleInsertColumn(object sender, ExecutedRoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
        private void CanDeleteRows(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = (_viewModel.AreThereSelectedCells ? _viewModel.CanDeleteRow(Math.Max(GetRowFromTextBoxIndex(SelectedCells.Item1), GetRowFromTextBoxIndex(SelectedCells.Item2))) : (IsTextBoxDataContextIsCellData(e.Source, out var cellData, out var _) && _viewModel.CanDeleteRow(cellData.Row)));
        }
        private void HandleDeleteRows(object sender, ExecutedRoutedEventArgs e)
        {
            IReadonlyCellData cellData;
            TextBox textBox;
            if (_viewModel.AreThereSelectedCells)
            {
                _viewModel.DeleteRows(GetRowFromTextBoxIndex(SelectedCells.Item1), GetRowFromTextBoxIndex(SelectedCells.Item2), assertIfCannotDelete: false, isFinishedEditingMode: false);
            }
            else if (IsTextBoxDataContextIsCellData(e.Source, out cellData, out textBox))
            {
                _viewModel.DeleteRows(cellData.Row, cellData.Row, assertIfCannotDelete: true, isFinishedEditingMode: false);
            }
            else
            {
                DebugTools.FailAssertion(null, Array.Empty<object>());
            }
            DebugTools.DevAssert(IsCellCountValid(), null);
            e.Handled = true;
            FireContentChanged();
        }
        private void CanDeleteColumns(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = (_viewModel.AreThereSelectedCells ? _viewModel.CanDeleteColumn(Math.Max(GetColumnFromTextBoxIndex(SelectedCells.Item1), GetColumnFromTextBoxIndex(SelectedCells.Item2))) : (IsTextBoxDataContextIsCellData(e.Source, out var cellData, out var _) && _viewModel.CanDeleteColumn(cellData.Column)));
        }
        private void HandleDeleteColumns(object sender, ExecutedRoutedEventArgs e)
        {
            IReadonlyCellData cellData;
            TextBox textBox;
            if (_viewModel.AreThereSelectedCells)
            {
                _viewModel.DeleteColumns(GetColumnFromTextBoxIndex(SelectedCells.Item1), GetColumnFromTextBoxIndex(SelectedCells.Item2), assertIfCannotDelete: false, isFinishedEditingMode: false);
            }
            else if (IsTextBoxDataContextIsCellData(e.Source, out cellData, out textBox))
            {
                _viewModel.DeleteColumns(cellData.Column, cellData.Column, assertIfCannotDelete: true, isFinishedEditingMode: false);
            }
            else
            {
                DebugTools.FailAssertion(null, Array.Empty<object>());
            }
            DebugTools.DevAssert(IsCellCountValid(), null);
            e.Handled = true;
            FireContentChanged();
        }
    private void CanDeleteSelection(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = _viewModel.AreThereSelectedCells;
    }
        private void HandleOnDeleteSelection(object sender, ExecutedRoutedEventArgs e)
        {
            if (_viewModel.AreThereSelectedCells)
            {
                _viewModel.RemoveOrClearSelectedCells(SelectedCells.Item1, SelectedCells.Item2, onlyClearSelectionContent: false);
                DebugTools.DevAssert(IsCellCountValid(), null);
                e.Handled = true;
                FireContentChanged();
            }
        }
        private void CanClearSelectedCells(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = (_viewModel.AreThereSelectedCells ? (!_viewModel.AreAllSelectedCellsEmpty(SelectedCells.Item1, SelectedCells.Item2)) : (IsTextBoxDataContextIsCellData(this.GetFocusedElementInSameScope(), out var cellData, out var _) && !cellData.IsEmpty()));
        }
        private void HandleOnClearSelectedCells(object sender, ExecutedRoutedEventArgs e)
        {
            IReadonlyCellData cellData;
            TextBox textBox;
            if (_viewModel.AreThereSelectedCells)
            {
                _viewModel.RemoveOrClearSelectedCells(SelectedCells.Item1, SelectedCells.Item2, onlyClearSelectionContent: true);
            }
            else if (IsTextBoxDataContextIsCellData(this.GetFocusedElementInSameScope(), out cellData, out textBox) && DebugTools.DevAssert(!cellData.IsEmpty(), null).Passed)
            {
                _viewModel.ClearCellContent(cellData);
            }
            e.Handled = true;
            FireContentChanged();
        }
    private void HandleNewCellsAdded(global::System.Collections.Generic.IEnumerable<global::Quire.Controls.InputControls.ICellData> newCells)
    {
        if (global::Quire.DebugTools.DevAssert(newCells.IsNotEmpty(), null).Failed)
        {
            return;
        }
        UpdateRowsColumnsIndex();
        newCells.Select((global::Quire.Controls.InputControls.ICellData cell) => (global::Quire.Matrices.MatrixHelper.IndexOf(cell.Row, cell.Column, Columns), cell: cell))
            .ToList()
            .OrderBy(((int index, global::Quire.Controls.InputControls.ICellData cell) item) => item.index)
            .ToList()
            .Each(((int index, global::Quire.Controls.InputControls.ICellData cell) item) =>
            {
                Children.Insert(item.index, BuildTextBoxControl(item.cell));
            });
    }
        private void MoveFocusedElementAndUpdateSelectedRowAfterRowsDeleted(int fromRowIndex, int toRowIndex, bool isFinishedEditingMode)
        {
            bool isLastRow = toRowIndex == Rows - 1;
            if (isFinishedEditingMode)
            {
                if (_viewModel.SelectedTableRowIndex >= fromRowIndex)
                {
                    _viewModel.SelectedTableRowIndex = _viewModel.SelectedTableRowIndex > toRowIndex
                        ? _viewModel.SelectedTableRowIndex - (toRowIndex - fromRowIndex + 1)
                        : (isLastRow ? fromRowIndex - 1 : fromRowIndex);
                }
            }
            else
            {
                if (IsTextBoxDataContextIsCellData(this.GetFocusedElementInSameScope(), out var cellData, out var textBox))
                {
                    DebugTools.DevAssert(cellData.Row == fromRowIndex && fromRowIndex == toRowIndex, null);
                    if (DebugTools.IsDebug)
                    {
                        DebugTools.DevAssert(_viewModel.SelectedTableRowIndex == GetRowFromTextBoxIndex(Children.IndexOf(textBox)), null);
                    }
                }
                else
                {
                    cellData = GetCellDataAtRowColumnFromVisualTableChildren(isLastRow ? fromRowIndex : toRowIndex, 0);
                }
                if (DebugTools.AssertNotNull(cellData, null).Passed)
                {
                    MoveFocusedElement((FocusNavigationDirection)(isLastRow ? 6 : 7), cellData);
                }
            }
            DebugTools.DevAssert(0 <= _viewModel.SelectedTableRowIndex && _viewModel.SelectedTableRowIndex < _viewModel.Rows, null);
        }
        private void HandleRowsDeleted(int fromRowIndex, int toRowIndex, bool isFinishedEditingMode)
        {
            if (DebugTools.DevAssert(Rows > 1 && toRowIndex < Rows && fromRowIndex <= toRowIndex, null).Failed)
            {
                return;
            }
            MoveFocusedElementAndUpdateSelectedRowAfterRowsDeleted(fromRowIndex, toRowIndex, isFinishedEditingMode);
            for (int num = toRowIndex; num >= fromRowIndex; num--)
            {
                for (int num2 = Columns - 1; num2 >= 0; num2--)
                {
                    DeleteChildFrameworkElementAtRowColumn(num, num2, Columns);
                }
            }
            UpdateRowsColumnsIndex();
        }
        private void HandleColumnsDeleted(int fromColumnIndex, int toColumnIndex, bool isFinishedEditingMode)
        {
            if (DebugTools.DevAssert(Columns > 1 && toColumnIndex < Columns && fromColumnIndex <= toColumnIndex, null).Failed)
            {
                return;
            }
            if (!isFinishedEditingMode)
            {
                bool isLastColumn = toColumnIndex == Columns - 1;
                if (IsTextBoxDataContextIsCellData(this.GetFocusedElementInSameScope(), out var cellData, out _))
                {
                    DebugTools.DevAssert(cellData.Column == fromColumnIndex && fromColumnIndex == toColumnIndex, null);
                }
                else
                {
                    cellData = GetCellDataAtRowColumnFromVisualTableChildren(0, isLastColumn ? fromColumnIndex : toColumnIndex);
                }
                if (DebugTools.AssertNotNull(cellData, null).Passed)
                {
                    MoveFocusedElement(isLastColumn ? FocusNavigationDirection.Previous : FocusNavigationDirection.Next, cellData);
                }
            }
            int remainingColumns = Columns;
            for (int column = toColumnIndex; column >= fromColumnIndex; column--)
            {
                for (int row = Rows - 1; row >= 0; row--)
                {
                    DeleteChildFrameworkElementAtRowColumn(row, column, remainingColumns);
                }
                remainingColumns--;
            }
            UpdateRowsColumnsIndex();
        }
        private void DeleteChildFrameworkElementAtRowColumn(int row, int column, int numOfColumns)
        {
            int index = MatrixHelper.IndexOf(row, column, numOfColumns);
            if (DebugTools.DevAssert(0 <= index && index < Children.Count, null).Failed)
            {
                return;
            }
            if (!(Children[index] is FrameworkElement frameworkElement))
            {
                DebugTools.FailAssertion(Children[index].GetType().Name);
                return;
            }
            frameworkElement.DataContext = null;
            Children.RemoveAt(index);
        }
        public IMathFormat GetCellFormatAt(int row, int column)
        {
            TextBox textBox = GetChildElemAtRowColumn(row, column) as TextBox;
            if (!DebugTools.AssertNotNull(textBox, null).Passed)
            {
                return null;
            }
            return new MathFormatValues
            {
                FontFamilyName = textBox.FontFamily.Source,
                FontSize = textBox.FontSize,
                IsBold = (textBox.FontWeight == FontWeights.Bold),
                IsItalic = (textBox.FontStyle == FontStyles.Italic),
                IsUnderline = textBox.TextDecorations?.SequenceEqual(TextDecorations.Underline),
                FontColor = (textBox.Foreground as SolidColorBrush)?.Color,
                HighlightColor = (textBox.Background as SolidColorBrush)?.Color
            };
        }
        private void SetTextBoxCellFontFormatProperties(IReadonlyCellData cell, TextBox textBox)
        {
            textBox.FontFamily = CellsFontFormats.CellFontFamily;
            bool flag = EditableComboBoxViewModel.IsUnitCell(cell.Row, cell.Column);
            textBox.Foreground = CellsFontFormats.GetCellForeground(flag);
            if (flag)
            {
                textBox.FontWeight = CellsFontFormats.UnitCellFontWeight;
                textBox.FontStyle = CellsFontFormats.UnitCellFontStyle;
                textBox.TextDecorations = CellsFontFormats.UnitCellTextDecorations;
            }
        }
    private ComboBoxCellDataType GetCellDataType(ICellData cell)
    {
        int row = cell.Row;
        int column = cell.Column;
        if (EditableComboBoxViewModel.IsTitleCell(row, column))
        {
            return ComboBoxCellDataType.Titles;
        }

        if (EditableComboBoxViewModel.IsUnitCell(row, column))
        {
            return ComboBoxCellDataType.Units;
        }

        return ComboBoxCellDataType.Values;
    }
    private global::System.Windows.Controls.TextBox BuildTextBoxControl(global::Quire.Controls.InputControls.ICellData cell)
    {
        global::System.Windows.Controls.TextBox textBox = new global::System.Windows.Controls.TextBox
        {
            DataContext = cell,
            FontSize = global::Quire.Wpf.WpfUtils.PointsToDips(global::Quire.Controls.Core.FontConstants.DefaultMathFontSizeInPoints),
            AcceptsReturn = false
        };
        global::Quire.EquationEditor.Tree.ComboBoxCellDataType cellDataType = GetCellDataType(cell);
        global::Quire.Wpf.WpfUtils.AddPreemptiveCommandBinding(textBox, global::System.Windows.Input.ApplicationCommands.Paste, (object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) =>
        {
            _viewModel.TextBox_OnPaste(cell, cellDataType);
        }, (object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args) =>
        {
            _viewModel.TextBox_CanPaste(cellDataType, args);
        }, true);
        SetTextBoxCellFontFormatProperties(cell, textBox);
        textBox.InputBindings.AddRange(new global::System.Windows.Input.KeyBinding[2]
        {
            new global::System.Windows.Input.KeyBinding(global::Quire.Controls.EquationCommands.InsertColumn, global::Quire.Controls.EquationCommands.GetCommandFirstKeyGesture(global::Quire.Controls.EquationCommands.InsertColumn)),
            new global::System.Windows.Input.KeyBinding(global::Quire.Controls.EquationCommands.DeleteColumn, global::Quire.Controls.EquationCommands.GetCommandFirstKeyGesture(global::Quire.Controls.EquationCommands.DeleteColumn))
        });
        return textBox;
    }
    public event global::System.Action<bool> RequestCloseEditingMode;
        private void FinishEditingAndFireRequestToCloseEditMode(bool shouldKeepFocus)
        {
            _viewModel.ClearSelection();
            _viewModel.FinishEditing();
            RequestCloseEditingMode?.Invoke(shouldKeepFocus);
        }
    private void EditModeLostFocus(object sender, RoutedEventArgs e)
    {
        DebugTools.DevAssert(!e.Handled, null);
        if (IsKeyboardFocusWithin)
        {
            if (this == e.Source)
            {
                _viewModel.ClearSelection();
                return;
            }
        }
        else
        {
            FinishEditingAndFireRequestToCloseEditMode(false);
        }
    }
    private void AddOrRemoveLostFocusHandler(bool add)
    {
        if (add)
        {
            AddHandler(UIElement.LostFocusEvent, new RoutedEventHandler(EditModeLostFocus), true);
        }
        else
        {
            RemoveHandler(UIElement.LostFocusEvent, new RoutedEventHandler(EditModeLostFocus));
        }
    }
        private void OnCloseEditMode(object sender, RoutedEventArgs e)
        {
            AddOrRemoveLostFocusHandler(add: false);
            try
            {
                FinishEditingAndFireRequestToCloseEditMode(shouldKeepFocus: true);
            }
            finally
            {
                AddOrRemoveLostFocusHandler(add: true);
            }
            e.Handled = true;
        }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key == Key.Escape)
        {
            OnCloseEditMode(null, e);
        }

        if (IsArrowKeyWhileCellsAreSelected(e.Key))
        {
            OnArrowKeyPressWhileThereAreSelectedCellsActivateFirstCellSelected(e);
        }
    }
        private bool IsArrowKeyWhileCellsAreSelected(Key key)
        {
            if (_viewModel.AreThereSelectedCells)
            {
                if ((int)key != 23 && (int)key != 25 && (int)key != 24)
                {
                    return (int)key == 26;
                }
                return true;
            }
            return false;
        }
        private void OnArrowKeyPressWhileThereAreSelectedCellsActivateFirstCellSelected(RoutedEventArgs e)
        {
            if (DebugTools.DevAssert(IsKeyboardFocused && _viewModel.AreThereSelectedCells, null).Failed)
            {
                return;
            }
            UIElement childAt = GetChildAt(SelectedCells.Item1);
            if (DebugTools.AssertNotNull(childAt, null).Passed)
            {
                _viewModel.ClearSelection();
                childAt.Focus();
                e.Handled = true;
            }
        }
    private void CanTabNavigate(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = IsKeyboardFocusWithin && !IsKeyboardFocused;
    }
    private void ForwardTabNavigate(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        MoveFocusedElement(FocusNavigationDirection.Next, GetCellDataFromTextBox(e.Source, out _));
        e.Handled = true;
    }
    private void BackwardTabNavigate(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        MoveFocusedElement(FocusNavigationDirection.Previous, GetCellDataFromTextBox(e.Source, out _));
        e.Handled = true;
    }
    private void OnPreviewMoveUpByLine(object sender, ExecutedRoutedEventArgs e)
    {
        if (IsArrowKeyWhileCellsAreSelected(Key.Up))
        {
            OnArrowKeyPressWhileThereAreSelectedCellsActivateFirstCellSelected(e);
            return;
        }

        MoveFocusedElement(FocusNavigationDirection.Up, GetCellDataFromTextBox(e.Source, out _));
        e.Handled = true;
    }
        private void OnPreviewMoveDownByLine(object sender, ExecutedRoutedEventArgs e)
        {
            if (IsArrowKeyWhileCellsAreSelected((Key)26))
            {
                OnArrowKeyPressWhileThereAreSelectedCellsActivateFirstCellSelected(e);
                return;
            }
            MoveFocusedElement((FocusNavigationDirection)7, GetCellDataFromTextBox(e.Source, out var _));
            e.Handled = true;
        }
        private void OnPreviewMoveLeftByCharacter(object sender, ExecutedRoutedEventArgs e)
        {
            if (IsArrowKeyWhileCellsAreSelected((Key)23))
            {
                OnArrowKeyPressWhileThereAreSelectedCellsActivateFirstCellSelected(e);
                return;
            }
            IReadonlyCellData cellDataFromTextBox = GetCellDataFromTextBox(e.Source, out var textBox);
            if (DebugTools.AssertNotNull(textBox, null).Passed && textBox.CaretIndex == 0)
            {
                MoveFocusedElement((FocusNavigationDirection)1, cellDataFromTextBox);
                e.Handled = true;
            }
        }
        private void OnPreviewMoveRightByCharacter(object sender, ExecutedRoutedEventArgs e)
        {
            if (IsArrowKeyWhileCellsAreSelected((Key)25))
            {
                OnArrowKeyPressWhileThereAreSelectedCellsActivateFirstCellSelected(e);
                return;
            }
            IReadonlyCellData cellDataFromTextBox = GetCellDataFromTextBox(e.Source, out var textBox);
            if (DebugTools.AssertNotNull(textBox, null).Passed && textBox.CaretIndex == textBox.Text.Length)
            {
                MoveFocusedElement((FocusNavigationDirection)0, cellDataFromTextBox);
                e.Handled = true;
            }
        }
    private void MoveFocusFromElementAfterRowColumnWereInserted(global::System.Windows.Input.FocusNavigationDirection direction, global::Quire.EquationEditor.View.IReadonlyCellData cellData)
    {
        if (global::Quire.DebugTools.DevAssert(!IsMeasureValid, null).Failed)
        {
            InvalidateMeasure();
        }
        LayoutUpdated += MoveFocusInDirection;
        void MoveFocusInDirection(object sender, global::System.EventArgs args)
        {
            MoveFocusedElement(direction, cellData);
            LayoutUpdated -= MoveFocusInDirection;
        }
    }
        private void MoveFocusedElement(FocusNavigationDirection direction, IReadonlyCellData cellData)
        {
            if (DebugTools.AssertNotNull(cellData, null).Failed)
            {
                return;
            }
            // Unsigned range test: the original compares the direction as uint (ble.un, then sub and bgt.un).
            if ((uint)direction <= 1u || (uint)direction - 6u <= 1u)
            {
                DebugTools.DevAssert(GetChildElemAtRowColumn(cellData.Row, cellData.Column)?.MoveFocus(new TraversalRequest(direction)) ?? false, null);
            }
            else
            {
                DebugTools.FailAssertion(direction.ToString());
            }
        }
    public System.Tuple<int, int> SelectedCells => _viewModel.SelectedCells;
        private void UpdateAdornerLocationToSelectedCells()
        {
            if (SelectedCells == null)
            {
                if (_overtypeAdorner != null)
                {
                    AdornerLayer.GetAdornerLayer(this)?.Remove(_overtypeAdorner);
                    _overtypeAdorner = null;
                }
                return;
            }
            var (num3, num4) = SelectedCells;
            RowColumnHelper rowColumnHelper = new RowColumnHelper(Columns);
            double num5 = Math.Max(_layoutManager.GetMaxRightFromColumn(rowColumnHelper.ColIndexFromCellIndex(num3), num3, num4), _layoutManager.GetMaxRightFromColumn(rowColumnHelper.ColIndexFromCellIndex(num4), num3, num4));
            double num6 = Math.Min(_layoutManager.GetMinLeftFromColumn(rowColumnHelper.ColIndexFromCellIndex(num3), num3, num4), _layoutManager.GetMinLeftFromColumn(rowColumnHelper.ColIndexFromCellIndex(num4), num3, num4));
            double num7 = Math.Max(_layoutManager.GetMaxBottomFromRow(rowColumnHelper.RowIndexFromCellIndex(num3), num3, num4), _layoutManager.GetMaxBottomFromRow(rowColumnHelper.RowIndexFromCellIndex(num4), num3, num4));
            double num8 = Math.Min(_layoutManager.GetMinTopFromRow(rowColumnHelper.RowIndexFromCellIndex(num3), num3, num4), _layoutManager.GetMinTopFromRow(rowColumnHelper.RowIndexFromCellIndex(num4), num3, num4));
            EnsureOvertypeAdornerAndFocus().UpdateAdornerLocation(new Point(num6, num8), new Point(num5, num7));
            DebugTools.AssertNotNull(SelectedCells, null);
        }
        private OvertypeAdorner EnsureOvertypeAdornerAndFocus()
        {
            if (_overtypeAdorner == null)
            {
                AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(this);
                if (adornerLayer != null)
                {
                    _overtypeAdorner = new OvertypeAdorner(this);
                    adornerLayer.Add(_overtypeAdorner);
                }
                else
                {
                    DebugTools.FailAssertion(null, Array.Empty<object>());
                }
            }
            Focus();
            return _overtypeAdorner;
        }
        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            base.OnMouseDown(e);
            if (IsKeyboardFocused)
            {
                GetChildAt(_layoutManager.CellIndexFromPoint(e.GetPosition(this)))?.Focus();
            }
            DebugTools.DevAssert(e.Source is IEditableComboBoxVisualTable, null);
            e.Handled = true;
        }
        protected override void OnPreviewMouseDown(MouseButtonEventArgs e)
        {
            base.OnPreviewMouseDown(e);
            if (e.ChangedButton == MouseButton.Left)
            {
                _mouseDownPoint = e.GetPosition(this);
                _lastPositionCellSelectionWasCreated = null;
                _viewModel.ClearSelection();
            }
        }
    protected override void OnPreviewMouseUp(MouseButtonEventArgs e)
    {
        base.OnPreviewMouseUp(e);
        if (e.ChangedButton == MouseButton.Left)
        {
            _mouseDownPoint = null;
            _lastPositionCellSelectionWasCreated = null;
        }
    }
        protected override void OnPreviewMouseMove(MouseEventArgs e)
        {
            base.OnPreviewMouseMove(e);
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                Point position = e.GetPosition(this);
                if (!_mouseDownPoint.HasValue)
                {
                    _mouseDownPoint = position;
                }
                Point? anchor = _viewModel.AreThereSelectedCells && DebugTools.AssertNotNull(_lastPositionCellSelectionWasCreated, null).Passed ? _lastPositionCellSelectionWasCreated : _mouseDownPoint;
                GetStartEndCellIndices(position, out var mouseDownCellIndex, out var currentCellIndex);
                if (!(Mouse.Captured == null || Mouse.Captured == this || mouseDownCellIndex != currentCellIndex || _viewModel.AreThereSelectedCells))
                {
                    return;
                }
                if (WpfUtils.DistancePointToPoint(anchor.Value, position).IsLessThan(4.0))
                {
                    return;
                }
                _viewModel.CreateSelection(mouseDownCellIndex, currentCellIndex);
                _lastPositionCellSelectionWasCreated = position;
            }
        }
    private void GetStartEndCellIndices(Point currentCellIndexPoint, out int mouseDownCellIndex, out int currentCellIndex)
    {
        mouseDownCellIndex = _layoutManager.CellIndexFromPoint(_mouseDownPoint.GetValueOrDefault(currentCellIndexPoint));
        currentCellIndex = _layoutManager.CellIndexFromPoint(currentCellIndexPoint);
    }
        private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if ((bool)e.NewValue && _viewModel.PlaceHolderBoxSize == default(Size))
            {
                _viewModel.UpdatePlaceHolderBoxSize(VisualTreeHelper.GetDpi(this));
            }
        }
    protected override void OnDpiChanged(System.Windows.DpiScale oldDpi, System.Windows.DpiScale newDpi)
    {
        base.OnDpiChanged(oldDpi, newDpi);
        _viewModel.UpdatePlaceHolderBoxSize(newDpi);
    }
        public static IReadonlyCellData GetCellDataFromTextBox(object element, out TextBox textBox)
        {
            textBox = element as TextBox;
            if (!(textBox?.DataContext is IReadonlyCellData result))
            {
                return null;
            }
            return result;
        }
    private static bool IsTextBoxDataContextIsCellData(object element, out Quire.EquationEditor.View.IReadonlyCellData cellData, out System.Windows.Controls.TextBox textBox)
    {
        cellData = GetCellDataFromTextBox(element, out textBox);
        return cellData != null;
    }
    private int GetRowFromTextBoxIndex(int idx)
    {
        return MatrixHelper.RowOf(idx, Columns);
    }
    private int GetColumnFromTextBoxIndex(int idx)
    {
        return MatrixHelper.ColumnOf(idx, Columns);
    }
    private Quire.EquationEditor.View.IReadonlyCellData GetCellDataAtRowColumnFromVisualTableChildren(int row, int column)
    {
        return GetCellDataFromTextBox(GetChildElemAtRowColumn(row, column), out _);
    }
    private System.Windows.UIElement GetChildAt(int index)
    {
        if (!DebugTools.DevAssert(0 <= index && index < Children.Count, null).Passed)
        {
            return null;
        }

        return Children[index];
    }
    private System.Windows.UIElement GetChildElemAtRowColumn(int row, int column)
    {
        return GetChildAt(MatrixHelper.IndexOf(row, column, Columns));
    }
        private bool IsVisualDataEqualsViewModelTableData()
        {
            if (Rows != _viewModel.Rows || Columns != _viewModel.Columns)
            {
                return false;
            }
            if (Children.Count != Rows * Columns)
            {
                return false;
            }
            int num = 0;
            foreach (ICellData allCell in _viewModel.AllCells)
            {
                if (!IsTextBoxDataContextIsCellData(Children[num], out var cellData, out var _) || allCell != cellData)
                {
                    return false;
                }
                num++;
            }
            return true;
        }
        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorBlocked("re-checked with three shapes: the natural generated form has the wrong guard branch and omits DebuggerNonUserCode/GeneratedCode metadata; adding the metadata and early-return guard matches the body, but the Quire component URI literal differs from Mathcad's Ptc URI; RelativeOrAbsolute changes UriKind from the target Relative value. The Ptc literal cannot load Quire's BAML resource, so the runtime-correct Quire URI remains a literal IL mismatch.")]
        public void InitializeComponent() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

        void IComponentConnector.Connect(int connectionId, object target)
        {
            _contentLoaded = true;
        }
    public const double MinMouseMovementDistanceToCreateCellsSelection = 4d;

}

using Quire.Controls.InputControls;
using Quire.EquationEditor.Tree;
using System.Windows.Controls;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.EquationEditor;
using Quire.EquationEditor.View;
using Quire.Wpf;
using Quire.Core;
namespace Quire.Controls.Internal;

internal partial class VisualComboBoxControlNode
{

    private static readonly Type TypeOfThis = typeof(VisualComboBoxControlNode);

    public static readonly RoutedEvent RequestNavigateOutOfInputControlNodeEvent = EventManager.RegisterRoutedEvent("RequestNavigateOutOfInputControlNode", RoutingStrategy.Bubble, typeof(RequestNavigateOutOfInputControlNodeHandler), TypeOfThis);

    public static readonly RoutedEvent RequestActivateEquationForComboBoxNodeEvent = EventManager.RegisterRoutedEvent("RequestActivateEquationForComboBoxNode", RoutingStrategy.Bubble, typeof(RoutedEventHandler), TypeOfThis);

    private Quire.Controls.InputControls.ComboBoxControl ComboBoxControl => (ComboBoxControl)_inputControl;

    internal VisualComboBoxControlNode()
        : base("ComboBoxControl", null)
    {
        _dataAdapter = ComboBoxControl.ViewModel.CreateDataAdapter();
        ComboBoxControl.DropDownClosed += (sender, args) =>
        {
            RequestRestoreInsertionPointOrActivateEquation();
        };
        ComboBoxControl.ViewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    protected IComboBoxInputControlDataAdapter _dataAdapter;

    private bool _updateNeeded;

    private DelayedAction _delayedAction;

    public void SetSelectedIndex(int index)
    {
        if (!ComboBoxControl.IsEnabled)
        {
            return;
        }

        ComboBoxControl.SetSelectedIndex(index);
    }

    public bool IsDropDownOpen
    {
        get => ComboBoxControl.IsDropDownOpen;
        set => ComboBoxControl.IsDropDownOpen = value;
    }

    public Quire.EquationEditor.Tree.IComboBoxControlNodeInfo ComboBoxControlInfo => NodeInfo as IComboBoxControlNodeInfo;

    public string GetSelectedDisplayedText => ComboBoxControl.SelectedItemValue;

    public bool IsEditModeActive => ComboBoxControl.IsEditModeActive;

    public Quire.EquationEditor.View.IEditableComboBoxVisualTable EditableComboBoxTable => ComboBoxControl.EditableComboBoxVisualTable;

    protected override void OnContextMenuClosing(System.Windows.Controls.ContextMenuEventArgs e)
    {
        base.OnContextMenuClosing(e);
        if (!IsDropDownOpen)
        {
            RequestRestoreInsertionPointOrActivateEquation();
        }
    }

    protected override void HandleMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.OriginalSource != _border && DebugTools.DevAssert(e.Handled, null).Failed)
        {
            e.Handled = true;
        }
    }

    bool ICanBlockFocus.IsAdornerFocused => IsEditModeActive;

    public override INodeInfo NodeInfo
    {
        get => base.NodeInfo;
        set
        {
            DebugTools.DevAssert(value is INodeInfoNotifyModel, null);
            base.NodeInfo = value;
            if (value is IComboBoxControlNodeInfo comboBoxControlNodeInfo)
            {
                ComboBoxControl.ViewModel.LoadFrom(comboBoxControlNodeInfo.Value);
            }
            else
            {
                DebugTools.FailAssertion(value?.GetType().Name);
            }
        }
    }

    public ComboBoxInputControlData ComboBoxData => (ComboBoxInputControlData)ComboBoxControlInfo?.Value.Clone();

    protected override void HandleGotFocusOrLostFocus(object sender, RoutedEventArgs e)
    {
        DebugTools.DevAssert(!e.Handled, null);
        e.Handled = true;
    }

    protected override void HandleOpenEditingMode(object sender, ExecutedRoutedEventArgs routedEventArgs)
    {
        RaiseEvent(new RoutedEventArgs(RequestActivateEquationForComboBoxNodeEvent, this));
        var cellsFontFormats = new EditableComboBoxTableCellsFontFormats(MathFormat, GetUnitLabelFormatValues(this));
        ComboBoxControl.OpenEditingMode(cellsFontFormats, CreateOperatorExtendedFont(MathFormat));
        routedEventArgs.Handled = true;
    }

    protected void OnViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case "DataItems":
            case "SelectedRowIndex":
                if (ComboBoxControl.ViewModel.RefreshInProgress)
                {
                    _updateNeeded = true;
                }
                else
                {
                    OnControlLostKeyboardFocusOrDataChanged();
                }

                break;
            case "RefreshInProgress":
                if (ComboBoxControl.ViewModel.RefreshInProgress)
                {
                    DebugTools.DevAssert(!_updateNeeded, null);
                }
                else if (_updateNeeded)
                {
                    OnControlLostKeyboardFocusOrDataChanged();
                }

                _updateNeeded = false;
                break;
        }
    }

    private void RequestRestoreInsertionPointOrActivateEquation()
    {
        var e2 = new RequestRestoreInsertionPointEventArgs(this);
        ComboBoxControlInfo.DelegateRequestRestoreInsertionPoint(e2);
        if (IsKeyboardFocusWithin && DebugTools.DevAssert(e2.RequestHandled, null).Failed)
        {
            RaiseEvent(new RoutedEventArgs(RequestActivateEquationForComboBoxNodeEvent, this));
        }
    }

    protected override void OnControlLostKeyboardFocusOrDataChanged()
    {
        if (NodeInfo is IComboBoxControlNodeInfo comboBoxControlNodeInfo)
        {
            var comboBoxInputControlData = new ComboBoxInputControlData(_dataAdapter);
            if (DebugTools.DevAssert(comboBoxInputControlData.IsValid(), null).Passed && !comboBoxControlNodeInfo.Value.IsEquivalentTo(comboBoxInputControlData))
            {
                comboBoxControlNodeInfo.Value = comboBoxInputControlData;
                RequestRestoreInsertionPointOrActivateEquation();
                EquationCommands.Commit.Execute(new EquationCommands.CommitCommandParameter(isAsynchronous: true), this);
            }
        }
        else
        {
            DebugTools.FailAssertion(NodeInfo?.GetType().Name);
        }
    }

    public override bool NavigateInto(Direction direction)
    {
        var result = true;
        switch (direction)
        {
            case Direction.Left:
            case Direction.Right:
                if (ComboBoxControl.IsVisible)
                {
                    ComboBoxControl.Focus();
                }
                else if (_delayedAction == DelayedAction.None)
                {
                    _delayedAction = DelayedAction.Focus;
                    ComboBoxControl.IsVisibleChanged += OnIsVisibleChanged;
                }
                else
                {
                    DebugTools.FailAssertion($"{_delayedAction}");
                }

                break;
            default:
                result = false;
                break;
            case Direction.Indeterminate:
                break;
        }

        return result;
    }

    private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
    {
        if (DebugTools.DevAssert(ComboBoxControl.IsVisible, null).Passed && DebugTools.DevAssert(_delayedAction != DelayedAction.None, null).Passed)
        {
            var delayedAction = _delayedAction;
            _delayedAction = DelayedAction.None;
            ComboBoxControl.Focus();
            if (delayedAction == DelayedAction.FocusAndEdit)
            {
                EditableComboBoxCommands.OpenEditingMode.Execute(null, this);
            }
        }

        ComboBoxControl.IsVisibleChanged -= OnIsVisibleChanged;
    }

    public void OpenEditingOnComboBoxIsVisible()
    {
        if (ComboBoxControl.IsVisible)
        {
            EditableComboBoxCommands.OpenEditingMode.Execute(null, this);
        }
        else if (DebugTools.DevAssert(_delayedAction == DelayedAction.Focus, null).Passed)
        {
            _delayedAction = DelayedAction.FocusAndEdit;
        }
        else
        {
            DebugTools.FailAssertion(null, Array.Empty<object>());
        }
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        if ((e.KeyboardDevice.Modifiers & (ModifierKeys)1) == (ModifierKeys)1)
        {
            return;
        }
        if (ComboBoxControl.IsDropDownOpen)
        {
            return;
        }

        RoutedUICommand command = null;
        Key key = e.Key;
        // This enum switch lets Roslyn emit Mathcad's normalized key jump table.
        switch (key)
        {
            case (Key)21:
                command = EquationCommands.NavigateToEquationEnd;
                break;
            case (Key)25:
                command = EquationCommands.NavigateRight;
                break;
            case (Key)22:
                command = EquationCommands.NavigateToEquationStart;
                break;
            case (Key)23:
                command = EquationCommands.NavigateLeft;
                break;
        }
        if (command != null)
        {
            RaiseEvent(new CustomRoutedEventArgs<RoutedUICommand>(RequestNavigateOutOfInputControlNodeEvent, command));
            e.Handled = true;
        }
        else
        {
            base.OnPreviewKeyDown(e);
        }
    }

    internal override HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        var point = TransformToDescendant(ComboBoxControl).Transform(hitPoint);
        var caretSideHit = Direction.Indeterminate;
        if (point.X.IsLessThan(0.0))
        {
            caretSideHit = Direction.Left;
        }
        else
        {
            var x = point.X;
            var renderSize = ComboBoxControl.RenderSize;
            if (x.IsGreaterThan(renderSize.Width))
            {
                caretSideHit = Direction.Right;
            }
        }

        return new VisualMathNodeHitTestResult(this, caretSideHit, Direction.Indeterminate, hitPoint);
    }

    private static ExtendedFont CreateOperatorExtendedFont(IMathFormat mathFormat)
    {
        var mathFormatValues = new MathFormatValues();
        mathFormatValues.SetPropertiesFrom(mathFormat);
        SetOperatorFontProperties(mathFormatValues);
        return FontManager.GetFont(mathFormatValues);
    }

    private static IMathFormat GetUnitLabelFormatValues(DependencyObject element)
    {
        var mathFormatValues = new MathFormatValues();
        if (element.GetValue(AttachedProperties.LabeledIdFormatProperty) is IDictionary<IdLabels, ExtendedFont> dictionary && dictionary.TryGetValue(IdLabels.Unit, out var value))
        {
            mathFormatValues.IsBold = value.FontWeight == FontWeights.Bold;
            mathFormatValues.IsItalic = value.FontStyle == FontStyles.Italic;
            mathFormatValues.IsUnderline = value.TextDecorations.SequenceEqual(TextDecorations.Underline);
            mathFormatValues.FontColor = (value.Foreground as SolidColorBrush)?.Color;
        }
        else
        {
            DebugTools.FailAssertion(null, Array.Empty<object>());
        }

        return mathFormatValues;
    }
}

using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.Controls.InputControls;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.View;
using Quire.Wpf;

namespace Quire.Controls.Internal;

internal partial class VisualInputControlNode
{
    protected virtual void HandleMouseDown(object sender, MouseButtonEventArgs e)
    {
        e.Handled = true;
    }

    protected virtual void HandleOpenEditingMode(object sender, ExecutedRoutedEventArgs routedEventArgs)
    {
        Window window = VisualInputControlFactory.CreateInputControlEditor(((IInputControlNodeInfo)NodeInfo).InputControlType, ((IInputControl)_inputControl).ViewModel);
        Window mainWindow = Application.Current.MainWindow;
        if (mainWindow != null)
        {
            window.Owner = mainWindow;
            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }
        _ = window.ShowDialog() == true;
    }

    protected virtual void HandleGotFocusOrLostFocus(object sender, RoutedEventArgs e)
    {
        e.Handled = true;
    }

    public VisualInputControlNode(string mathNodeName, INodeInfo nodeInfo)
    {
        _inputControl = VisualInputControlFactory.CreateVisualInputControl(mathNodeName, nodeInfo);
        Brush brush = WpfUtils.ChangeBrushColor(null, MathcadSettings.Instance.ComboBoxColor);
        brush.Freeze();
        _inputControl.Background = brush;
        _border = new Border
        {
            BorderThickness = new Thickness(BORDER_THICKNESS, 0.0, BORDER_THICKNESS, 0.0),
            BorderBrush = Brushes.Transparent
        };
        Children.Add(_border);
        _border.Child = _inputControl;
        _inputControl.LostKeyboardFocus += (sender, args) => OnControlLostKeyboardFocusOrDataChanged();
        AddHandler(UIElement.MouseDownEvent, new MouseButtonEventHandler(HandleMouseDown), handledEventsToo: true);
        AddHandler(UIElement.GotFocusEvent, new RoutedEventHandler(HandleGotFocusOrLostFocus), handledEventsToo: true);
        AddHandler(UIElement.LostFocusEvent, new RoutedEventHandler(HandleGotFocusOrLostFocus), handledEventsToo: true);
        CommandBindings.Add(new CommandBinding(EditableComboBoxCommands.OpenEditingMode, HandleOpenEditingMode));
        CommandBindings.Add(new CommandBinding(InputScriptingControlCommands.OpenEditingMode, HandleOpenEditingMode));
    }

    public bool IsEditorFrameVisible { get; internal set; }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked three shapes: the natural body swaps the DpiScale and Rect locals; an explicit DpiScale assignment adds a duplicate DpiScale temp and raises maxstack to 9; an `is var` DpiScale plus assignment expression puts DpiScale in slot 0 and Rect in slot 1 but Roslyn adds a second Rect temp and dup. Mathcad uses exactly two locals and no dup.")]
    protected override Size MeasureStaticLayout(Size availableSize) => base.MeasureStaticLayout(availableSize);

    protected override Size ArrangeStaticLayout(Size finalSize)
    {
        _border.Arrange(new Rect(new Point(0.0, 0.0), finalSize));
        return finalSize;
    }

    public override double TextBaselineY => _baseline;

    public override double EffectiveBaselineY => _baseline;

    public override double EffectiveScriptBaselineY => _exponentBaseline;

    internal override HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        Direction caretSideHit = Direction.Left;
        return new VisualMathNodeHitTestResult(this, caretSideHit, Direction.Indeterminate, hitPoint);
    }

    public virtual bool BlockFocus => true;

    public bool IsAdornerFocused { get; }

    public virtual bool NavigateInto(Direction direction)
    {
        bool result = true;
        switch (direction)
        {
            case Direction.Left:
            case Direction.Right:
                if (_inputControl.Visibility == Visibility.Visible)
                {
                    _inputControl.Focus();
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

    public Control InputControl => _inputControl;

    public IDataExchangeModel DataExchangeModel { get; private set; }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
    }

    protected virtual void OnControlLostKeyboardFocusOrDataChanged()
    {
        if (NodeInfo is IInputControlNodeInfo)
        {
            EquationCommands.Commit.Execute(new EquationCommands.CommitCommandParameter(isAsynchronous: true), this);
        }
        else
        {
            DebugTools.FailAssertion(NodeInfo?.GetType().Name);
        }
    }

    public IVisualMathNode[] MathChildren { get; }

    protected readonly Border _border;

    private readonly double BORDER_THICKNESS = 1.0;

    protected readonly Control _inputControl;

    private FormattedText _formattedText;

    private double _baseline;

    private double _exponentBaseline;

}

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
    protected readonly Border _border;

    private readonly double BORDER_THICKNESS = 1.0;

    protected readonly Control _inputControl;

    private FormattedText _formattedText;

    private double _baseline;

    private double _exponentBaseline;

    public bool IsEditorFrameVisible { get; internal set; }

    public override double TextBaselineY => _baseline;

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("the original lambda in the constructor is <.ctor>b__3_0; the Quire closure ordinal does not line up with member order (ordinal 12 against 3)")]
    public VisualInputControlNode(string mathNodeName, INodeInfo nodeInfo) { }

    public override double EffectiveBaselineY => _baseline;

    public override double EffectiveScriptBaselineY => _exponentBaseline;

    public virtual bool BlockFocus => true;

    public bool IsAdornerFocused { get; }

    public Control InputControl => _inputControl;

    public IDataExchangeModel DataExchangeModel { get; private set; }

    public IVisualMathNode[] MathChildren { get; }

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

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("the original keeps the DpiScale temporary and the ink-box local in slots 0 and 1 swapped against Roslyn's allocation (stloc.1 vs stloc.0 at the ink box)")]
    protected override Size MeasureStaticLayout(Size availableSize) => base.MeasureStaticLayout(availableSize);

    protected override Size ArrangeStaticLayout(Size finalSize)
    {
        _border.Arrange(new Rect(new Point(0.0, 0.0), finalSize));
        return finalSize;
    }

    internal override HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        Direction caretSideHit = Direction.Left;
        return new VisualMathNodeHitTestResult(this, caretSideHit, Direction.Indeterminate, hitPoint);
    }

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
}

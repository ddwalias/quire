using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.Undo;
using Quire.EquationEditor;
using Quire.EquationEditor.View;
using System.Linq;
using Quire.Wpf;
using Quire.Controls.InputControls;
using Quire.Matrices;
using Quire.DevComponents.WpfRibbon;

namespace Quire.Controls.Internal;

internal partial class VisualMathRegionNode
{
    [System.Diagnostics.Conditional("EQUATION_WRAPPING_DEBUG")]
    private void Register_EQUATION_WRAPPING_DEBUG_Handlers()
    {
    }

    public Visibility LhsOfDefinitionVisibility
    {
        get => _lhsOfDefinitionVisibility;
        set
        {
            _lhsOfDefinitionVisibility = value;
            if (TryFindDefinitionAndUpdateIsLhsVisible())
            {
                InvalidateVisual();
            }
        }
    }

    public bool SymbolicEvalKeywordsVisibilityState
    {
        get => _isSymbolicEvalKeywordsShown;
        set => _isSymbolicEvalKeywordsShown = value;
    }

    private bool TryFindDefinitionAndUpdateIsLhsVisible()
    {
        VisualDefinitionNode definitionNode = GetDefinitionNode();
        if (definitionNode == null)
        {
            return false;
        }
        definitionNode.UpdateVisibility(_lhsOfDefinitionVisibility);
        return true;
    }

    private static void HandleProhibitMouseClickPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        System.Windows.Controls.UIElementCollection children = ((VisualMathRegionNode)d).Children;
        DebugTools.DevAssert(children.Count < 2);
        bool isHitTestVisible = !Equals(e.NewValue, true);
        for (int i = 0; i < children.Count; i++)
        {
            children[i].IsHitTestVisible = isHitTestVisible;
        }
    }

    private static void OnRootNodePropertyChanged(System.Windows.DependencyObject d, System.Windows.DependencyPropertyChangedEventArgs e)
    {
        ((VisualMathRegionNode)d).OnRootNodeChanged(e);
    }

    private Thickness RootPadding => (Thickness)GetValue(RootPaddingProperty);

    internal VisualMathRegionNode() : this(new GestureManager(), EngineErrorMessages.GetDisplayMessage) { }

    internal VisualMathRegionNode(GestureManager gestureManager, DelegateFunction1<string, EngineError> getErrorDisplayTextDelegate)
    {
        Quire.TextElementPropertiesBlocker.FixatePropertiesValues(this);
        Quire.Controls.Core.ImeHandler.SetIsInputMethodSuspended(this);
        _defaultGestureManager = gestureManager ?? new GestureManager();
        GestureBinder.Bind(this, _defaultGestureManager);
        _activeGestureManager = _defaultGestureManager;
        _emptyGestureManager = new GestureManager();
        _limitSideGestureManager = new GestureManager();
        GestureBinder.LimitSideNodeGestureBind(this, _limitSideGestureManager);
        SetupCommands();
        Focusable = true;
        FocusVisualStyle = null;
        _visualFactory = new VisualFactory(this);
        GetErrorDisplayText = getErrorDisplayTextDelegate;
        Loaded += FireLoaded;
        AddHandler(MouseDownEvent, new MouseButtonEventHandler(HandleMouseDown), true);
        AddHandler(GotFocusEvent, new RoutedEventHandler(HandleGotFocus), true);
        AddHandler(LostFocusEvent, new RoutedEventHandler(HandleLostFocus), true);
        AddHandler(ComboBoxControl.ComboBoxEditingModeLostFocusEvent, new RoutedEventHandler(HandleLostFocus));
        AddHandler(ScriptableInputControl.ScriptableEditingModeLostFocusEvent, new RoutedEventHandler(HandleLostFocus));
        AddHandler(CommonRoutedEvents.RequestRestoreInsertionPointEvent, new RoutedEventHandler(HandleRequestRestoreInsertionPoint));
    }

    public event Quire.Delegate1<char> KeyGesture;

    public event Quire.EquationEditor.View.NodeClickHandler NodeClick;

    public event Quire.EquationEditor.View.NodeDoubleClickHandler NodeDoubleClick;

    public event Quire.Delegate3<Quire.EquationEditor.View.IVisualMathNode, Quire.Direction, Quire.Direction> MouseDragOver;

    public event Quire.Delegate0 Activated;

    public event Quire.Delegate0 Deactivated;

    public event Quire.Delegate0 MoveLeft;

    public event Quire.Delegate0 MoveRight;

    public event Quire.Delegate0 MoveUp;

    public event Quire.Delegate0 MoveDown;

    public event Quire.Delegate0 MoveLeftByTerm;

    public event Quire.Delegate0 MoveRightByTerm;

    public event Quire.Delegate0 MoveToRegionStart;

    public event Quire.Delegate0 MoveToRegionEnd;

    public event Quire.Delegate0 Pi;

    public event Quire.Delegate0 ScopeLeft;

    public event Quire.Delegate0 ScopeRight;

    public event Quire.Delegate0 FullyExpandScope;

    public event Quire.Delegate0 FullyContractScope;

    public event Quire.Delegate0 ExpandScope;

    public event Quire.Delegate0 ContractScope;

    public event Quire.Delegate0 DeleteLeft;

    public event Quire.Delegate0 DeleteRight;

    public event Quire.Delegate0 MoveToStart;

    public event Quire.Delegate0 MoveToEnd;

    public event Quire.Delegate0 MoveToOpposite;

    public event Quire.Delegate0 Greek;

    public event System.Action ToggleSubscript;

    public event Quire.Delegate0 ExitGroupLeft;

    public event Quire.Delegate0 ExitGroupRight;

    public event Quire.Delegate0 ConvertToOperator;

    public event Quire.Delegate0 InsertEvaluation;

    public event System.Action InsertSymbolicEvaluation;

    public event Quire.DelegateRef1<bool> OnCanTraverseForward;

    public event Quire.DelegateRef1<bool> OnCanTraverseBackward;

    public event Quire.DelegateRef1<bool> OnTraverseForward;

    public event Quire.DelegateRef1<bool> OnTraverseBackward;

    public event Quire.Delegate0 Copy;

    public event Quire.DelegateRef1<bool> CanCopy;

    public event Quire.DelegateRef1<bool> CanPaste;

    public event Quire.DelegateFunction0<bool> Paste;

    public event Quire.Delegate0 Cut;

    public event Quire.DelegateRef1<bool> CanCut;

    public event Quire.Delegate0 RequestShowRegionHistory;

    public event Quire.Delegate0 RequestChangeToTextBox;

    public event Quire.DelegateRef1<bool> CanShowRegionHistory;

    public event Quire.Delegate1<int> RestoreFromHistory;

    public event Quire.Delegate1<string> InsertOperator;

    public event System.Action SwitchLineBreakOperator;

    public event System.Action WarningDisplayFilterChanged;

    public event Quire.EquationEditor.View.CanExecuteWithToggle CanToggleLineBreakOperator;

    private const string SExpressionComplexIndicator = "@";

    private bool _isLogicalFocusWithinScriptableControl;

    private bool _isSymbolicEvalKeywordsShown = true;

    private Quire.Controls.Internal.GestureManager _activeGestureManager;

    private Quire.Controls.Internal.GestureManager _defaultGestureManager;

    private Quire.Controls.Internal.GestureManager _emptyGestureManager;

    private Quire.Controls.Internal.GestureManager _limitSideGestureManager;

    private Quire.EquationEditor.View.IVisualFactory _visualFactory;

    private Quire.Controls.Core.NodeMessageAdorner _message;

    private Quire.Controls.Internal.RubberBandHighlighter _highlight;

    private Quire.Controls.Internal.HistoryPopup _historyPopup;

    private System.Windows.Point _mouseDownPosition;

    private const double DragHysteresis = 5d;

    private bool _isDragging;

    private string _previouseKeys = string.Empty;

    private Quire.Delegate0 _loadedEvent;

    private readonly Quire.DelegateFunction1<string, Quire.Calculation.Core.EngineError> GetErrorDisplayText;

    private System.Collections.Generic.IDictionary<Quire.Controls.Core.IdLabels, Quire.Controls.Core.ExtendedFont> _previousLabeledIdFormat;

    private System.Collections.Generic.IDictionary<Quire.Controls.Core.IdLabels, int> _previousLabeledIdFormatRevisionNumber;

    public void RefreshView()
    {
        InvalidateMeasure();
        ((DependencyObject)this).GetVisualDescendantsBreadthFirstOfType<UIElement>().Each((UIElement elem) =>
        {
            elem.InvalidateMeasure();
        });
        ((DependencyObject)this).GetVisualDescendantsBreadthFirstOfType<IVisualVariantLineBinaryOperatorNode>().Each((IVisualVariantLineBinaryOperatorNode node) =>
        {
            node.ResetOffsets();
        });
    }

    public void EnsureFocus()
    {
        if (DebugTools.DevAssert(IsLogicalFocusWithin, null).Passed && !IsFocused)
        {
            base.Focus();
        }
    }

    public void CloseEditingMode()
    {
        WpfUtils.ExecuteCommandIfFocusedElementIsDescendantOf(this, EditableComboBoxCommands.CloseEditingMode);
    }

    public void CloseComboBoxDropDown()
    {
        WpfUtils.ExecuteCommandIfFocusedElementIsDescendantOf(this, ComboBoxControl.CloseComboBoxDropDownCommand);
    }

    public event Quire.DelegateFunction1<bool, bool> SetIsReplacingPreviouseOperator;

    public event Quire.Delegate1<bool> SetCurrentOperatorMayBeReplaced;

    public event Quire.Delegate1<string> InsertString;

    public event System.Action<Quire.Controls.Core.InputControlTypes> InsertInputControl;

    public event Quire.DelegateRef1Var1<bool, System.Nullable<Quire.Controls.Core.InputControlTypes>> CanInsertInputControl;

    public event Quire.DelegateRef1<bool> CanInsertFunction;

    public event Quire.DelegateFunction1<bool, Quire.Controls.Core.FindReplaceQuery> CanPerformReplace;

    public event Quire.Delegate1<Quire.Controls.Core.FindReplaceQuery> Replace;

    public event Quire.Delegate1<System.Nullable<Quire.TableSize>> InsertMatrix;

    public event Quire.Delegate3<Quire.EquationEditor.Tree.FormattedString, int, System.Nullable<Quire.Controls.Core.IdLabels>> InsertFunction;

    public event System.Action<Quire.EquationEditor.Tree.FormattedString, int, System.Nullable<Quire.Controls.Core.IdLabels>, string[]> InsertFunctionWithArgs;

    public event Quire.Delegate2<Quire.EquationEditor.Tree.FormattedString, System.Nullable<Quire.Controls.Core.IdLabels>> InsertId;

    public event System.Action<string> InsertKeyword;

    public event System.Action<string> InsertModifier;

    public event System.Func<bool> CanInsertKeyword;

    public event System.Action<Quire.EquationEditor.View.IVisualMathRegionNode, System.Windows.DependencyObject, System.Windows.DependencyObject> VisualParentChanged;

    public event System.Action<Quire.EquationEditor.View.IVisualMatrixNode, int, int> DragIntoMatrixHiddenPart;

    public event Quire.Delegate1<Quire.Direction> InsertRow;

    public event Quire.Delegate1<Quire.Direction> InsertMatrixColumn;

    public event Quire.Delegate0 DeleteRow;

    public event Quire.Delegate0 DeleteMatrixColumn;

    public event Quire.Delegate1<Quire.EquationEditor.Tree.MathNode> DeleteMatrixContents;

    public event Quire.Delegate0 ClearCells;

    public event Quire.DelegateRef1<bool> CanPerformColumnOperations;

    public event Quire.DelegateRef1<bool> CanPerformClearCellsOperation;

    public event Quire.DelegateRef1<bool> CanNavigateToOppositeOfScope;

    public event Quire.Delegate0 SplitLinearNaryLine;

    public event Quire.DelegateRef1<bool> CanPerformLinearNaryOperations;

    public event Quire.DelegateRef1<bool> CanPerformRowOperations;

    public event Quire.Delegate1<string> InsertValue;

    public event Quire.Delegate1<System.Windows.Vector> DropRegion;

    public IMathFormat RootMathFormat => new StaticMathFormat(MathFormat);

    public event Quire.Delegate0 LabeledIdFormatChanged;

    public event System.Action<System.Windows.DependencyPropertyChangedEventArgs> MathFormatChanged;

    event Quire.Delegate0 Quire.EquationEditor.View.IVisualMathRegionNode.Loaded
    {
        add
        {
            _loadedEvent = (Quire.Delegate0)Delegate.Combine(_loadedEvent, value);
        }
        remove
        {
            _loadedEvent = (Quire.Delegate0)Delegate.Remove(_loadedEvent, value);
        }
    }

    public IVisualFactory VisualFactory
    {
        get => _visualFactory;
        set => _visualFactory = value;
    }

    void IVisualMathRegionNode.Focus()
    {
        base.Focus();
    }

    public IVisualMathNode RootNode
    {
        get => (IVisualMathNode)GetValue(RootNodeProperty);
        set => SetValue(RootNodeProperty, value);
    }

    public event System.Action RootNodeChanged;

    public void WriteImageTo(System.IO.Stream stream)
    {
        WpfUtils.DoEvents();
        ImageUtils.SavePngFromElementUsingScreenDpi(this, stream, null);
    }

    public event Quire.Delegate0 Evaluate;

    protected void SetupCommands()
    {
        CommandBindings.Add(new CommandBinding(ApplicationCommands.Copy, FireCopy, FireCanCopy));
        CommandBindings.Add(new CommandBinding(ApplicationCommands.Paste, FirePaste, FireCanPaste));
        CommandBindings.Add(new CommandBinding(ApplicationCommands.Cut, FireCut, FireCanCut));
        CommandBindings.Add(new CommandBinding(EquationCommands.RegionHistory, FireShowRegionHistory, FireCanShowRegionHistory));
    }

    public void OnDragCommitElement(System.Windows.Vector offset)
    {
        if (DropRegion != null)
        {
            DropRegion.Invoke(offset);
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        e.Handled = _activeGestureManager.Execute(e);
        if (!e.Handled && Gestures.Space.Matches(null, e))
        {
            if (CanConvertToTextRegion())
            {
                FireRequestChangeToTextBox();
            }
            else
            {
                AutomateKeypress(' ');
            }
            e.Handled = true;
        }
        if ((int)e.Key != 116 && (int)e.Key != 117 && ((int)e.Key < 34 || (int)e.Key > 69) && ((int)e.Key < 140 || (int)e.Key > 154))
        {
            ClearKeyStrokesCache();
        }
    }

    protected override void OnTextInput(TextCompositionEventArgs e)
    {
        base.OnTextInput(e);
        foreach (char c in e.Text)
        {
            AutomateKeypress(c);
        }
        e.Handled = true;
    }

    public override double EffectiveBaselineY => 0.0;

    public override double EffectiveScriptBaselineY => 0.0;

    protected override Size MeasureStaticLayout(Size availableSize)
    {
        if (Children.Count == 0)
        {
            return new Size(0.0, 0.0);
        }
        var child = (FrameworkElement)Children[0];
        child.Measure(WpfUtils.SizeInfinity);
        Size desiredSize = child.DesiredSize;
        desiredSize.Height += RootPadding.Top + RootPadding.Bottom;
        desiredSize.Width += RootPadding.Left + RootPadding.Right;
        return desiredSize;
    }

    public void MeasureResizableChildNode(Vector offset, bool changeWidth, bool changeHeight, bool resizeInProgress)
    {
        if (resizeInProgress)
        {
            var resizableChild = Children[0] as IVisualResizableScriptableControlNode;
            if (resizableChild != null)
            {
                resizableChild.UpdateOnBorderResize(offset, changeWidth, changeHeight, null);
            }
            var definitionNode = Children[0] as VisualDefinitionNode;
            if (definitionNode != null && definitionNode.Children.Count == 3)
            {
                var lhsChild = definitionNode.Children[2] as IVisualResizableScriptableControlNode;
                if (lhsChild != null)
                {
                    lhsChild.UpdateOnBorderResize(offset, changeWidth, changeHeight, null);
                }
            }
        }
    }

    protected override Size ArrangeStaticLayout(Size finalSize)
    {
        if (Children.Count == 0)
        {
            return new Size(0.0, 0.0);
        }
        var child = (FrameworkElement)Children[0];
        child.Arrange(new Rect(new Point(RootPadding.Left, RootPadding.Top), child.DesiredSize));
        return finalSize;
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        if (LhsOfDefinitionVisibility != Visibility.Visible)
        {
            VisualDefinitionNode definitionNode = GetDefinitionNode();
            if (definitionNode != null && MathFormat.HighlightColor.HasValue)
            {
                VisualMathNode visualMathNode = (VisualMathNode)definitionNode.SecondOperand;
                GeneralTransform generalTransform = visualMathNode.TransformToAncestor(this);
                Rect rect = new Rect(new Point(0.0, 0.0), visualMathNode.RenderSize);
                Rect val = generalTransform.TransformBounds(rect);
                dc.DrawRectangle(new SolidColorBrush(MathFormat.HighlightColor.GetValueOrDefault()), null, val);
                CombinedGeometry combinedGeometry = new CombinedGeometry(GeometryCombineMode.Exclude, new RectangleGeometry(new Rect(new Point(0.0, 0.0), RenderSize)), new RectangleGeometry(val));
                combinedGeometry.Freeze();
                dc.DrawGeometry(Brushes.Transparent, null, combinedGeometry);
                return;
            }
        }
        dc.DrawRectangle(Brushes.Transparent, null, new Rect(RenderSize));
    }

    private Quire.Controls.Internal.VisualDefinitionNode GetDefinitionNode()
    {
        return WpfUtils.GetVisualDescendantsBreadthFirstOfType<VisualDefinitionNode>(this).FirstOrDefault();
    }

    private void HandleMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.Handled && !IsLogicalFocusWithin)
        {
            ICanBlockFocus canBlockFocus = CanBlockFocusUtils.TryFindICanBlockFocusAncestorUntilGivenAncestorIsReached(e, this);
            if (canBlockFocus?.BlockFocus == true)
            {
                return;
            }
        }
        ClearKeyStrokesCache();
        if (AttachedProperties.GetProhibitMouseClick(this) && e.ButtonState == MouseButtonState.Pressed && e.ClickCount == 1)
        {
            return;
        }
        if (Mouse.Captured is FrameworkElement frameworkElement && frameworkElement != this && e.Handled)
        {
            Point position = e.GetPosition(frameworkElement);
            if (!new Rect(frameworkElement.RenderSize).ContainsAccountingForMeasurementError(position))
            {
                return;
            }
        }
        _mouseDownPosition = e.GetPosition(this);
        if (OnInput(_mouseDownPosition, e.ClickCount, !e.Handled))
        {
            e.Handled = true;
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (Mouse.Captured != this || e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }
        Point position = e.GetPosition(this);
        if (!_isDragging)
        {
            if (WpfUtils.DistancePointToPoint(position, _mouseDownPosition) < 5.0)
            {
                return;
            }
            _isDragging = true;
        }
        VisualMathNodeHitTestResult hitTestResult = GetHitTestResult(position);
        if (hitTestResult == null)
        {
            return;
        }
        Direction arg;
        if (position.X < _mouseDownPosition.X)
        {
            arg = Direction.Left;
        }
        else
        {
            arg = Direction.Right;
        }
        e.Handled = true;
        Direction direction = hitTestResult.NodeSideHit;
        if (direction == Direction.Indeterminate)
        {
            direction = hitTestResult.CaretSideHit;
        }
        IVisualMatrixNode visualMatrixNode = ((DependencyObject)hitTestResult.NodeHit).TryFindVisualAncestor<IVisualMatrixNode>();
        if (visualMatrixNode != null)
        {
            int rowShift = 0;
            int columnShift = 0;
            visualMatrixNode.TryDragIntoHiddenPart(hitTestResult.NodeHit, out rowShift, out columnShift);
            if ((rowShift != 0 || columnShift != 0) && DragIntoMatrixHiddenPart != null)
            {
                DragIntoMatrixHiddenPart(visualMatrixNode, rowShift, columnShift);
            }
        }
        if (MouseDragOver != null)
        {
            MouseDragOver(hitTestResult.NodeHit, arg, direction);
        }
    }

    protected override void OnMouseUp(System.Windows.Input.MouseButtonEventArgs e)
    {
        if (Mouse.Captured == this)
        {
            Mouse.Capture(null);
        }
        base.OnMouseUp(e);
    }

    protected override void OnStylusDown(System.Windows.Input.StylusDownEventArgs e)
    {
        e.Handled = OnInput(e.GetPosition(this), e.TapCount, true);
    }

    private bool OnInput(Point position, int count, bool capture = true)
    {
        if (Mouse.Captured == this)
        {
            return true;
        }
        VisualMathNodeHitTestResult hitTestResult = GetHitTestResult(position);
        if (hitTestResult == null)
        {
            return true;
        }
        if (capture)
        {
            Mouse.Capture(this);
        }
        _isDragging = false;
        if (count == 1)
        {
            IVisualComboBoxControlNode visualComboBoxControlNode = hitTestResult.NodeHit as IVisualComboBoxControlNode;
            bool isDropDownOpen = visualComboBoxControlNode?.IsDropDownOpen ?? false;
            FireNodeClick(hitTestResult.NodeHit, hitTestResult.CaretSideHit, hitTestResult.NodeSideHit, hitTestResult.OperatorPartIndexHit, hitTestResult.PointHit);
            if (visualComboBoxControlNode != null)
            {
                visualComboBoxControlNode.IsDropDownOpen = isDropDownOpen;
            }
        }
        else if (count == 2)
        {
            FireNodeDoubleClick(hitTestResult.NodeHit, hitTestResult.CaretSideHit, hitTestResult.NodeSideHit, hitTestResult.OperatorPartIndexHit, hitTestResult.PointHit);
        }
        return true;
    }

    private Quire.Controls.Internal.VisualMathNodeHitTestResult GetHitTestResult(System.Windows.Point position)
    {
        return GetNodeAtPoint(position) as VisualMathNodeHitTestResult;
    }

    protected override void OnGotKeyboardFocus(System.Windows.Input.KeyboardFocusChangedEventArgs e)
    {
        base.OnGotKeyboardFocus(e);
        if (e.NewFocus == this)
        {
            ImeHandler.HandleImeFocus();
        }
    }

    protected override void OnLostKeyboardFocus(System.Windows.Input.KeyboardFocusChangedEventArgs e)
    {
        base.OnLostKeyboardFocus(e);
        ClearKeyStrokesCache();
    }

    public bool IsLogicalFocusWithin { get; set; }

    public bool IsLogicalFocusWithinScriptableControl => _isLogicalFocusWithinScriptableControl;

    public event System.Action<bool> RequestToAllowContextMenu;

    private void HandleRequestRestoreInsertionPoint(object sender, System.Windows.RoutedEventArgs args)
    {
        if (IsLogicalFocusWithin)
        {
            args.Handled = true;
        }
    }

    public void FireRequestRestoreInsertionPoint(Quire.EquationEditor.Tree.RequestRestoreInsertionPointEventArgs requestRestoreInsertionPointEventArgs)
    {
        var routedEventArgs = new RoutedEventArgs(CommonRoutedEvents.RequestRestoreInsertionPointEvent);
        RaiseEvent(routedEventArgs);
        requestRestoreInsertionPointEventArgs.RequestHandled = routedEventArgs.Handled;
    }

    public void SetWarnings(IList<(RedefinitionWarning, IVisualMathNode)> warnings)
    {
        RemoveWarnings();
        if (warnings.IsNullOrEmpty())
        {
            return;
        }
        WarningTuples = new List<(RubberBandHighlighter, NodeMessageAdorner)>(warnings.Count());
        foreach (var warning in warnings)
        {
            RubberBandHighlighter item = new RubberBandHighlighter(RootNode as UIElement, new List<UIElement> { warning.Item2 as UIElement })
            {
                Color = Colors.Transparent,
                CornerStyle = HighlightCornerStyle.RoundedWithBorder,
                BorderColor = Colors.LimeGreen
            };
            WarningTuples.Add((item, null));
        }
        if (warnings.Count == 1)
        {
            VisibleWarningMessage = new NodeMessageAdorner(this, warnings[0].Item1.MessageText, NodeMessageAdornerType.Warning);
            return;
        }
        // The original scopes this string in its own block, which keeps the foreach temporaries in the same local slots.
        {
            string value = ((ResourceString)ResourceProvider<RedefinitionWarningsDictionary>.Instance["MultipleGeneric"]).Value;
            VisibleWarningMessage = new NodeMessageAdorner(this, value, NodeMessageAdornerType.Warning);
        }
    }

    public event System.Action VisibleWarningMessageChanged;

    public NodeMessageAdorner VisibleWarningMessage
    {
        get => _visibleWarningMessage;
        private set
        {
            _visibleWarningMessage = value;
            VisibleWarningMessageChanged?.Invoke();
        }
    }

    private Quire.Controls.Core.NodeMessageAdorner _visibleWarningMessage;

    private System.Windows.Visibility _lhsOfDefinitionVisibility;

    private void HandleGotFocus(object sender, RoutedEventArgs e)
    {
        ICanBlockFocus canBlockFocus = CanBlockFocusUtils.TryFindICanBlockFocusAncestorUntilGivenAncestorIsReached(e, (DependencyObject)this);
        _isLogicalFocusWithinScriptableControl = canBlockFocus is VisualInputScriptableControlNode visualInputScriptableControlNode && visualInputScriptableControlNode.ViewModel.HasKeyboard;
        if (e.Handled && DebugTools.AssertNotNull(canBlockFocus, null).Passed)
        {
            RequestToAllowContextMenu?.Invoke(obj: true);
            if (canBlockFocus.BlockFocus)
            {
                return;
            }
        }
        UIElement sourceElem;
        if (this != e.Source)
        {
            object source = e.Source;
            sourceElem = source as UIElement;
            if (sourceElem != null)
            {
                sourceElem.LostFocus += OnLostFocus;
            }
            else
            {
                DebugTools.FailAssertion(e.Source?.GetType().Name);
            }
        }
        if (IsLogicalFocusWithin)
        {
            return;
        }
        FireActivated(setLogicalFocus: true);
        e.Handled = true;
        void OnLostFocus(object obj, RoutedEventArgs e2)
        {
            sourceElem.LostFocus -= OnLostFocus;
            HandleLostFocus(sender, e);
        }
    }

    private void HandleLostFocus(object sender, RoutedEventArgs e)
    {
        ICanBlockFocus canBlockFocus = e.Handled ? CanBlockFocusUtils.TryFindICanBlockFocusAncestorUntilGivenAncestorIsReached(e, this) : null;
        RequestToAllowContextMenu?.Invoke(false);
        if (!IsLogicalFocusWithin)
        {
            if (e.Handled && DebugTools.AssertNotNull(canBlockFocus, null).Passed)
            {
                _ = canBlockFocus.BlockFocus;
                // The original returns inside the block and again after it; the second return keeps Release IL's two ret instructions.
                return;
            }
            return;
        }
        if (canBlockFocus != null && canBlockFocus.IsAdornerFocused)
        {
            return;
        }
        if (!IsKeyboardFocusWithin && !Activating)
        {
            IsLogicalFocusWithin = false;
            ClearKeyStrokesCache();
            FireDeactivated();
            e.Handled = true;
        }
    }

    protected override void OnLostMouseCapture(System.Windows.Input.MouseEventArgs e)
    {
        base.OnLostMouseCapture(e);
        ClearKeyStrokesCache();
    }

    private void FireLoaded(object sender, RoutedEventArgs e)
    {
        if (_loadedEvent != null)
        {
            _loadedEvent.Invoke();
        }
    }

    internal void FireNodeDoubleClick(IVisualMathNode node, Direction caretSide, Direction nodeSide, int? operatorPartIndex, Point hitPoint)
    {
        if (NodeDoubleClick != null)
        {
            NodeDoubleClick.Invoke(node, caretSide, nodeSide, operatorPartIndex, hitPoint.X, hitPoint.Y);
        }
    }

    internal void FireActivated(bool setLogicalFocus)
    {
        if (setLogicalFocus)
        {
            IsLogicalFocusWithin = true;
        }
        if (Activated != null)
        {
            Activated.Invoke();
        }
    }

    internal void FireDeactivated()
    {
        if (Deactivated != null)
        {
            Deactivated.Invoke();
        }
    }

    internal void FireKeypress(char c)
    {
        if (KeyGesture != null)
        {
            KeyGesture.Invoke(c);
        }
    }

    internal void FireNodeClick(IVisualMathNode node, Direction caretSide, Direction nodeSide, int? operatorPartIndex, Point hitPoint)
    {
        if (NodeClick != null)
        {
            NodeClick.Invoke(node, caretSide, nodeSide, operatorPartIndex, hitPoint.X, hitPoint.Y);
        }
    }

    internal void FireMoveLeft()
    {
        if (MoveLeft != null)
        {
            MoveLeft.Invoke();
        }
    }

    internal void FireMoveRight()
    {
        if (MoveRight != null)
        {
            MoveRight.Invoke();
        }
    }

    internal void FireMoveUp()
    {
        if (MoveUp != null)
        {
            MoveUp.Invoke();
        }
    }

    internal void FireMoveDown()
    {
        if (MoveDown != null)
        {
            MoveDown.Invoke();
        }
    }

    internal void FireMoveRightByTerm()
    {
        if (MoveRightByTerm != null)
        {
            MoveRightByTerm.Invoke();
        }
    }

    internal void FireEvaluate()
    {
        if (Evaluate != null)
        {
            Evaluate.Invoke();
        }
    }

    internal void FireMoveLeftByTerm()
    {
        if (MoveLeftByTerm != null)
        {
            MoveLeftByTerm.Invoke();
        }
    }

    internal void FireMoveToRegionStart()
    {
        if (MoveToRegionStart != null)
        {
            MoveToRegionStart.Invoke();
        }
    }

    internal void FireMoveToRegionEnd()
    {
        if (MoveToRegionEnd != null)
        {
            MoveToRegionEnd.Invoke();
        }
    }

    internal void FireMoveToStart()
    {
        if (MoveToStart != null)
        {
            MoveToStart.Invoke();
        }
    }

    internal void FireMoveToEnd()
    {
        if (MoveToEnd != null)
        {
            MoveToEnd.Invoke();
        }
    }

    internal void FireCanNavigateToOppositeOfScope(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        bool canNavigate = false;
        if (CanNavigateToOppositeOfScope != null)
        {
            CanNavigateToOppositeOfScope.Invoke(ref canNavigate);
        }
        e.CanExecute = canNavigate;
    }

    internal void FireMoveToOpposite()
    {
        if (MoveToOpposite != null)
        {
            MoveToOpposite.Invoke();
        }
    }

    internal void FireFullyContractScope()
    {
        if (FullyContractScope != null)
        {
            FullyContractScope.Invoke();
        }
    }

    internal void OnPiCommand()
    {
        FireKeypress('π');
    }

    internal void OnInfinityCommand()
    {
        FireKeypress('∞');
    }

    internal void FireScopeLeft()
    {
        if (ScopeLeft != null)
        {
            ScopeLeft.Invoke();
        }
    }

    internal void FireScopeRight()
    {
        if (ScopeRight != null)
        {
            ScopeRight.Invoke();
        }
    }

    internal void FireFullyExpandScope()
    {
        if (FullyExpandScope != null)
        {
            FullyExpandScope.Invoke();
        }
    }

    internal void FireExpandScope()
    {
        if (ExpandScope != null)
        {
            ExpandScope.Invoke();
        }
    }

    internal void FireContractScope()
    {
        if (ContractScope != null)
        {
            ContractScope.Invoke();
        }
    }

    internal void FireGreek()
    {
        if (Greek != null)
        {
            Greek.Invoke();
        }
    }

    internal void FireToggleSubscript()
    {
        if (ToggleSubscript != null)
        {
            ToggleSubscript.Invoke();
        }
    }

    internal void FireExitGroupLeft()
    {
        if (ExitGroupLeft != null)
        {
            ExitGroupLeft.Invoke();
        }
    }

    internal void FireExitGroupRight()
    {
        if (ExitGroupRight != null)
        {
            ExitGroupRight.Invoke();
        }
    }

    internal void FireConvertToOperator()
    {
        if (ConvertToOperator != null)
        {
            ConvertToOperator.Invoke();
        }
    }

    public void FireInsertKeyword(string sExpression)
    {
        if (InsertKeyword != null)
        {
            InsertKeyword.Invoke(sExpression);
        }
    }

    public void FireCanInsertKeyword(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        bool canInsert = false;
        if (CanInsertKeyword != null)
        {
            canInsert = CanInsertKeyword.Invoke();
        }
        e.CanExecute = canInsert;
    }

    public void FireInsertModifier(string sExpression)
    {
        if (InsertModifier != null)
        {
            InsertModifier.Invoke(sExpression);
        }
    }

    internal void FireInsertEvaluation()
    {
        if (InsertEvaluation != null)
        {
            InsertEvaluation.Invoke();
        }
    }

    internal void FireInsertSymbolicEvaluation()
    {
        if (InsertSymbolicEvaluation != null)
        {
            InsertSymbolicEvaluation.Invoke();
        }
    }

    public void FireSwitchLineBreakOperator()
    {
        if (SwitchLineBreakOperator != null)
        {
            SwitchLineBreakOperator.Invoke();
        }
    }

    public bool CanConvertToTextRegion()
    {
        bool canConvert = false;
        if (Quire.License.LicenseManager.Instance.HasValidLicense)
        {
            if (DataContext is EquationControl equationControl)
            {
                canConvert = IsTextRegionEnabled(equationControl);
            }
            else
            {
                var whiteboardContainer = DataContext as Quire.Controls.Core.Whiteboard.IWhiteboardItemContainer;
                if (whiteboardContainer != null && !(whiteboardContainer is System.Windows.Controls.RichTextBox)
                    && whiteboardContainer.ActiveItem is EquationControl activeEquation)
                {
                    canConvert = IsTextRegionEnabled(activeEquation);
                }
                else if (!(DataContext is Quire.Controls.Core.Whiteboard.IItemContainerWithoutTextRegion)
                    && DataContext is Quire.Controls.Core.Whiteboard.IWhiteboardItemContainerWithActiveItem withActiveItem
                    && withActiveItem.ActiveItem is EquationControl activeItemEquation)
                {
                    canConvert = IsTextRegionEnabled(activeItemEquation);
                }
            }
        }
        return canConvert;
    }

    private bool IsTextRegionEnabled(EquationControl equationControl)
    {
        return equationControl.IsChangeToTextBoxReady()
            && equationControl.EquationType == Quire.Controls.Core.EquationTypes.Expression
            && !equationControl.EquationSExpression.Contains("@")
            && equationControl.CurrentCaretInsertionType == Quire.EquationEditor.Tree.Navigation.CaretInsertionTypes.Normal
            && equationControl.CurrentNode?.Parent.DescriptorName == "ROOT"
            && (equationControl.CurrentNode?.DescriptorName == "IDENTIFIER"
                    && ((Quire.EquationEditor.Tree.IdentifierNodeInfo)equationControl.CurrentNode?.NodeInfo).HasNoLabel
                || equationControl.CurrentNode?.DescriptorName == "NUMERIC");
    }

    public void FireRequestChangeToTextBox()
    {
        RequestChangeToTextBox?.Invoke();
    }

    public void FireInsertOperator(string nodeName)
    {
        if (InsertOperator != null)
        {
            InsertOperator.Invoke(nodeName);
        }
    }

    public void FireSetIsReplacingPreviouseOperator(bool isReplacingPreviouseOperator)
    {
        if (SetIsReplacingPreviouseOperator != null)
        {
            SetIsReplacingPreviouseOperator.Invoke(isReplacingPreviouseOperator);
        }
    }

    public void FireSetIsReplacingPreviouseOperator(bool isReplacingPreviouseOperator, out bool success)
    {
        success = false;
        if (SetIsReplacingPreviouseOperator != null)
        {
            success = SetIsReplacingPreviouseOperator.Invoke(isReplacingPreviouseOperator);
        }
    }

    public void FireSetCurrentOperatorMayBeReplaced(bool currentOperatorMayBeReplaced)
    {
        if (SetCurrentOperatorMayBeReplaced != null)
        {
            SetCurrentOperatorMayBeReplaced.Invoke(currentOperatorMayBeReplaced);
        }
    }

    public void FireInsertMatrix(System.Nullable<Quire.TableSize> matrixSize)
    {
        if (InsertMatrix != null)
        {
            InsertMatrix.Invoke(matrixSize);
        }
    }

    public void FireInsertValue(string value)
    {
        if (InsertValue != null)
        {
            InsertValue.Invoke(value);
        }
    }

    public void FireInsertId(Quire.EquationEditor.Tree.FormattedString value, System.Nullable<Quire.Controls.Core.IdLabels> label)
    {
        if (InsertId != null)
        {
            InsertId.Invoke(value, label);
        }
    }

    public void FireInsertString(string str)
    {
        if (InsertString != null)
        {
            InsertString.Invoke(str);
        }
    }

    public void FireInsertComboBoxControl(Quire.Controls.Core.InputControlTypes inputControlType)
    {
        InsertInputControl?.Invoke(inputControlType);
    }

    public void FireCanInsertInputControl(object sender, CanExecuteRoutedEventArgs canExecuteRoutedEventArgs)
    {
        if (sender is EquationControl equationControl && (equationControl.ProhibitInputControl || equationControl.AllowExpressionsOnly) && canExecuteRoutedEventArgs.Parameter is InputControlTypes inputControlTypes && inputControlTypes != InputControlTypes.ComboBoxControl)
        {
            canExecuteRoutedEventArgs.CanExecute = false;
            return;
        }
        // The original keeps the ref argument in a nested block, which orders the pattern temporary before it.
        {
            bool arg = false;
            CanInsertInputControl?.Invoke(ref arg, canExecuteRoutedEventArgs.Parameter as InputControlTypes?);
            canExecuteRoutedEventArgs.CanExecute = arg;
        }
    }

    public void AutomateKeypress(char key)
    {
        bool handled = false;
        string colon = ":";
        string lessThan = "<";
        string greaterThan = ">";
        string dot = ".";
        List<string> operators = new List<string> { colon, lessThan, greaterThan, dot };
        if (!string.IsNullOrEmpty(_previouseKeys))
        {
            bool success;
            FireSetIsReplacingPreviouseOperator(true, out success);
            if (success)
            {
                handled = _activeGestureManager.Execute(string.Concat(_previouseKeys.Substring(_previouseKeys.Length - 1), key));
            }
            if (!handled && _previouseKeys.Substring(_previouseKeys.Length - 1).Equals(dot) && key.ToString().Equals(dot))
            {
                FireKeypress(key);
                handled = true;
            }
            FireSetIsReplacingPreviouseOperator(false);
        }
        if (operators.Contains(key.ToString()))
        {
            FireSetCurrentOperatorMayBeReplaced(true);
        }
        if (!handled)
        {
            handled = _activeGestureManager.Execute(key.ToString());
        }
        if (!handled)
        {
            FireKeypress(key);
        }
        FireSetCurrentOperatorMayBeReplaced(false);
        _previouseKeys = string.Concat(_previouseKeys, key);
    }

    public void FireCanSwitchToLineBreakOperator(object sender, CanExecuteRoutedEventArgs canExecuteRoutedEventArgs)
    {
        bool canExecute = false;
        bool isChecked = false;
        if (CanToggleLineBreakOperator != null)
        {
            canExecute = CanToggleLineBreakOperator(out isChecked);
        }
        IButtonCommandParameter parameter = canExecuteRoutedEventArgs.Parameter as IButtonCommandParameter;
        canExecuteRoutedEventArgs.CanExecute = canExecute;
        if (canExecute && parameter != null && parameter.IsChecked != isChecked)
        {
            parameter.ValueChanged = true;
            parameter.IsChecked = !parameter.IsChecked;
        }
    }

    public void FireInsertInputControl(Quire.Controls.Core.InputControlTypes inputControlType)
    {
        InsertInputControl?.Invoke(inputControlType);
    }

    public void FireCanInsertFunction(object sender, System.Windows.Input.CanExecuteRoutedEventArgs eArgs)
    {
        bool canExecute = false;
        CanInsertFunction?.Invoke(ref canExecute);
        eArgs.CanExecute = canExecute;
    }

    public void FireInsertFunction(Quire.EquationEditor.Tree.FormattedString funcName, int argsCount, System.Nullable<Quire.Controls.Core.IdLabels> label)
    {
        InsertFunction?.Invoke(funcName, argsCount, label);
    }

    public void FireInsertFunction(Quire.EquationEditor.Tree.FormattedString funcName, int argsCount, System.Nullable<Quire.Controls.Core.IdLabels> label, string[] args)
    {
        InsertFunctionWithArgs?.Invoke(funcName, argsCount, label, args);
    }

    public void FireInsertRow(Quire.Direction direction)
    {
        if (InsertRow != null)
        {
            InsertRow.Invoke(direction);
        }
    }

    public void FireInsertMatrixColumn(Quire.Direction direction)
    {
        if (InsertMatrixColumn != null)
        {
            InsertMatrixColumn.Invoke(direction);
        }
    }

    public void FireDeleteRow()
    {
        if (DeleteRow != null)
        {
            DeleteRow.Invoke();
        }
    }

    public void FireDeleteMatrixColumn()
    {
        if (DeleteMatrixColumn != null)
        {
            DeleteMatrixColumn.Invoke();
        }
    }

    public void FireDeleteMatrixContents(Quire.EquationEditor.Tree.MathNode mathNode)
    {
        if (DeleteMatrixContents != null)
        {
            DeleteMatrixContents.Invoke(mathNode);
        }
    }

    public void FireClearCells()
    {
        if (ClearCells != null)
        {
            ClearCells.Invoke();
        }
    }

    internal void FireCanPerformColumnOperations(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        bool canExecute = false;
        if (CanPerformColumnOperations != null)
        {
            CanPerformColumnOperations.Invoke(ref canExecute);
        }
        e.CanExecute = canExecute;
    }

    internal void FireCanPerformCearCellsOperation(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        bool canExecute = false;
        if (CanPerformClearCellsOperation != null)
        {
            CanPerformClearCellsOperation.Invoke(ref canExecute);
        }
        e.CanExecute = canExecute;
    }

    public void FirePaste(object sender, ExecutedRoutedEventArgs e)
    {
        if (Paste != null)
        {
            BuildAndExecPasteCmd();
            e.Handled = true;
        }
    }

    public void FirePaste()
    {
        if (Paste != null)
        {
            BuildAndExecPasteCmd();
        }
    }

    private void BuildAndExecPasteCmd()
    {
        CompoundCommand cmd = new CompoundCommand();
        DelegateFunction0<bool> doMethod = () =>
        {
            bool pasted;
            using (new CommandScope(cmd))
            {
                pasted = Paste();
            }
            return pasted;
        };
        Delegate0 undoMethod = () =>
        {
            cmd.Undo();
            Focus();
        };
        Delegate0 redoMethod = () =>
        {
            cmd.Redo();
            Focus();
        };
        CommandBuffer.Execute("Paste", doMethod, undoMethod, redoMethod);
    }

    public void FireCanPaste(object sender, CanExecuteRoutedEventArgs e)
    {
        bool canPaste = false;
        if (CanPaste != null)
        {
            CanPaste.Invoke(ref canPaste);
        }
        e.CanExecute = canPaste;
        if (!e.CanExecute)
        {
            e.Handled = true;
        }
    }

    public void FireCopy(object sender, ExecutedRoutedEventArgs e)
    {
        if (Copy != null)
        {
            Copy.Invoke();
            e.Handled = true;
        }
    }

    public void FireCopy()
    {
        if (Copy != null)
        {
            Copy.Invoke();
        }
    }

    public void FireCanCopy(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        bool canExecute = false;
        if (CanCopy != null)
        {
            CanCopy.Invoke(ref canExecute);
        }
        e.CanExecute = canExecute;
    }

    public void FireCut(object sender, ExecutedRoutedEventArgs e)
    {
        if (Cut != null)
        {
            BuildAndExecCutCmd();
            e.Handled = true;
        }
    }

    public void FireCut()
    {
        if (Cut != null)
        {
            BuildAndExecCutCmd();
        }
    }

    private void BuildAndExecCutCmd()
    {
        CompoundCommand cmd = new CompoundCommand();
        DelegateFunction0<bool> doMethod = () =>
        {
            using (new CommandScope(cmd))
            {
                Cut();
            }
            return true;
        };
        Delegate0 undoMethod = () =>
        {
            cmd.Undo();
            Focus();
        };
        Delegate0 redoMethod = () =>
        {
            cmd.Redo();
            Focus();
        };
        CommandBuffer.Execute("Cut", doMethod, undoMethod, redoMethod);
    }

    public void FireCanCut(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        bool canExecute = false;
        if (CanCut != null)
        {
            CanCut.Invoke(ref canExecute);
        }
        e.CanExecute = canExecute;
    }

    public void FireShowRegionHistory(object sender, ExecutedRoutedEventArgs e)
    {
        if (RequestShowRegionHistory != null)
        {
            RequestShowRegionHistory.Invoke();
            e.Handled = true;
        }
    }

    public void FireCanShowRegionHistory(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        bool canExecute = false;
        if (CanShowRegionHistory != null)
        {
            CanShowRegionHistory.Invoke(ref canExecute);
        }
        e.CanExecute = canExecute;
    }

    public Point Location
    {
        get => (Point)GetValue(LocationProperty);
        set => SetValue(LocationProperty, value);
    }

    public void GetContent(System.IO.Stream stream)
    {
        throw new NotImplementedException();
    }

    public Size Size
    {
        get
        {
            // Mathcad reads ActualHeight before ActualWidth.
            double height = ActualHeight;
            return new Size(ActualWidth, height);
        }
    }

    private void OnRootNodeChanged(DependencyPropertyChangedEventArgs args)
    {
        Children.Clear();
        if (args.NewValue == null)
        {
            return;
        }
        var element = (UIElement)args.NewValue;
        element.IsHitTestVisible = !AttachedProperties.GetProhibitMouseClick(this);
        Children.Add(element);
        TryFindDefinitionAndUpdateIsLhsVisible();
        FireRootNodeChanged();
    }

    private void FireRootNodeChanged()
    {
        if (RootNodeChanged != null)
        {
            RootNodeChanged.Invoke();
        }
    }

    internal void FireDeleteLeft()
    {
        if (DeleteLeft != null)
        {
            DeleteLeft.Invoke();
        }
    }

    internal void FireDeleteRight()
    {
        if (DeleteRight != null)
        {
            DeleteRight.Invoke();
        }
    }

    internal void FireReplace(Quire.Controls.Core.FindReplaceQuery findReplaceQuery)
    {
        if (Replace != null)
        {
            Replace.Invoke(findReplaceQuery);
        }
    }

    public void SetError(IEngineError error, IVisualMathNode node)
    {
        SetError(error, node != null ? new IVisualMathNode[1] { node } : null);
    }

    internal RubberBandHighlighter ErrorHighlighter
    {
        get => _highlight;
        set
        {
            if (_highlight != null)
            {
                _highlight.Remove();
            }
            _highlight = value;
        }
    }

    internal NodeMessageAdorner ErrorMessage
    {
        get => _message;
        set
        {
            if (_message != null)
            {
                _message.Remove();
            }
            _message = value;
        }
    }

    private static void HandleWarningDisplayFilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is VisualMathRegionNode node)
        {
            node.WarningDisplayFilterChanged?.Invoke();
        }
    }

    public WarningsTypesToShow WarningDisplayFilter => AttachedProperties.GetWarningDisplayFilter(this);

    internal IList<ValueTuple<RubberBandHighlighter, NodeMessageAdorner>> WarningTuples { get; set; }

    public void SetError(IEngineError error, IList<IVisualMathNode> nodes)
    {
        if (error == null || string.IsNullOrEmpty(error.ErrorCode))
        {
            RemoveError();
            return;
        }
        List<UIElement> elements = new List<UIElement>();
        if (DebugTools.DevAssert(nodes.IsNotEmpty(), null).Passed)
        {
            foreach (IVisualMathNode node in nodes)
            {
                UIElement element = node as UIElement;
                if (DebugTools.AssertNotNull(element, null).Passed)
                {
                    elements.Add(element);
                }
            }
        }
        ErrorHighlighter = new RubberBandHighlighter(RootNode as UIElement, elements)
        {
            Color = Colors.Transparent,
            CornerStyle = HighlightCornerStyle.RoundedWithBorder,
        };
        string message = error.ErrorCode;
        EngineError engineError = error as EngineError;
        if (engineError != null && GetErrorDisplayText != null)
        {
            message = GetErrorDisplayText.Invoke(engineError);
        }
        if (error is ScriptingError)
        {
            message = error.ResourceString;
        }
        if (ErrorMessage != null && message.Equals(ErrorMessage.Message))
        {
            return;
        }
        ErrorMessage = new NodeMessageAdorner(this, message, NodeMessageAdornerType.Error);
    }

    public void RemoveError()
    {
        ErrorMessage = null;
        ErrorHighlighter = null;
    }

    public void RemoveWarnings()
    {
        if (WarningTuples.IsNotEmpty())
        {
            WarningTuples.Each(((RubberBandHighlighter highlighter, NodeMessageAdorner message) warning) =>
            {
                warning.highlighter.Remove();
            });
            WarningTuples.Clear();
        }
        VisibleWarningMessage?.Remove();
        VisibleWarningMessage = null;
    }

    private System.Windows.Documents.Adorner[] GetAdorners(UIElement visual)
    {
        var adornerLayer = System.Windows.Documents.AdornerLayer.GetAdornerLayer(visual);
        if (adornerLayer != null)
        {
            return adornerLayer.GetAdorners(visual);
        }
        return null;
    }

    public void ShowVisualHistory(IList<Quire.EquationEditor.View.IVisualMathNode> nodes)
    {
        if (_historyPopup != null)
        {
            Children.Remove(_historyPopup);
        }
        _historyPopup = new HistoryPopup(nodes);
        Children.Add(_historyPopup);
        _historyPopup.HistoryItemSelected += FireRestoreFromHistory;
        _historyPopup.Show();
    }

    public void ClearEditors()
    {
        RecursiveRemoveOfEditors(this);
    }

    public override double TextBaselineY
    {
        get
        {
            if (RootNode is VisualMathNode rootNode)
            {
                return rootNode.TextBaselineY + RootPadding.Top;
            }
            return 0.0;
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("the pattern temporary and enumeration locals differ from the original (stloc.s 9 vs stloc.2)")]
    private void RecursiveRemoveOfEditors(Panel visual)
    {
        if (visual == null)
        {
            return;
        }
        AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(visual);
        if (adornerLayer == null)
        {
            return;
        }
        Adorner[] adorners = adornerLayer.GetAdorners(visual);
        if (adorners != null)
        {
            foreach (Adorner adorner in adorners)
            {
                VisualAdorner visualAdorner = adorner as VisualAdorner;
                if (visualAdorner != null && !(visualAdorner is NodeMessageAdorner))
                {
                    visualAdorner.Remove();
                }
            }
        }
        foreach (object child in visual.Children)
        {
            RecursiveRemoveOfEditors(child as Panel);
        }
        if (visual is IVisualMathNodeWithMathChildren withChildren)
        {
            foreach (object mathChild in withChildren.MathChildren)
            {
                RecursiveRemoveOfEditors(mathChild as Panel);
            }
        }
    }

    public void FireRestoreFromHistory(int index)
    {
        if (_historyPopup != null)
        {
            _historyPopup.Hide();
            _historyPopup.HistoryItemSelected -= FireRestoreFromHistory;
            Children.Remove(_historyPopup);
            _historyPopup = null;
        }
        if (RestoreFromHistory != null)
        {
            RestoreFromHistory.Invoke(index);
        }
    }

    internal override System.Windows.Media.HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        var node = (VisualMathNode)Children[0];
        System.Windows.Media.GeneralTransform transform = TransformToDescendant(node);
        return node.GetNodeAtPoint(transform.Transform(hitPoint));
    }

    protected override void OnVisualParentChanged(DependencyObject obj)
    {
        base.OnVisualParentChanged(obj);
        if (VisualParentChanged != null)
        {
            VisualParentChanged.Invoke(this, obj, VisualParent);
        }
    }

    public void FireCanTraverse(CanExecuteRoutedEventArgs e, FocusNavigationDirection direction)
    {
        bool canTraverse = false;
        if (direction == FocusNavigationDirection.Next && OnCanTraverseForward != null)
        {
            OnCanTraverseForward.Invoke(ref canTraverse);
        }
        else if (direction == FocusNavigationDirection.Previous && OnCanTraverseBackward != null)
        {
            OnCanTraverseBackward.Invoke(ref canTraverse);
        }
        e.CanExecute = canTraverse;
    }

    public void FireTraversalRequest(ExecutedRoutedEventArgs e, Direction direction)
    {
        bool handled = false;
        if (direction == Direction.Right && OnTraverseForward != null)
        {
            OnTraverseForward.Invoke(ref handled);
        }
        else if (direction == Direction.Left && OnTraverseBackward != null)
        {
            OnTraverseBackward.Invoke(ref handled);
        }
        e.Handled = handled;
    }

    public void FireNavigateUp()
    {
        if (MoveUp != null)
        {
            MoveUp.Invoke();
        }
    }

    public void FireNavigateDown()
    {
        if (MoveDown != null)
        {
            MoveDown.Invoke();
        }
    }

    public void FireLabeledIdFormatChanged()
    {
        if (LabeledIdFormatChanged != null)
        {
            LabeledIdFormatChanged.Invoke();
        }
    }

    public bool FireCanPerformReplace(FindReplaceQuery findReplaceQuery)
    {
        if (CanPerformReplace != null)
        {
            return CanPerformReplace.Invoke(findReplaceQuery);
        }
        return false;
    }

    public void ClearKeyStrokesCache()
    {
        _previouseKeys = string.Empty;
    }

    public System.Windows.Media.ScaleTransform GetTransformBasedOnNumericNodeHeight(double desiredHeight)
    {
        double scale = desiredHeight / Font.FontSize;
        return new System.Windows.Media.ScaleTransform(scale, scale);
    }

    public void UseDefaultGestures()
    {
        _activeGestureManager = _defaultGestureManager;
    }

    public void DisableGestures()
    {
        _activeGestureManager = _emptyGestureManager;
    }

    public void UseGesturesForLimitSideNode()
    {
        _activeGestureManager = _limitSideGestureManager;
    }

    internal void SimulateMouseClick(Point location, int numberOfClicks)
    {
        var hit = GetHitTestResult(location);
        if (hit != null)
        {
            switch (numberOfClicks)
            {
                case 1:
                    FireNodeClick(hit.NodeHit, hit.CaretSideHit, hit.NodeSideHit, hit.OperatorPartIndexHit, hit.PointHit);
                    break;
                case 2:
                    FireNodeDoubleClick(hit.NodeHit, hit.CaretSideHit, hit.NodeSideHit, hit.OperatorPartIndexHit, hit.PointHit);
                    break;
            }
        }
    }

    public void FireSplitLinearNaryLine()
    {
        if (SplitLinearNaryLine != null)
        {
            SplitLinearNaryLine.Invoke();
        }
    }

    public void FireCanPerformLinearNaryOperations(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        bool canExecute = false;
        if (CanPerformLinearNaryOperations != null)
        {
            CanPerformLinearNaryOperations.Invoke(ref canExecute);
        }
        e.CanExecute = canExecute;
    }

    public void FireCanPerformRowOperations(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        bool canExecute = false;
        if (CanPerformRowOperations != null)
        {
            CanPerformRowOperations.Invoke(ref canExecute);
        }
        e.CanExecute = canExecute;
    }

    public override void HandleMathFormatChanged(DependencyPropertyChangedEventArgs e)
    {
        base.HandleMathFormatChanged(e);
        if (MathFormatChanged != null)
        {
            MathFormatChanged.Invoke(e);
        }
    }

    public void HandleLabeledIdFormatDictionaryChanged(DependencyPropertyChangedEventArgs args)
    {
        var previousFormat = args.OldValue as IDictionary<IdLabels, ExtendedFont>;
        var currentFormat = args.NewValue as IDictionary<IdLabels, ExtendedFont>;
        if (currentFormat == null)
        {
            BackUpLabeledIdDictionary(previousFormat);
            return;
        }
        if (previousFormat == null && IsLabeledIdDictionaryEqualToBackUp(currentFormat))
        {
            return;
        }
        FireLabeledIdFormatChanged();
    }

    public void HandleLabeledIdFormatChanged(System.Windows.DependencyPropertyChangedEventArgs args)
    {
        FireLabeledIdFormatChanged();
    }

    private void BackUpLabeledIdDictionary(IDictionary<IdLabels, ExtendedFont> labeledIdDictionary)
    {
        _previousLabeledIdFormat = labeledIdDictionary;
        _previousLabeledIdFormatRevisionNumber = labeledIdDictionary.ToDictionary((KeyValuePair<IdLabels, ExtendedFont> dictionaryPair) => dictionaryPair.Key, (KeyValuePair<IdLabels, ExtendedFont> dictionaryPair) => dictionaryPair.Value.RevisionNumber);
    }

    private bool IsLabeledIdDictionaryEqualToBackUp(IDictionary<IdLabels, ExtendedFont> labeledIdDictionary)
    {
        if (_previousLabeledIdFormatRevisionNumber != null)
        {
            return !labeledIdDictionary.Keys.Any((IdLabels labelId) => IsExtendedFontEqualsToBackUp(labelId, labeledIdDictionary[labelId]));
        }
        return false;
    }

    private bool IsExtendedFontEqualsToBackUp(IdLabels labelID, ExtendedFont extendedFont)
    {
        if (extendedFont.Equals(_previousLabeledIdFormat[labelID]))
        {
            return extendedFont.RevisionNumber != _previousLabeledIdFormatRevisionNumber[labelID];
        }
        return true;
    }

    public event System.Action<bool> InputTagChanged;

    public void FireInputTagChanged(bool isInput)
    {
        if (InputTagChanged != null)
        {
            InputTagChanged.Invoke(isInput);
        }
    }

    public event System.Action<System.Collections.Generic.IEnumerable<Quire.Calculation.Core.Unit>> InsertUnitMonomial;

    public void FireInsertUnitMonomial(System.Collections.Generic.IEnumerable<Quire.Calculation.Core.Unit> unitMonomial)
    {
        if (InsertUnitMonomial != null)
        {
            InsertUnitMonomial.Invoke(unitMonomial);
        }
    }

    public event Quire.DelegateRef1<bool> CanPerformIdLabelOperations;

    public void FireCanPerformIdLabelOperations(object sender, System.Windows.Input.CanExecuteRoutedEventArgs eventArgs)
    {
        bool canExecute = false;
        if (CanPerformIdLabelOperations != null)
        {
            CanPerformIdLabelOperations.Invoke(ref canExecute);
        }
        eventArgs.CanExecute = canExecute;
    }

    public event System.Action ToggleUnitIdLabel;

    public void FireToggleUnitIdLabel()
    {
        if (ToggleUnitIdLabel != null)
        {
            ToggleUnitIdLabel.Invoke();
        }
    }

    public event System.Action ToggleIdLabel;

    public void FireToggleIdLabel()
    {
        if (ToggleIdLabel != null)
        {
            ToggleIdLabel.Invoke();
        }
    }

    public event System.Action UnsetIdLabel;

    public void FireUnsetIdLabel()
    {
        if (UnsetIdLabel != null)
        {
            UnsetIdLabel.Invoke();
        }
    }

    public event System.Action<Quire.Controls.Core.IdLabels> SetIdLabel;

    public void FireSetIdLabel(Quire.Controls.Core.IdLabels idLabels)
    {
        if (SetIdLabel != null)
        {
            SetIdLabel.Invoke(idLabels);
        }
    }

    public event System.Action Disposed;

    internal void Dispose()
    {
        Disposed?.Invoke();
    }

    public IEnumerable<NodeMessageAdorner> NodeMessageAdorners
    {
        get
        {
            List<NodeMessageAdorner> adorners = new List<NodeMessageAdorner>();
            if (ErrorMessage != null)
            {
                adorners.Add(ErrorMessage);
            }
            return adorners;
        }
    }

    public bool Activating { get; set; }

    static VisualMathRegionNode()
    {
        TypeOfThis = typeof(VisualMathRegionNode);
        var rootNodeMetadata = new FrameworkPropertyMetadata
        {
            DefaultValue = null,
            AffectsArrange = true,
            AffectsRender = true,
            AffectsMeasure = true,
            AffectsParentMeasure = true,
            PropertyChangedCallback = OnRootNodePropertyChanged,
        };
        RootNodeProperty = DependencyProperty.Register("EquationRoot", typeof(IVisualMathNode), TypeOfThis, rootNodeMetadata);
        var locationMetadata = new FrameworkPropertyMetadata
        {
            DefaultValue = new Point(0.0, 0.0),
            AffectsParentArrange = true,
        };
        LocationProperty = DependencyProperty.Register("Location", typeof(Point), TypeOfThis, locationMetadata);
        RootPaddingProperty = EquationControl.RootPaddingProperty.AddOwner(typeof(VisualMathRegionNode));
        AttachedProperties.ProhibitMouseClickProperty.OverrideMetadata(TypeOfThis, new FrameworkPropertyMetadata(HandleProhibitMouseClickPropertyChanged));
        AttachedProperties.WarningDisplayFilterProperty.OverrideMetadata(TypeOfThis, new FrameworkPropertyMetadata(HandleWarningDisplayFilterChanged));
    }

    private static readonly global::System.Type TypeOfThis;

    private static readonly global::System.Windows.DependencyProperty RootNodeProperty;

    private static readonly global::System.Windows.DependencyProperty LocationProperty;

    private static readonly global::System.Windows.DependencyProperty RootPaddingProperty;

}

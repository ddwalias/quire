using System;
using System.Collections;
using System.Windows.Controls.Primitives;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Quire.Controls.ControlAdorners;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.View;
using Quire.Matrices;
using Quire.Wpf;
using Quire.Core;
using Quire.Mirror;

namespace Quire.Controls.Internal;

// Compile-order layout follows Mathcad so SetupResizeIndicatorBehaviour keeps its b__75_0 closure ordinal.
internal partial class VisualMatrixNode
{
    public VisualMatrixNode()
    {
        Name = VISUAL_MATRIX_NAME;
        _matrixGrid = new VisualMatrixContents();
        ColumnCount = 1;
        ExtendedFont font = FontManager.GetFont(MathFormat);
        _rowHeading = CreateHeading("RowHeading", font);
        _columnHeading = CreateHeading("ColumnHeading", font);
        _columnHeading.LayoutTransform = new RotateTransform(-90.0);
        ((Freezable)_columnHeading.LayoutTransform).Freeze();
        Children.Add(_matrixGrid);
        Children.Add(_rowHeading);
        Children.Add(_columnHeading);
        CreateBrackets();
        HeadingsVisibility = Visibility.Hidden;
        Loaded += LoadedHandler;
    }

    internal MatrixResizeAdorner ResizeAdorner { get; set; }

    protected override void OnMouseMove(MouseEventArgs args)
    {
        base.OnMouseMove(args);
        if (ResizeAdorner != null && DebugTools.DevAssert(ResizeAdorner.VisualMatrix == this, null).Passed)
        {
            return;
        }
        if (Mouse.LeftButton == MouseButtonState.Pressed)
        {
            return;
        }
        EquationControl equationControl = this.TryFindVisualAncestor<EquationControl>();
        if (equationControl != null)
        {
            equationControl.SetMatrixForResizeAdorner(this);
        }
    }

    private void LoadedHandler(object sender, RoutedEventArgs e)
    {
        Loaded -= LoadedHandler;
        EquationControl equationControl = this.TryFindVisualAncestor<EquationControl>();
        if (equationControl != null)
        {
            equationControl.UpdateMatrixForResizeAdorner(this);
        }
    }

    public TableSize OriginalSize { get; set; }

    private void HookupMatrixResizeWidget(object sender, MouseEventArgs eventArgs)
    {
        eventArgs.Handled = true;
        EquationControl equationControl = this.TryFindVisualAncestor<EquationControl>();
        if (equationControl != null)
        {
            if (!equationControl.IsKeyboardFocusWithin)
            {
                equationControl.Activate(isActive: true);
            }
            Popup popup = MatrixResizeWidget.CreatePopup(equationControl, this);
            if (popup.Child is FrameworkElement)
            {
                AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(equationControl);
                if (adornerLayer != null && VisualTreeHelper.GetParent(adornerLayer) is Visual visual)
                {
                    try
                    {
                        Transform layoutTransform = TransformToVisual(visual) as Transform;
                        (popup.Child as FrameworkElement).LayoutTransform = layoutTransform;
                    }
                    catch (InvalidOperationException ex)
                    {
                        _ = ex.Message;
                        popup.IsOpen = false;
                    }
                }
            }
        }
    }

    public override double EffectiveBaselineY
    {
        get
        {
            Size desiredSize = DesiredSize;
            return desiredSize.Height;
        }
    }

    public override double EffectiveScriptBaselineY => 0.0;

    public override double TextBaselineY => _effectiveBaselineY;

    public int RowCount => _matrixGrid.Rows;

    public int ColumnCount
    {
        get
        {
            return _matrixGrid.Columns;
        }
        set
        {
            _matrixGrid.Columns = value;
        }
    }

    public UIElementCollection Cells => _matrixGrid.Children;

    public StackPanel RowHeading => _rowHeading;

    public StackPanel ColumnHeading => _columnHeading;

    public override INodeInfo NodeInfo
    {
        get
        {
            return base.NodeInfo;
        }
        set
        {
            base.NodeInfo = value;
            _matrixInfo = (MatrixNodeInfo)base.NodeInfo;
            _children = new IVisualMathNode[_matrixInfo.ViewportSize.Rows * _matrixInfo.ViewportSize.Columns];
            ColumnCount = _matrixInfo.ViewportSize.Columns;
            PopulateMatrixHeadings();
        }
    }

    public string[] MatrixHeadingRowIndices => _rowIndices;

    public string[] MatrixHeadingColumnIndices => _columnIndices;

    public System.Nullable<TableCoordinate> ErrorCell { get; set; }

    public IVisualMathNode ErrorNode
    {
        get
        {
            if (ErrorCell.HasValue)
            {
                if (ErrorCell.Value.Row >= _matrixInfo.ViewportOffset.Row + _matrixInfo.ViewportSize.Rows || ErrorCell.Value.Column >= _matrixInfo.ViewportOffset.Column + _matrixInfo.ViewportSize.Columns)
                {
                    return Cells[_matrixGrid.CellCount - 1] as IVisualMathNode;
                }
                if (ErrorCell.Value.Row < _matrixInfo.ViewportOffset.Row || ErrorCell.Value.Column < _matrixInfo.ViewportOffset.Column)
                {
                    return Cells[0] as IVisualMathNode;
                }
            }
            return null;
        }
    }

    public void TryDragIntoHiddenPart(IVisualMathNode nodeHit, out int rowShift, out int columnShift)
    {
        rowShift = 0;
        columnShift = 0;
        if (_matrixInfo.ViewportSize == _matrixInfo.FullSize)
        {
            return;
        }
        if (_matrixInfo.IsInResult)
        {
            return;
        }
        var indexOfNode = GetIndexOfNode(nodeHit);
        if (indexOfNode == -1)
        {
            return;
        }
        var row = MatrixHelper.RowOf(indexOfNode, ColumnCount);
        var column = MatrixHelper.ColumnOf(indexOfNode, ColumnCount);
        if (row == 0 && _matrixInfo.RowsBeforeViewport > 0)
        {
            rowShift = -1;
        }
        else if (row == RowCount - 1 && _matrixInfo.RowsAfterViewport > 0)
        {
            rowShift = 1;
        }
        if (column == 0 && _matrixInfo.ColsBeforeViewport > 0)
        {
            columnShift = -1;
        }
        else if (column == ColumnCount - 1 && _matrixInfo.ColsAfterViewport > 0)
        {
            columnShift = 1;
        }
    }

    public Visibility HeadingsVisibility
    {
        get
        {
            return _headingsVisibility;
        }
        set
        {
            _headingsVisibility = value;
            SetHeadingsCellsVisibility();
        }
    }

    internal override HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        Point val = TransformToDescendant(_matrixGrid).Transform(hitPoint);
        if (val.X < 0.0)
        {
            Point leftFencePoint = TransformToDescendant((Visual)LeftFence).Transform(hitPoint);
            if (leftFencePoint.X < 0.0)
            {
                return new VisualMathNodeHitTestResult(this, Direction.Left, Direction.Indeterminate, hitPoint);
            }
            return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Left, hitPoint);
        }
        if (val.X > _matrixGrid.ActualWidth)
        {
            Point rightFencePoint = TransformToDescendant((Visual)RightFence).Transform(hitPoint);
            if (rightFencePoint.X > ((FrameworkElement)RightFence).ActualWidth)
            {
                return new VisualMathNodeHitTestResult(this, Direction.Right, Direction.Indeterminate, hitPoint);
            }
            return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Right, hitPoint);
        }
        VisualMathNode visualMathNode = _matrixGrid.CellFromPoint(val);
        GeneralTransform generalTransform = TransformToDescendant(visualMathNode);
        return visualMathNode.GetNodeAtPoint(generalTransform.Transform(hitPoint));
    }

    public override IVisualMathNode this[int index]
    {
        get
        {
            return _children[index];
        }
        set
        {
            _children[index] = value;
        }
    }

    private static bool IsResizeIndicator(IVisualTextNode text)
    {
        if (text != null)
        {
            if (!(text.Text == '…'.ToString()) && !(text.Text == '⋮'.ToString()) && !(text.Text == '⋰'.ToString()))
            {
                return text.Text == '⋱'.ToString();
            }
            return true;
        }
        return false;
    }

    private const double headingFontSizeSmallerBy = 2.0;

    private const double headingFontOpacity = 0.6;

    private const double headingCellHorizontalPadding = 2.0;

    private const string rowHeadingName = "RowHeading";

    private const string columnHeadingName = "ColumnHeading";

    public static readonly string VISUAL_MATRIX_NAME = "VisualMatrix";

    private Visibility _headingsVisibility;

    private double _effectiveBaselineY;

    private MatrixNodeInfo _matrixInfo;

    private StackPanel _rowHeading;

    private StackPanel _columnHeading;

    private string[] _rowIndices;

    private string[] _columnIndices;

    private VerticalFence _leftBracket;

    private VerticalFence _rightBracket;

    private double _opacity = 1.0;

    private readonly VisualMatrixContents _matrixGrid;

    private double _rowHeadingTop;

    private double _columnHeadingLeft;

    private double _matrixTop;

    private double _matrixLeft;

    private double _matrixContentTop;

    private double _matrixContentLeft;

    private IVisualMathNode[] _children;

    private void SetupResizeIndicatorBehaviour(VisualTextNode resizeIndicator)
    {
        if (!IsResizeIndicator(resizeIndicator))
        {
            return;
        }

        resizeIndicator.MouseDown += (object sender, MouseButtonEventArgs args) => args.Handled = true;
        resizeIndicator.MouseUp += HookupMatrixResizeWidget;
        resizeIndicator.Cursor = Cursors.Hand;
        resizeIndicator.Loaded += ResizeIndicatorOnLoaded;
    }

    private void ResizeIndicatorOnLoaded(object sender, RoutedEventArgs e)
    {
        if (!(sender is VisualTextNode visualTextNode) || !IsResizeIndicator(visualTextNode))
        {
            return;
        }
        visualTextNode.ToolTip = ResourceProvider<GenericResources>.Instance["MatrixResizeWidgetToolTip"];
    }

    private void CreateBrackets()
    {
        if (_leftBracket != null)
        {
            Children.Remove(_leftBracket);
        }
        if (_rightBracket != null)
        {
            Children.Remove(_rightBracket);
        }
        _leftBracket = VerticalFence.CreateLeftBracket();
        _rightBracket = VerticalFence.CreateRightBracket();
        _leftBracket.Opacity = _opacity;
        _rightBracket.Opacity = _opacity;
        Children.Add(_leftBracket);
        Children.Add(_rightBracket);
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked five shapes: natural locals reverse the initial double/Size allocation; field-assignment expression evaluates the matrix receiver before the font call and places the Rect temp at slot 14; a scoped Rect and explicit slot-order declarations restore the initial Rect slot but leave later locals shifted; nested guarded as-locals remove the conditional dup but still differ in branch arithmetic and Size temporary allocation (Mathcad keeps the sum on the stack while Roslyn materializes it).")]
    protected override Size MeasureOverride(Size availableSize) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    protected override Size ArrangeOverride(Size finalSize)
    {
        VisualMathRegionNode visualMathRegionNode = this.TryFindVisualAncestor<VisualMathRegionNode>();
        Visibility visibility;
        if (visualMathRegionNode != null)
        {
            HeadingsVisibility = (visibility = _matrixInfo.ShowIndices || visualMathRegionNode.IsFocused
                ? Visibility.Visible
                : Visibility.Hidden);
        }
        else
        {
            visibility = Visibility.Visible;
        }

        if (_rowHeading.Children.Count > 0)
        {
            _rowHeading.Visibility = visibility;
            _rowHeading.Arrange(new Rect(0.0, _rowHeadingTop, _rowHeading.DesiredSize.Width, _rowHeading.DesiredSize.Height));
        }
        else if (!_rowHeading.IsArrangeValid)
        {
            _rowHeading.Visibility = Visibility.Hidden;
        }

        if (_columnHeading.Children.Count > 0)
        {
            _columnHeading.Visibility = visibility;
            _columnHeading.Arrange(new Rect(_columnHeadingLeft, 0.0, _columnHeading.Height, _columnHeading.Width));
        }
        else if (!_columnHeading.IsArrangeValid)
        {
            _columnHeading.Visibility = Visibility.Hidden;
        }

        _leftBracket.Arrange(new Rect(new Point(_matrixLeft, _matrixTop), _leftBracket.DesiredSize));
        double left = _matrixContentLeft;
        if (_matrixGrid != null)
        {
            _matrixGrid.Arrange(new Rect(new Point(_matrixContentLeft, _matrixContentTop), _matrixGrid.DesiredSize));
            left += _matrixGrid.DesiredSize.Width;
        }

        _rightBracket.Arrange(new Rect(new Point(left, _matrixTop), _rightBracket.DesiredSize));
        DebugTools.DevAssert(IsMeasureValid, null);
        return DesiredSize;
    }

    public override IVisualMathNode LeftFence => _leftBracket;

    public override IVisualMathNode RightFence => _rightBracket;

    public override VisualMathNode[] NodeChildren
    {
        get
        {
            VisualMathNode[] array = new VisualMathNode[_matrixGrid.Children.Count];
            _matrixGrid.Children.CopyTo(array, 0);
            return array;
        }
    }

    public override Size DesiredSizeWithoutFences
    {
        get
        {
            return _matrixGrid.DesiredSize;
        }
    }

    public override bool Horizontal => true;

    public override void SetParensVisibility(Visibility visibility)
    {
        _opacity = ((visibility == Visibility.Visible) ? 1 : 0);
        _leftBracket.Opacity = _opacity;
        _rightBracket.Opacity = _opacity;
    }

    private StackPanel CreateHeading(string panelName, ExtendedFont font)
    {
        StackPanel stackPanel = new StackPanel
        {
            Name = panelName,
            Orientation = Orientation.Vertical,
            Opacity = 0.6
        };
        TextElement.SetFontSize(stackPanel, font.FontSize - 2.0);
        TextElement.SetFontFamily(stackPanel, font.FontTypeface.FontFamily);
        return stackPanel;
    }

    private void ArrangeHeadingContent(StackPanel heading)
    {
        heading.Width = 0.0;
        heading.Height = 0.0;
        var fontSize = TextElement.GetFontSize(heading);
        for (var i = 0; i < heading.Children.Count; i++)
        {
            if (heading.Children[i] is Label label)
            {
                label.FontSize = fontSize;
                var minHeight = 0.0;
                var text = label.Content.ToString();
                if (text != null && text.IndexOf('⋮') >= 0)
                {
                    minHeight = 2.0 * ExtendedFont.SafeComputeInkBoundingBox(Font.j_Run).Height + 2.0 * _matrixGrid.RowSpacing;
                }
                if (heading.Name == "RowHeading")
                {
                    label.Height = Math.Max(minHeight, _matrixGrid.GetRowHeight(i) + _matrixGrid.RowSpacing);
                    label.HorizontalContentAlignment = HorizontalAlignment.Right;
                    label.Padding = new Thickness(2.0, 0.0, 2.0, 0.0);
                }
                else
                {
                    label.Height = Math.Max(minHeight, _matrixGrid.GetColumnWidth(i) + _matrixGrid.ColumnSpacing);
                    label.HorizontalContentAlignment = HorizontalAlignment.Left;
                    label.Padding = new Thickness(2.0, 0.0, 0.0, 0.0);
                }
                label.VerticalContentAlignment = VerticalAlignment.Center;
                label.Visibility = HeadingsVisibility;
                label.Measure(WpfUtils.SizeInfinity);
                if (heading.Width < label.DesiredSize.Width)
                {
                    heading.Width = label.DesiredSize.Width;
                }
                heading.Height += label.DesiredSize.Height;
            }
        }
    }

    private string[] GetMatrixRowOrColumnIndices(StackPanel heading)
    {
        ArrayList arrayList = new ArrayList();
        if (heading.Children.Count > 0)
        {
            Regex regex = new Regex("\\d");
            foreach (UIElement child in heading.Children)
            {
                if (!(child is Label label))
                {
                    continue;
                }
                string[] array = label.Content.ToString().Split('\n');
                foreach (string text in array)
                {
                    if (regex.IsMatch(text))
                    {
                        arrayList.Add(text);
                    }
                    else
                    {
                        arrayList.Add('…'.ToString());
                    }
                }
            }
        }
        else
        {
            int headingCount = ((heading.Name == "RowHeading") ? _matrixInfo.ViewportSize.Rows : _matrixInfo.ViewportSize.Columns);
            int origin = _matrixInfo.Origin;
            for (int headingIndex = 0; headingIndex < headingCount; headingIndex++)
            {
                arrayList.Add((headingIndex + origin).ToString());
            }
        }
        return (string[])arrayList.ToArray(typeof(string));
    }

    public void SetHeadingsCellsVisibility()
    {
        foreach (UIElement child in RowHeading.Children)
        {
            child.Visibility = HeadingsVisibility;
        }
        foreach (UIElement child2 in ColumnHeading.Children)
        {
            child2.Visibility = HeadingsVisibility;
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked with three shapes: the natural decompiled body has the wrong per-block local allocation; sharing one upfront Label puts Label, TableCoordinate and TableSize in slots 0-2 but leaves one integer local missing and still differs in string construction/order (299 vs. 297 instructions); inlining all label strings drops the target string locals, raises maxstack to 5 and changes label construction order (285 vs. 297 instructions). Mathcad's local order interleaves the Label, TableCoordinate, TableSize, string and int temporaries across its four blocks.")]
    private void PopulateMatrixHeadings() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public override void BuildChildren(IVisualMathNode[] children)
    {
        base.BuildChildren(children);
        ConstructMatrixGrid();
    }

    private void ConstructMatrixGrid()
    {
        if (_matrixInfo.IsInResult)
        {
            _matrixGrid.ColumnAlignment = ColumnAlignments.DecimalPointAlign;
        }
        MatrixDisplayHelper matrixDisplayHelper = new MatrixDisplayHelper(_matrixInfo);
        OriginalSize = _matrixInfo.FullSize;
        ColumnCount = matrixDisplayHelper.DisplaySize.Columns;
        for (int i = 0; i < matrixDisplayHelper.DisplaySize.Rows * matrixDisplayHelper.DisplaySize.Columns; i++)
        {
            TableCoordinate cellPosition = new TableCoordinate(i / ColumnCount, i % ColumnCount);
            IVisualMathNode visualMathNode = CheckIfSpecialCellNeeded(cellPosition, matrixDisplayHelper);
            if (visualMathNode != null)
            {
                _matrixGrid.Children.Add((UIElement)visualMathNode);
                VisualTextNode visualTextNode = visualMathNode as VisualTextNode;
                if (IsResizeIndicator(visualTextNode))
                {
                    SetupResizeIndicatorBehaviour(visualTextNode);
                }
                continue;
            }
            if (_matrixInfo.ViewportOffset.Row > 0)
            {
                cellPosition.Row -= 1;
            }
            if (_matrixInfo.ViewportOffset.Column > 0)
            {
                cellPosition.Column -= 1;
            }
            if (matrixDisplayHelper.ShowChildAsIs(cellPosition))
            {
                _matrixGrid.Children.Add((UIElement)this[cellPosition.Row * _matrixInfo.ViewportSize.Columns + cellPosition.Column]);
            }
        }
    }

    private IVisualMathNode CreateTextNode(string value)
    {
        IVisualTextNode visualTextNode = new VisualTextNode();
        visualTextNode.MathFormat.SetPropertiesFrom(MathFormat);
        var dependencyObject = visualTextNode as DependencyObject;
        if (dependencyObject != null)
        {
            EquationControl.SetOverrideLabelColor(dependencyObject, val: true);
            dependencyObject.SetValue(AttachedProperties.LabeledIdFormatProperty, null);
        }
        visualTextNode.Text = value;
        return visualTextNode;
    }

    private IVisualMathNode CheckIfSpecialCellNeeded(TableCoordinate cellPosition, MatrixDisplayHelper displayHelper)
    {
        if (displayHelper.ShowDownRightEllipsis(cellPosition))
        {
            return CreateTextNode('⋱'.ToString());
        }
        if (displayHelper.ShowHorizontalEllipsis(cellPosition))
        {
            return CreateTextNode('…'.ToString());
        }
        if (displayHelper.ShowVerticalEllipsis(cellPosition))
        {
            return CreateTextNode('⋮'.ToString());
        }
        if (displayHelper.ShowEmptyCell(cellPosition))
        {
            return CreateTextNode(" ");
        }
        return null;
    }

    private int GetIndexOfNode(IVisualMathNode childNode)
    {
        if (!(childNode is VisualMathNode element))
        {
            return -1;
        }
        return _matrixGrid.Children.IndexOf(element);
    }

}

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

internal partial class VisualMatrixNode
{
    private const double headingFontSizeSmallerBy = 2.0;

    private const double headingFontOpacity = 0.6;

    private const double headingCellHorizontalPadding = 2.0;

    private const string rowHeadingName = "RowHeading";

    private const string columnHeadingName = "ColumnHeading";

    public static readonly string VISUAL_MATRIX_NAME = "VisualMatrix";

    internal MatrixResizeAdorner ResizeAdorner { get; set; }

    public System.Nullable<TableCoordinate> ErrorCell { get; set; }

    public TableSize OriginalSize { get; set; }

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

    public override IVisualMathNode LeftFence => _leftBracket;

    public override IVisualMathNode RightFence => _rightBracket;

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

    public override void BuildChildren(IVisualMathNode[] children)
    {
        base.BuildChildren(children);
        ConstructMatrixGrid();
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

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked: the statement order matches Mathcad, but the lambda closure ordinal does not. Mathcad's display class is <>9__75_0 and b__75_0, Quire's is <>9__87_0 and b__87_0. The ordinal follows the member's position in the class, so it is fixed by the members above it, not by this body")]
    private void SetupResizeIndicatorBehaviour(VisualTextNode resizeIndicator) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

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

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked: Mathcad keeps the UIElement[] copy target in its own local (ldloc.0; stloc.1; ldloc.1; CopyTo), a store followed by a reload. Roslyn Release removes an assign-then-read pair of a local, and the dup form that keeps it adds a dup the original does not have")]
    public override VisualMathNode[] NodeChildren => throw global::Quire.Mirror.MirrorStub.NotImplemented();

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

    private void ResizeIndicatorOnLoaded(object sender, RoutedEventArgs e)
    {
        if (!(sender is VisualTextNode visualTextNode) || !IsResizeIndicator(visualTextNode))
        {
            return;
        }

        visualTextNode.ToolTip = ResourceProvider<GenericResources>.Instance["MatrixResizeWidgetToolTip"];
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad reads Font.n_Run through a different temporary, so the local slots after it shift (stloc.s 12 vs 14 at #4)")]
    protected override Size MeasureOverride(Size availableSize) => throw MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked: three shapes differ. ((DependencyObject)(object)this) emits castclass where Mathcad has none; the visibility ternary has its null arm on the opposite side (brfalse to Visible, Roslyn brtrue); and Mathcad stores the nested HeadingsVisibility assignment with dup; stloc.1 and no reload, where Roslyn stores a temporary and reloads it")]
    protected override Size ArrangeOverride(Size finalSize) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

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

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked: the statement order matches, but the locals do not. Mathcad's slots are a different allocation of the Label, string and int locals of the four blocks, with the struct temporaries (TableCoordinate, TableSize) numbered between them (slot 0 is a Label, slot 1 the ViewportOffset temporary); Roslyn gives each block-scoped declaration its own slot in order")]
    private void PopulateMatrixHeadings() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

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
}

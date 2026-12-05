using Quire.Controls.Core;
using Quire.Controls.Internal;
using Quire.Undo;
using Quire.Wpf;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows;
using System;

namespace Quire.Controls.ControlAdorners;

public partial class MatrixResizeAdorner
{
    private const double DefaultThickness = 10.0;

    private readonly EquationControl _eqControl;

    private VisualDragger _activeDragger;

    private readonly VerticalFence _rightBracket;

    private bool _matrixSizeChanged;

    private Point _positionBeforeSizeChanged;

    private bool _rowAdded;

    private bool _columnAdded;

    private double _rowAddThreshold;

    private double _rowRemoveThreshold;

    private double _columnAddThreshold;

    private double _columnRemoveThreshold;

    private CommandScope _commandScope;

    private TableSize _startDragTableSize;

    public static readonly DependencyProperty ThicknessProperty = DependencyProperty.Register("Thickness", typeof(double), typeof(MatrixResizeAdorner), new PropertyMetadata((object)10.0));

    public static readonly DependencyProperty VisualMatrixProperty = DependencyProperty.Register("VisualMatrix", typeof(VisualMatrixNode), typeof(MatrixResizeAdorner), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender, VisualMatrixChanged));

    internal VisualDragger RightDragger;

    internal BeginStoryboard BeginFadeinRightDragger;

    internal BeginStoryboard BeginFadeoutRightDragger;

    internal VisualDragger DownDragger;

    internal BeginStoryboard BeginFadeinDownDragger;

    internal BeginStoryboard BeginFadeoutDownDragger;

    internal VisualDragger DownRightDragger;

    internal BeginStoryboard BeginFadeinDraggers;

    internal BeginStoryboard BeginFadeoutDraggers;

    private bool _contentLoaded;

    private MatrixFormat MatrixFormat { get; set; }

    public IList<int> MatrixPathFromRoot { get; set; }

    public double Thickness
    {
        get
        {
            return (double)GetValue(ThicknessProperty);
        }
        set
        {
            SetValue(ThicknessProperty, (object)value);
        }
    }

    internal VisualMatrixNode VisualMatrix
    {
        get
        {
            return (VisualMatrixNode)GetValue(VisualMatrixProperty);
        }
        set
        {
            SetValue(VisualMatrixProperty, (object)value);
        }
    }

    public bool CanActivate
    {
        get
        {
            return IsEnabled;
        }
        set
        {
            IsEnabled = value;
        }
    }

    internal MatrixResizeAdorner(EquationControl equationControl, VisualMatrixNode visualMatrix)
        : base(equationControl, trackVisibility: true)
    {
        InitializeComponent();
        _eqControl = equationControl;
        IInputElement mainWindow = Application.Current.MainWindow;
        RightDragger.ReferenceElement = mainWindow;
        DownDragger.ReferenceElement = mainWindow;
        DownRightDragger.ReferenceElement = mainWindow;
        IsHitTestVisible = true;
        _rightBracket = VerticalFence.CreateRightBracket();
        _rightBracket.HorizontalAlignment = HorizontalAlignment.Center;
        RightDragger.Content = _rightBracket;
        VisualMatrix = visualMatrix;
    }

    private static void VisualMatrixChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
    {
        ((MatrixResizeAdorner)(object)obj).HandleVisualMatrixChanged((VisualMatrixNode)args.OldValue, (VisualMatrixNode)args.NewValue);
    }

    private void Dragger_DragStart(object sender, MouseEventArgs e)
    {
        DebugTools.DevAssert(_commandScope == null, null);
        _commandScope = new CommandScope("DragStart", canUndoTreeOperations: true);
        _activeDragger = e.OriginalSource as VisualDragger;
        _eqControl.StartResizingMatrix(VisualMatrix);
        MatrixFormat = _eqControl.GetFormatForVisualMatrix(VisualMatrix);
        ResetDraggingStartPoint();
    }

    private void Dragger_DragEnd(object sender, RoutedEventArgs e)
    {
        _activeDragger = null;
        _commandScope.Dispose();
        _commandScope = null;
        InvalidateArrange();
        _eqControl.StopResizingMatrix();
    }

    private void Dragger_Drag(object sender, Quire.Controls.Core.DragEventArgs e)
    {
        TableSize newSize = MatrixFormat.Size;
        switch (_activeDragger.Direction)
        {
        case DraggingDirection.Right:
            DragLeftRight(e.DraggingVector, ref newSize);
            break;
        case DraggingDirection.Down:
            DragUpDown(e.DraggingVector, ref newSize);
            break;
        case DraggingDirection.DownRight:
            DragLeftRight(e.DraggingVector, ref newSize);
            DragUpDown(e.DraggingVector, ref newSize);
            break;
        }
        if (MatrixFormat.Size != newSize)
        {
            _positionBeforeSizeChanged = _activeDragger.DragStartPoint + e.DraggingVector;
            MatrixFormat.SetMatrixFormatFieldCommand.Execute(new SetPropertyValueCommandParameter(MatrixFormat, "Size", newSize), _eqControl);
        }
        _activeDragger.BringIntoView();
        InvalidateArrange();
    }

    private void DragUpDown(Vector vector, ref TableSize newSize)
    {
        if (_matrixSizeChanged)
        {
            if (_rowAdded)
            {
                if (vector.Y > -_rowRemoveThreshold)
                {
                    _matrixSizeChanged = false;
                }
                else
                {
                    if (vector.Y < _positionBeforeSizeChanged.Y - _activeDragger.DragStartPoint.Y)
                    {
                        RemoveRow(ref newSize);
                    }
                }
            }
            else if (vector.Y < _rowAddThreshold)
            {
                _matrixSizeChanged = false;
            }
            else
            {
                if (vector.Y > _positionBeforeSizeChanged.Y - _activeDragger.DragStartPoint.Y)
                {
                    AddRow(ref newSize);
                }
            }
        }
        if (_matrixSizeChanged)
        {
            return;
        }
        if (vector.Y > _rowAddThreshold)
        {
            AddRow(ref newSize);
        }
        else if (vector.Y < -_rowRemoveThreshold)
        {
            RemoveRow(ref newSize);
        }
    }

    private void AddRow(ref TableSize newSize)
    {
        if (newSize.Rows + MatrixFormat.Offset.Row >= VisualMatrix.OriginalSize.Rows)
        {
            return;
        }
        ++newSize.Rows;
        _rowAdded = true;
    }

    private void RemoveRow(ref TableSize newSize)
    {
        if (newSize.Rows <= 0)
        {
            return;
        }
        if (newSize.Rows > VisualMatrix.OriginalSize.Rows)
        {
            newSize.Rows = VisualMatrix.OriginalSize.Rows - 1;
        }
        else
        {
            --newSize.Rows;
        }
        _rowAdded = false;
    }

    private void DragLeftRight(Vector vector, ref TableSize newSize)
    {
        if (_matrixSizeChanged)
        {
            if (_columnAdded)
            {
                if (vector.X > -_columnRemoveThreshold)
                {
                    _matrixSizeChanged = false;
                }
                else
                {
                    if (vector.X < _positionBeforeSizeChanged.X - _activeDragger.DragStartPoint.X)
                    {
                        RemoveColumn(ref newSize);
                    }
                }
            }
            else if (vector.X < _columnAddThreshold)
            {
                _matrixSizeChanged = false;
            }
            else
            {
                if (vector.X > _positionBeforeSizeChanged.X - _activeDragger.DragStartPoint.X)
                {
                    AddColumn(ref newSize);
                }
            }
        }
        if (_matrixSizeChanged)
        {
            return;
        }
        if (vector.X > _columnAddThreshold)
        {
            AddColumn(ref newSize);
        }
        else if (vector.X < -_columnRemoveThreshold)
        {
            RemoveColumn(ref newSize);
        }
    }

    private void AddColumn(ref TableSize newSize)
    {
        if (newSize.Columns + MatrixFormat.Offset.Column >= VisualMatrix.OriginalSize.Columns)
        {
            return;
        }
        ++newSize.Columns;
        _columnAdded = true;
    }

    private void RemoveColumn(ref TableSize newSize)
    {
        if (newSize.Columns <= 0)
        {
            return;
        }
        if (newSize.Columns > VisualMatrix.OriginalSize.Columns)
        {
            newSize.Columns = VisualMatrix.OriginalSize.Columns - 1;
        }
        else
        {
            --newSize.Columns;
        }
        _columnAdded = false;
    }

    private void HandleVisualMatrixChanged(VisualMatrixNode oldMatrix, VisualMatrixNode newMatrix)
    {
        if (oldMatrix != null && oldMatrix.ResizeAdorner == this)
        {
            oldMatrix.ResizeAdorner = null;
        }
        DebugTools.DevAssert(newMatrix == VisualMatrix, null);
        if (VisualMatrix != null)
        {
            VisualMatrix.ResizeAdorner = null;
        }
        MatrixFormat = _eqControl.GetFormatForVisualMatrix(VisualMatrix);
        MatrixPathFromRoot = _eqControl.GetMatrixPathFromRoot(VisualMatrix);
        RightDragger.DraggedElement = VisualMatrix;
        DownDragger.DraggedElement = VisualMatrix;
        DownRightDragger.DraggedElement = VisualMatrix;
        if (_activeDragger != null && !VisualMatrix.IsMeasureValid)
        {
            WpfUtils.DoEvents(((DispatcherObject)VisualMatrix).Dispatcher, (DispatcherPriority)4);
        }
        SetRightBracketSize();
        CalculateThresholds();
        ResetDraggingStartPoint();
    }

    public override void Remove()
    {
        base.Remove();
        if (VisualMatrix != null && VisualMatrix.ResizeAdorner == this)
        {
            VisualMatrix.ResizeAdorner = null;
        }
    }

    private void SetRightBracketSize()
    {
        Size desiredSizeWithoutFences = VisualMatrix.DesiredSizeWithoutFences;
        _rightBracket.ContentSize = desiredSizeWithoutFences;
    }

    private void CalculateThresholds()
    {
        FormattedText formattedText = new FormattedText("0", CultureInfo.CurrentUICulture, VisualMatrix.FlowDirection, VisualMatrix.Font.FontTypeface, VisualMatrix.Font.FontSize, Brushes.Black);
        _rowAddThreshold = formattedText.Height;
        _rowRemoveThreshold = formattedText.Height;
        _columnAddThreshold = formattedText.Width;
        _columnRemoveThreshold = formattedText.Width;
        double rowSpacing = 0.0;
        double columnSpacing = 0.0;
        if (VisualMatrix.Children[0] is VisualMatrixContents visualMatrixContents)
        {
            _rowRemoveThreshold += visualMatrixContents.Margin.Bottom;
            _columnRemoveThreshold += visualMatrixContents.Margin.Right;
            rowSpacing = visualMatrixContents.RowSpacing;
            columnSpacing = visualMatrixContents.ColumnSpacing;
        }
        if (!(VisualMatrix.Cells[VisualMatrix.Cells.Count - 1] is VisualTextNode visualTextNode))
        {
            return;
        }
        FormattedText lastCellText = new FormattedText(visualTextNode.Text, CultureInfo.CurrentUICulture, VisualMatrix.FlowDirection, VisualMatrix.Font.FontTypeface, VisualMatrix.Font.FontSize, Brushes.Black);
        if (MatrixFormat.Size.Rows < VisualMatrix.OriginalSize.Rows)
        {
            _rowRemoveThreshold += lastCellText.Height + rowSpacing;
        }
        if (MatrixFormat.Size.Columns < VisualMatrix.OriginalSize.Columns)
        {
            _columnRemoveThreshold += lastCellText.Width + columnSpacing;
        }
    }

    private void ResetDraggingStartPoint()
    {
        if (_activeDragger != null)
        {
            try
            {
                Point point = VisualMatrix.TransformToAncestor(_activeDragger.ReferenceElement as Visual).Transform(new Point(VisualMatrix.ActualWidth, VisualMatrix.ActualHeight));
                _activeDragger.ResetDrag(point);
            }
            catch (InvalidOperationException)
            {
            }
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked with three shapes: the source-shaped body preserves the guards and catch but Roslyn numbers the try return temp after the Point position and gives it slot 5 instead of Mathcad's slot 4; removing the named x temporary restores instruction count but leaves Size/Point slots reversed. Declaring a Size result after the early guards cannot be used by them (CS0841), while declaring it before them allocates it ahead of the fence locals. Mathcad stores the try return temp before the position local.")]
    protected override Size ArrangeOverride(Size finalSize) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }
        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire.Controls.EquationControl;component/controladorners/matrixresizeadorner.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    void IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
        case 1:
            ((MatrixResizeAdorner)target).AddHandler(VisualDragger.DragStartEvent, new MouseEventHandler(Dragger_DragStart));
            ((MatrixResizeAdorner)target).AddHandler(VisualDragger.DragEndEvent, new RoutedEventHandler(Dragger_DragEnd));
            ((MatrixResizeAdorner)target).AddHandler(VisualDragger.DragEvent, new VisualDragger.DragHandler(Dragger_Drag));
            break;
        case 2:
            RightDragger = (VisualDragger)target;
            break;
        case 3:
            BeginFadeinRightDragger = (BeginStoryboard)target;
            break;
        case 4:
            BeginFadeoutRightDragger = (BeginStoryboard)target;
            break;
        case 5:
            DownDragger = (VisualDragger)target;
            break;
        case 6:
            BeginFadeinDownDragger = (BeginStoryboard)target;
            break;
        case 7:
            BeginFadeoutDownDragger = (BeginStoryboard)target;
            break;
        case 8:
            DownRightDragger = (VisualDragger)target;
            break;
        case 9:
            BeginFadeinDraggers = (BeginStoryboard)target;
            break;
        case 10:
            BeginFadeoutDraggers = (BeginStoryboard)target;
            break;
        default:
            _contentLoaded = true;
            break;
        }
    }

}

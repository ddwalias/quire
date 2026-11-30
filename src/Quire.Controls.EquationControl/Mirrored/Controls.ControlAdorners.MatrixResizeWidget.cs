using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Quire.Controls.ControlAdorners;

[global::Quire.Mirror.MirrorOf("Ptc.Controls.ControlAdorners.MatrixResizeWidget, Ptc.Controls.EquationControl")]
public partial class MatrixResizeWidget : global::System.Windows.Controls.UserControl, global::System.IDisposable, global::System.Windows.Markup.IComponentConnector
{
    public const double OuterGrabAreaSize = 20d;
    private const double MaxWidgetSize = 100d;
    private const double MinimalSize = 10d;
    public bool GotKeyPressEvent { get; private set; }
    private readonly global::Quire.Controls.EquationControl _eqControl;
    public static readonly global::System.Windows.DependencyProperty MatrixFormatProperty = global::System.Windows.DependencyProperty.Register("MatrixFormat", typeof(global::Quire.Controls.Core.MatrixFormat), typeof(MatrixResizeWidget), new global::System.Windows.PropertyMetadata((global::System.Windows.PropertyChangedCallback)MatrixFormatChanged));
    public static readonly global::System.Windows.DependencyProperty TotalSizeProperty = global::System.Windows.DependencyProperty.Register("TotalSize", typeof(global::Quire.TableSize), typeof(MatrixResizeWidget), new global::System.Windows.PropertyMetadata((global::System.Windows.PropertyChangedCallback)TotalSizeChanged));

    internal MatrixResizeWidget(global::Quire.Controls.EquationControl eqControl, global::Quire.Controls.Internal.VisualMatrixNode visualMatrix)
    {
        InitializeComponent();
        _eqControl = eqControl;
        AddHandler(global::Quire.Controls.Core.VisualDragger.DragStartEvent, new RoutedEventHandler(HandleDragStart));
        AddHandler(global::Quire.Controls.Core.VisualDragger.DragEndEvent, new RoutedEventHandler(HandleDragEnd));
    }

    internal static global::System.Windows.Controls.Primitives.Popup CreatePopup(global::Quire.Controls.EquationControl eqControl, global::Quire.Controls.Internal.VisualMatrixNode visualMatrix)
    {
        eqControl.StartResizingMatrix(visualMatrix);
        global::Quire.Controls.Core.MatrixFormat formatForVisualMatrix = eqControl.GetFormatForVisualMatrix(visualMatrix);
        global::Quire.TableSize originalSize = visualMatrix.OriginalSize;
        MatrixResizeWidget widget = new MatrixResizeWidget(eqControl, visualMatrix)
        {
            MatrixFormat = formatForVisualMatrix,
            TotalSize = originalSize
        };
        global::Quire.TableCoordinate? errorCell = visualMatrix.ErrorCell;
        if (errorCell.HasValue)
        {
            widget.ErrorIndicatorVisible = Visibility.Visible;
            widget.XErrorIndicator = widget.OuterMatrixWidth / widget.TotalSize.Columns * (errorCell.Value.Column + 0.5);
            widget.YErrorIndicator = widget.OuterMatrixHeight / widget.TotalSize.Rows * (errorCell.Value.Row + 0.5);
        }

        global::System.Windows.Controls.Primitives.Popup popup = new()
        {
            StaysOpen = false,
            PopupAnimation = global::System.Windows.Controls.Primitives.PopupAnimation.Fade,
            Placement = global::System.Windows.Controls.Primitives.PlacementMode.MousePoint,
            AllowsTransparency = true,
            Child = widget
        };
        widget.Focusable = true;
        popup.Opened += (object? obj, EventArgs e2) =>
        {
            widget.Focus();
        };
        popup.Closed += MatrixWidgetPopupClosed;
        widget.KeyDown += (object sender, KeyEventArgs args) =>
        {
            popup.IsOpen = false;
            widget.GotKeyPressEvent = true;
        };
        popup.IsOpen = true;
        return popup;
    }

    public static readonly global::System.Windows.DependencyProperty InnerMatrixMarginProperty = global::System.Windows.DependencyProperty.Register("InnerMatrixMargin", typeof(global::System.Windows.Thickness), typeof(MatrixResizeWidget), new global::System.Windows.PropertyMetadata((global::System.Windows.PropertyChangedCallback)InnerMatrixMarginChanged));
    public static readonly global::System.Windows.DependencyProperty OuterMatrixWidthProperty = global::System.Windows.DependencyProperty.Register("OuterMatrixWidth", typeof(double), typeof(MatrixResizeWidget), new global::System.Windows.PropertyMetadata((object)10d, (global::System.Windows.PropertyChangedCallback)Ignore, (global::System.Windows.CoerceValueCallback)NotLessThanMinimalSize));
    public static readonly global::System.Windows.DependencyProperty OuterMatrixHeightProperty = global::System.Windows.DependencyProperty.Register("OuterMatrixHeight", typeof(double), typeof(MatrixResizeWidget), new global::System.Windows.PropertyMetadata((object)10d, (global::System.Windows.PropertyChangedCallback)Ignore, (global::System.Windows.CoerceValueCallback)NotLessThanMinimalSize));
    public static readonly global::System.Windows.DependencyProperty DisplayedOffsetProperty = global::System.Windows.DependencyProperty.Register("DisplayedOffset", typeof(global::Quire.TableCoordinate), typeof(MatrixResizeWidget));
    public static readonly global::System.Windows.DependencyProperty ErrorIndicatorVisibleProperty = global::System.Windows.DependencyProperty.Register("ErrorIndicatorVisible", typeof(Visibility), typeof(MatrixResizeWidget), new global::System.Windows.PropertyMetadata((object)Visibility.Hidden));
    public static readonly global::System.Windows.DependencyProperty XErrorIndicatorProperty = global::System.Windows.DependencyProperty.Register("XErrorIndicator", typeof(double), typeof(MatrixResizeWidget), new global::System.Windows.PropertyMetadata((object)0d));
    public static readonly global::System.Windows.DependencyProperty YErrorIndicatorProperty = global::System.Windows.DependencyProperty.Register("YErrorIndicator", typeof(double), typeof(MatrixResizeWidget), new global::System.Windows.PropertyMetadata((object)0d));
    internal MatrixResizeWidget TheControl;
    internal Border OuterBorder;
    internal Border InnerBorder;
    internal Button ExitButton;
    private bool _contentLoaded;

    private bool _isDragging;
    private global::Quire.Undo.CommandScope _commandScope;

    private static void MatrixWidgetPopupClosed(object sender, global::System.EventArgs e)
    {
        global::System.Windows.Controls.Primitives.Popup popup = sender as global::System.Windows.Controls.Primitives.Popup;
        if (popup == null)
        {
            return;
        }
        else
        {
            MatrixResizeWidget child = popup.Child as MatrixResizeWidget;
            if (child != null)
            {
                global::Quire.Controls.EquationControl eqControl = child._eqControl;
                if (eqControl != null)
                {
                    eqControl.StopResizingMatrix();
                    if (child.GotKeyPressEvent)
                    {
                        eqControl.Activate(isActive: true);
                    }
                }

                child.Dispose();
            }
        }
    }

    private static void MatrixFormatChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs e)
    {
        MatrixResizeWidget matrixResizeWidget = (MatrixResizeWidget)(object)d;
        global::Quire.Controls.Core.MatrixFormat matrixFormat = (global::Quire.Controls.Core.MatrixFormat)e.OldValue;
        global::Quire.Controls.Core.MatrixFormat matrixFormat2 = (global::Quire.Controls.Core.MatrixFormat)e.NewValue;
        if (matrixFormat != null)
        {
            global::Quire.Controls.Core.MatrixFormat matrixFormat3 = e.OldValue as global::Quire.Controls.Core.MatrixFormat;
            if (matrixFormat3 != null)
            {
                matrixFormat3.FormatChanged -= matrixResizeWidget.HandleMatrixFormatChanged;
            }
        }

        if (matrixFormat2 != null)
        {
            global::Quire.Controls.Core.MatrixFormat matrixFormat4 = e.NewValue as global::Quire.Controls.Core.MatrixFormat;
            if (matrixFormat4 != null)
            {
                matrixFormat4.FormatChanged += matrixResizeWidget.HandleMatrixFormatChanged;
            }

            matrixResizeWidget.CalulateDisplayedOffset();
        }
    }

    private void HandleMatrixFormatChanged(string propertyName, object newValue)
    {
        if (propertyName != "Offset" && propertyName != "Size")
        {
            return;
        }

        if (!_isDragging)
        {
            CalculateInnerMatrixMargin();
        }

        CalulateDisplayedOffset();
    }

    public global::Quire.Controls.Core.MatrixFormat MatrixFormat
    {
        get => (global::Quire.Controls.Core.MatrixFormat)GetValue(MatrixFormatProperty);
        set => SetValue(MatrixFormatProperty, value);
    }

    private static void TotalSizeChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs e)
    {
        MatrixResizeWidget matrixResizeWidget = (MatrixResizeWidget)(object)d;
        matrixResizeWidget.SetHeightWidth();
        matrixResizeWidget.CalculateInnerMatrixMargin();
    }

    public global::Quire.TableSize TotalSize
    {
        get => (global::Quire.TableSize)GetValue(TotalSizeProperty);
        set => SetValue(TotalSizeProperty, value);
    }

    private static void InnerMatrixMarginChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs e)
    {
        ((MatrixResizeWidget)(object)d).UpdateMatrixFormat();
    }

    public Thickness InnerMatrixMargin
    {
        get => (Thickness)GetValue(InnerMatrixMarginProperty);
        set => SetValue(InnerMatrixMarginProperty, value);
    }

    private static object NotLessThanMinimalSize(global::System.Windows.DependencyObject d, object basevalue)
    {
        double value = (double)basevalue;
        return value < MinimalSize ? MinimalSize : value;
    }

    private static void Ignore(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs e)
    {
    }

    public double OuterMatrixWidth
    {
        get => (double)GetValue(OuterMatrixWidthProperty);
        set => SetValue(OuterMatrixWidthProperty, value);
    }

    public double OuterMatrixHeight
    {
        get => (double)GetValue(OuterMatrixHeightProperty);
        set => SetValue(OuterMatrixHeightProperty, value);
    }

    public global::Quire.TableCoordinate DisplayedOffset
    {
        get => (global::Quire.TableCoordinate)GetValue(DisplayedOffsetProperty);
        set => SetValue(DisplayedOffsetProperty, value);
    }

    public Visibility ErrorIndicatorVisible
    {
        get => (Visibility)GetValue(ErrorIndicatorVisibleProperty);
        set => SetValue(ErrorIndicatorVisibleProperty, value);
    }

    public double XErrorIndicator
    {
        get => (double)GetValue(XErrorIndicatorProperty);
        set => SetValue(XErrorIndicatorProperty, value);
    }

    public double YErrorIndicator
    {
        get => (double)GetValue(YErrorIndicatorProperty);
        set => SetValue(YErrorIndicatorProperty, value);
    }

    private void CalculateInnerMatrixMargin()
    {
        global::Quire.Controls.Core.MatrixFormat formatAdjustedForActualMatrixSize = global::Quire.Controls.Core.MatrixFormat.GetFormatAdjustedForActualMatrixSize(TotalSize, MatrixFormat);
        formatAdjustedForActualMatrixSize.ShowIndices = false;
        int bottomRowCount = TotalSize.Rows - formatAdjustedForActualMatrixSize.Offset.Row - formatAdjustedForActualMatrixSize.Size.Rows;
        int rightColumnCount = TotalSize.Columns - formatAdjustedForActualMatrixSize.Offset.Column - formatAdjustedForActualMatrixSize.Size.Columns;
        double left = formatAdjustedForActualMatrixSize.Offset.Column * CellStep;
        double top = formatAdjustedForActualMatrixSize.Offset.Row * CellStep;
        double right = rightColumnCount * CellStep;
        double bottom = bottomRowCount * CellStep;
        InnerMatrixMargin = new Thickness(left, top, right, bottom);
    }

    private void UpdateMatrixFormat()
    {
        if (!_isDragging)
        {
            return;
        }

        int columnOffset = (int)(InnerMatrixMargin.Left / CellStep);
        columnOffset = global::System.Math.Min(global::System.Math.Max(columnOffset, 0), TotalSize.Columns - 1);
        int rowOffset = (int)(InnerMatrixMargin.Top / CellStep);
        rowOffset = global::System.Math.Min(global::System.Math.Max(rowOffset, 0), TotalSize.Rows - 1);
        global::Quire.TableCoordinate tableCoordinate = new TableCoordinate(rowOffset, columnOffset);
        int rowCount = TotalSize.Rows - (int)((InnerMatrixMargin.Bottom + InnerMatrixMargin.Top) / CellStep);
        rowCount = global::System.Math.Min(global::System.Math.Max(1, rowCount), TotalSize.Rows - tableCoordinate.Row);
        int columnCount = TotalSize.Columns - (int)((InnerMatrixMargin.Right + InnerMatrixMargin.Left) / CellStep);
        columnCount = global::System.Math.Min(global::System.Math.Max(1, columnCount), TotalSize.Columns - tableCoordinate.Column);
        global::Quire.TableSize tableSize = new TableSize(rowCount, columnCount);
        global::Quire.Controls.Core.MatrixFormat.SetMatrixFormatFieldCommand.Execute(new global::Quire.Controls.Core.SetPropertyValueCommandParameter(MatrixFormat, "Size", tableSize), _eqControl);
        global::Quire.Controls.Core.MatrixFormat.SetMatrixFormatFieldCommand.Execute(new global::Quire.Controls.Core.SetPropertyValueCommandParameter(MatrixFormat, "Offset", tableCoordinate), _eqControl);
    }

    private double CellStep => 100d / global::System.Math.Max(TotalSize.Columns, TotalSize.Rows);

    private void SetHeightWidth()
    {
        if (TotalSize.Rows > TotalSize.Columns)
        {
            if (TotalSize.Rows > 0)
            {
                OuterMatrixWidth = 100d * TotalSize.Columns / TotalSize.Rows;
            }
            else
            {
                OuterMatrixWidth = 100d;
            }

            OuterMatrixHeight = 100d;
        }
        else
        {
            if (TotalSize.Columns > 0)
            {
                OuterMatrixHeight = 100d * TotalSize.Rows / TotalSize.Columns;
            }
            else
            {
                OuterMatrixHeight = 100d;
            }

            OuterMatrixWidth = 100d;
        }
    }

    private void HandleDragStart(object sender, RoutedEventArgs e)
    {
        _isDragging = true;
        global::Quire.DebugTools.DevAssert(_commandScope == null, null);
        _commandScope = new global::Quire.Undo.CommandScope("DragStart");
    }

    private void HandleDragEnd(object sender, RoutedEventArgs e)
    {
        _isDragging = false;
        CalculateInnerMatrixMargin();
        _commandScope.Dispose();
        _commandScope = null;
    }

    private void CalulateDisplayedOffset()
    {
        DisplayedOffset = new global::Quire.TableCoordinate(MatrixFormat.Offset.Row + MatrixFormat.Origin, MatrixFormat.Offset.Column + MatrixFormat.Origin);
    }

    public void Dispose()
    {
        MatrixFormat.FormatChanged -= HandleMatrixFormatChanged;
    }
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }
        _contentLoaded = true;
        global::System.Uri resourceLocator = new global::System.Uri("/<self>;component/controladorners/matrixresizewidget.xaml", global::System.UriKind.Relative);
        global::System.Windows.Application.LoadComponent(this, resourceLocator);
    }
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                TheControl = (global::Quire.Controls.ControlAdorners.MatrixResizeWidget)target;
                break;
            case 2:
                OuterBorder = (global::System.Windows.Controls.Border)target;
                break;
            case 3:
                InnerBorder = (global::System.Windows.Controls.Border)target;
                break;
            case 4:
                ExitButton = (global::System.Windows.Controls.Button)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }

}

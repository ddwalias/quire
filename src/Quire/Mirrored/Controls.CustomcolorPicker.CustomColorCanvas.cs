using System;
using System.Windows.Markup;

using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Resources;
using System.Windows.Shapes;

namespace Quire.Controls.CustomcolorPicker;

public partial class CustomColorCanvas
{
    private const double CursorKeyboardYoffset = 17d;

    private double _cursorKeyboardScaleX = 0.15;

    private double _cursorKeyboardScaleY = -0.15;

    private const int TargetScreenSizeHorizontal = 1920;

    private const int TargetScreenSizeVertical = 1050;

    private StreamResourceInfo cursorMouseStreamInfo;

    private Cursor cursorMouse;

    private const double MaxDegrees = 360d;

    private const double MaxPresent = 100d;

    public double Saturation
    {
        get
        {
            return (double)GetValue(SaturationProperty);
        }
        set
        {
            SetValue(SaturationProperty, value);
        }
    }

    public double Hue
    {
        get
        {
            return (double)GetValue(HueProperty);
        }
        set
        {
            SetValue(HueProperty, value);
        }
    }

    public UIElement Canvas => canvas;

    public event PropertyChangedEventHandler PropertyChanged;

    public void Dispose()
    {
        cursorMouse.Dispose();
        cursorMouseStreamInfo.Stream?.Dispose();
    }

    private void Canvas_OnMouseUp(object sender, MouseButtonEventArgs e)
    {
        Cursor = Cursors.Arrow;
        if (Keyboard.FocusedElement == sender)
        {
            cursorKeyboard.Visibility = Visibility.Visible;
        }
        else
        {
            Keyboard.Focus(Canvas);
        }
    }

    private void Canvas_OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Up || e.Key == Key.Down || e.Key == Key.Left || e.Key == Key.Right)
        {
            HandleArrowKeys(e);
        }
    }

    private void Canvas_OnMouseEnter(object sender, MouseEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            Cursor = cursorMouse;
            cursorKeyboard.Visibility = Visibility.Hidden;
        }
    }

    public static readonly DependencyProperty SaturationProperty = DependencyProperty.Register("Saturation", typeof(double), typeof(CustomColorCanvas), new PropertyMetadata((PropertyChangedCallback)OnHslChanged));

    public static readonly DependencyProperty HueProperty = DependencyProperty.Register("Hue", typeof(double), typeof(CustomColorCanvas), new PropertyMetadata((PropertyChangedCallback)OnHslChanged));

    public CustomColorCanvas()
    {
        InitializeComponent();
        cursorKeyboard.RenderTransform = new ScaleTransform(_cursorKeyboardScaleX * SystemParameters.PrimaryScreenWidth / TargetScreenSizeHorizontal, _cursorKeyboardScaleY * SystemParameters.WorkArea.Height / TargetScreenSizeVertical);
        cursorMouseStreamInfo = Application.GetResourceStream(new Uri("pack://application:,,,/Quire;component/images/cursors/color_picker_extended_angle.cur"));
        cursorMouse = new Cursor(cursorMouseStreamInfo.Stream);
    }

    ~CustomColorCanvas()
    {
        Dispose();
    }

    static CustomColorCanvas()
    {
    }

    private static void OnHslChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
    {
        double left = ((CustomColorCanvas)target).ActualWidth * ((CustomColorCanvas)target).Hue / MaxDegrees;
        double top = ((CustomColorCanvas)target).ActualHeight - ((CustomColorCanvas)target).ActualHeight * ((CustomColorCanvas)target).Saturation / MaxPresent;
        ((CustomColorCanvas)target).cursorKeyboard.Margin = new Thickness(left, top + CursorKeyboardYoffset * SystemParameters.WorkArea.Height / TargetScreenSizeVertical, 0.0, 0.0);
    }

    private void Canvas_OnMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            Hue = e.GetPosition(this).X / ActualWidth * MaxDegrees;
            Saturation = (1.0 - e.GetPosition(this).Y / ActualHeight) * MaxPresent;
        }
    }

    private void Canvas_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        cursorKeyboard.Visibility = Visibility.Hidden;
        Cursor = cursorMouse;
        Hue = e.GetPosition(this).X / ActualWidth * MaxDegrees;
        Saturation = (1.0 - e.GetPosition(this).Y / ActualHeight) * MaxPresent;
    }

    private void HandleArrowKeys(KeyEventArgs e)
    {
        double x = ActualWidth * Hue / MaxDegrees;
        double y = ActualHeight - ActualHeight * Saturation / MaxPresent;
        Key key = e.Key;
        switch (key)
        {
            case Key.Left:
                x--;
                if (x < 0.0)
                {
                    x = 0.0;
                }
                break;
            case Key.Right:
                x++;
                if (x > ActualWidth - 0.5)
                {
                    x = ActualWidth - 0.5;
                }
                break;
            case Key.Up:
                y--;
                if (y < 0.0)
                {
                    y = 0.0;
                }
                break;
            case Key.Down:
                y++;
                if (y > ActualHeight)
                {
                    y = ActualHeight;
                }
                break;
        }
        if (x >= 0.0 && x <= ActualWidth && y >= 0.0 && y <= ActualHeight)
        {
            Hue = x * MaxDegrees / ActualWidth;
            Saturation = (ActualHeight - y) * MaxPresent / ActualHeight;
        }
        cursorKeyboard.Margin = new Thickness(x, y + CursorKeyboardYoffset * SystemParameters.WorkArea.Height / TargetScreenSizeVertical, 0.0, 0.0);
        e.Handled = true;
    }

    private void Canvas_OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        double left = ActualWidth * Hue / MaxDegrees;
        double top = ActualHeight - ActualHeight * Saturation / MaxPresent;
        cursorKeyboard.Margin = new Thickness(left, top + CursorKeyboardYoffset * SystemParameters.WorkArea.Height / TargetScreenSizeVertical, 0.0, 0.0);
    }

    private void Canvas_OnGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        double left = ActualWidth * Hue / MaxDegrees;
        double top = ActualHeight - ActualHeight * Saturation / MaxPresent;
        cursorKeyboard.Margin = new Thickness(left, top + CursorKeyboardYoffset * SystemParameters.WorkArea.Height / TargetScreenSizeVertical, 0.0, 0.0);
        cursorKeyboard.Visibility = Visibility.Visible;
    }

    internal CustomColorCanvas customColorCanvas;

    internal Canvas canvas;

    internal Path cursorKeyboard;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/controls/customcolorpicker/customcolorcanvas.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                customColorCanvas = (CustomColorCanvas)target;
                break;
            case 2:
                canvas = (Canvas)target;
                canvas.MouseMove += Canvas_OnMouseMove;
                canvas.MouseUp += Canvas_OnMouseUp;
                canvas.MouseLeftButtonDown += Canvas_OnMouseLeftButtonDown;
                canvas.PreviewKeyDown += Canvas_OnPreviewKeyDown;
                canvas.MouseEnter += Canvas_OnMouseEnter;
                canvas.GotKeyboardFocus += Canvas_OnGotKeyboardFocus;
                canvas.SizeChanged += Canvas_OnSizeChanged;
                break;
            case 3:
                cursorKeyboard = (Path)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}

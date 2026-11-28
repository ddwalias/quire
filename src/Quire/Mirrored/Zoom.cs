using System.ComponentModel;
using System.Windows.Markup;

#nullable disable

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Quire;

public partial class Zoom
{
    private const double DefaultZoomValue = 1.3d;

    public double ZoomValue
    {
        get
        {
            return (double)GetValue(ZoomValueProperty);
        }
        set
        {
            SetValue(ZoomValueProperty, Math.Max(MinZoomValue, Math.Min(MaxZoomValue, value)));
        }
    }

    private double MinZoomValue
    {
        get
        {
            if (slider == null)
            {
                return 0.125;
            }

            return SliderValueToZoom(slider.Minimum, slider.Minimum);
        }
    }

    private double MaxZoomValue
    {
        get
        {
            if (slider == null)
            {
                return 8.0;
            }

            return SliderValueToZoom(slider.Maximum, slider.Minimum);
        }
    }

    private void BindCommands()
    {
        CommandBindings.Add(new CommandBinding(ApplyZoomCommand, ChangeZoom));
    }

    public void ChangeZoomBySteps(int steps)
    {
        ZoomValue += (double)steps * slider.SmallChange;
    }

    private void ChangeZoom(object sender, ExecutedRoutedEventArgs e)
    {
        int num = (int)Math.Round(ZoomValue * 100.0);
        int stepPercent = (int)Math.Round(slider.SmallChange * 100.0);
        if (e.Parameter as ZoomType? == ZoomType.ZoomIn)
        {
            ZoomValue = num % stepPercent == 0 ? ZoomValue + slider.SmallChange : ZoomValue + slider.SmallChange - ZoomValue % slider.SmallChange;
        }
        else if (e.Parameter as ZoomType? == ZoomType.ZoomOut)
        {
            ZoomValue = num % stepPercent == 0 ? ZoomValue - slider.SmallChange : ZoomValue - ZoomValue % slider.SmallChange;
        }
        else
        {
            DebugTools.FailAssertion(null, Array.Empty<object>());
        }
    }

    private void slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        double num = SliderValueToZoom(e.NewValue, ((Slider)sender).Minimum);
        if (ZoomValue != num)
        {
            ZoomValue = num;
        }
    }

    private void slider_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        ZoomValue = DefaultZoomValue;
    }

    private static double SliderValueToZoom(double sliderValue, double minSliderValue)
    {
        return Math.Pow(-minSliderValue, -sliderValue / minSliderValue);
    }

    private static double ZoomToSliderValue(double zoom, double minSliderValue)
    {
        return -Math.Log(zoom, -minSliderValue) * minSliderValue;
    }

    private void DecreaseZoomLarge(object sender, RoutedEventArgs e)
    {
        ZoomValue -= slider.LargeChange;
    }

    private void IncreaseZoomLarge(object sender, RoutedEventArgs e)
    {
        ZoomValue += slider.LargeChange;
    }

    public static readonly RoutedUICommand ApplyZoomCommand = NavigationCommands.IncreaseZoom;

    public static readonly DependencyProperty ZoomValueProperty = DependencyProperty.Register("ZoomValue", typeof(double), typeof(Zoom), (PropertyMetadata)new FrameworkPropertyMetadata(1.3, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, HandleZoomValueChange));

    public Zoom()
    {
        BindCommands();
        InitializeComponent();
    }

    static Zoom()
    {
    }

    private static void HandleZoomValueChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not Zoom zoom)
        {
            return;
        }

        double zoomValue = (double)e.NewValue;
        if (zoom.displayedValue != null)
        {
            double percent = zoomValue * 100.0;
            string text = percent.ToString("F0") + "%";
            _ = zoom.slider.Value + "x";
            zoom.displayedValue.Text = text;
        }

        double sliderValue = ZoomToSliderValue(zoomValue, zoom.slider.Minimum);
        if (zoom.slider.Value != sliderValue)
        {
            zoom.slider.ValueChanged -= zoom.slider_ValueChanged;
            zoom.slider.Value = sliderValue;
            zoom.slider.ValueChanged += zoom.slider_ValueChanged;
        }
    }

    internal TextBlock displayedValue;

    internal RepeatButton decreaseZoomButton;

    internal Slider slider;

    internal RepeatButton increaseZoomButton;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/statusbarcontrols/zoom.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 5:
                displayedValue = (TextBlock)target;
                break;
            case 6:
                decreaseZoomButton = (RepeatButton)target;
                break;
            case 7:
                slider = (Slider)target;
                slider.ValueChanged += slider_ValueChanged;
                slider.MouseDoubleClick += slider_MouseDoubleClick;
                break;
            case 8:
                increaseZoomButton = (RepeatButton)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IStyleConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                ((RepeatButton)target).Click += DecreaseZoomLarge;
                break;
            case 2:
                ((RepeatButton)target).Click += IncreaseZoomLarge;
                break;
            case 3:
                ((RepeatButton)target).Click += DecreaseZoomLarge;
                break;
            case 4:
                ((RepeatButton)target).Click += IncreaseZoomLarge;
                break;
        }
    }
}

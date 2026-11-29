using System.ComponentModel;
using System;
using System.Windows.Markup;
using System.Windows.Shapes;
using Quire.DevComponents.WpfRibbon;

using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Quire.Controls.CustomcolorPicker;

namespace Quire.Controls;

public partial class CustomColorPicker
{
    private const int SliderDrawingOffset = 5;

    private CustomColorPickerViewModel _dataContext;

    private readonly HashSet<ValidationError> _activeErrors = new HashSet<ValidationError>();

    private void RgbTextBox_OnKeyDownText(object sender, KeyEventArgs e)
    {
        if (((TextBox)sender).Tag is Slider sender2 && ((int)e.Key == 26 || (int)e.Key == 24))
        {
            Slider_OnKeyDown(sender2, e);
        }
    }

    private void Slider_OnKeyDown(object sender, KeyEventArgs e)
    {
        if (sender is Slider slider)
        {
            double num = slider.Value;
            if ((int)e.Key == 26 || (int)e.Key == 25)
            {
                num++;
            }
            else if ((int)e.Key == 24 || (int)e.Key == 23)
            {
                num--;
            }
            if (num > slider.Maximum)
            {
                num = slider.Maximum;
            }
            else if (num < slider.Minimum)
            {
                num = slider.Minimum;
            }
            slider.Value = num;
        }
    }

    private void ResetBtn_OnClick(object sender, RoutedEventArgs e)
    {
        _dataContext.Reset();
    }

    private void CustomColorPicker_OnLoaded(object sender, RoutedEventArgs e)
    {
        Keyboard.Focus(colorMap.Canvas);
    }

    private void TextBox_OnError(object sender, ValidationErrorEventArgs e)
    {
        switch (e.Action)
        {
            case ValidationErrorEventAction.Added:
                _activeErrors.Add(e.Error);
                break;
            case ValidationErrorEventAction.Removed:
                _activeErrors.Remove(e.Error);
                break;
        }

        _dataContext.OkIsEnabled = _activeErrors.Count == 0;
    }

    public CustomColorPicker(object brush)
    {
        InitializeComponent();
        _dataContext = (CustomColorPickerViewModel)DataContext;
        _dataContext.Init(brush);
    }

    private void Slider_OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Grid { TemplatedParent: Slider slider } grid || grid.Children[0] is not Rectangle rectangle)
        {
            return;
        }

        double value = e.GetPosition(grid).X / rectangle.ActualWidth * slider.Maximum;
        if (slider.Orientation == Orientation.Vertical)
        {
            value = (rectangle.ActualHeight - e.GetPosition(grid).Y) / rectangle.ActualHeight * slider.Maximum + 5.0;
        }

        if (value > slider.Maximum)
        {
            value = slider.Maximum;
        }
        else if (value < slider.Minimum)
        {
            value = slider.Minimum;
        }

        slider.Value = value;
    }

    internal DockPanel mainDockPanel;

    internal TextBox tbNew;

    internal TextBox tbCurrent;

    internal ButtonEx ResetBtn;

    internal TextBox tbRed;

    internal Slider sliderRed;

    internal TextBox tbGreen;

    internal Slider sliderGreen;

    internal TextBox tbBlue;

    internal Slider sliderBlue;

    internal TextBox tbHue;

    internal Slider sliderHue;

    internal TextBox tbSat;

    internal Slider sliderSat;

    internal TextBox tbLum;

    internal Slider sliderLum;

    internal CustomColorCanvas colorMap;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/controls/customcolorpicker/customcolorpicker.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    internal Delegate _CreateDelegate(Type delegateType, string handler)
    {
        return Delegate.CreateDelegate(delegateType, this, handler);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                ((CustomColorPicker)target).Loaded += CustomColorPicker_OnLoaded;
                break;
            case 4:
                mainDockPanel = (DockPanel)target;
                break;
            case 5:
                tbNew = (TextBox)target;
                tbNew.AddHandler(Validation.ErrorEvent, new EventHandler<ValidationErrorEventArgs>(TextBox_OnError));
                break;
            case 6:
                tbCurrent = (TextBox)target;
                break;
            case 7:
                ResetBtn = (ButtonEx)target;
                ResetBtn.Click += ResetBtn_OnClick;
                break;
            case 8:
                tbRed = (TextBox)target;
                tbRed.PreviewKeyDown += RgbTextBox_OnKeyDownText;
                tbRed.AddHandler(Validation.ErrorEvent, new EventHandler<ValidationErrorEventArgs>(TextBox_OnError));
                break;
            case 9:
                sliderRed = (Slider)target;
                sliderRed.PreviewKeyDown += Slider_OnKeyDown;
                break;
            case 10:
                tbGreen = (TextBox)target;
                tbGreen.PreviewKeyDown += RgbTextBox_OnKeyDownText;
                tbGreen.AddHandler(Validation.ErrorEvent, new EventHandler<ValidationErrorEventArgs>(TextBox_OnError));
                break;
            case 11:
                sliderGreen = (Slider)target;
                sliderGreen.PreviewKeyDown += Slider_OnKeyDown;
                break;
            case 12:
                tbBlue = (TextBox)target;
                tbBlue.PreviewKeyDown += RgbTextBox_OnKeyDownText;
                tbBlue.AddHandler(Validation.ErrorEvent, new EventHandler<ValidationErrorEventArgs>(TextBox_OnError));
                break;
            case 13:
                sliderBlue = (Slider)target;
                sliderBlue.PreviewKeyDown += Slider_OnKeyDown;
                break;
            case 14:
                tbHue = (TextBox)target;
                tbHue.PreviewKeyDown += RgbTextBox_OnKeyDownText;
                tbHue.AddHandler(Validation.ErrorEvent, new EventHandler<ValidationErrorEventArgs>(TextBox_OnError));
                break;
            case 15:
                sliderHue = (Slider)target;
                sliderHue.PreviewKeyDown += Slider_OnKeyDown;
                break;
            case 16:
                tbSat = (TextBox)target;
                tbSat.PreviewKeyDown += RgbTextBox_OnKeyDownText;
                tbSat.AddHandler(Validation.ErrorEvent, new EventHandler<ValidationErrorEventArgs>(TextBox_OnError));
                break;
            case 17:
                sliderSat = (Slider)target;
                sliderSat.PreviewKeyDown += Slider_OnKeyDown;
                break;
            case 18:
                tbLum = (TextBox)target;
                tbLum.PreviewKeyDown += RgbTextBox_OnKeyDownText;
                tbLum.AddHandler(Validation.ErrorEvent, new EventHandler<ValidationErrorEventArgs>(TextBox_OnError));
                break;
            case 19:
                sliderLum = (Slider)target;
                sliderLum.PreviewKeyDown += Slider_OnKeyDown;
                break;
            case 20:
                ((Slider)target).PreviewKeyDown += Slider_OnKeyDown;
                break;
            case 21:
                colorMap = (CustomColorCanvas)target;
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
            case 2:
                ((Grid)target).MouseDown += Slider_OnMouseDown;
                break;
            case 3:
                ((Grid)target).MouseDown += Slider_OnMouseDown;
                break;
        }
    }
}

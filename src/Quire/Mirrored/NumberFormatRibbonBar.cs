#nullable disable
#pragma warning disable

using System.ComponentModel;

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;
using Quire.Controls.CustomNumericUpDown;

namespace Quire;

public partial class NumberFormatRibbonBar
{
    public NumberFormatRibbonBar()
    {
        InitializeComponent();
        Loaded += NumberFormatRibbonBarLoaded;
    }

    private double ThresholdMaxWidth;

    private void NumberFormatRibbonBarLoaded(object sender, RoutedEventArgs e)
    {
        UpdateThresholdSection(Uid);
    }

    private void UpdateThresholdSection(string uid)
    {
        if (uid == "Ribbon.Tab.Plots.FormatTickMarkValues")
        {
            ThresholdScrollView.Visibility = Visibility.Collapsed;
            ThresholdsSeparator.Visibility = Visibility.Collapsed;
        }
        else if (ThresholdMaxWidth.Equals(0.0))
        {
            AlignThresholdsWidthWithLargestWidth();
        }
    }

    private void AlignThresholdsWidthWithLargestWidth()
    {
        foreach (object child in ThresholdGrid.Children)
        {
            if (child is CustomNumericUpDown customNumericUpDown)
            {
                customNumericUpDown.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                if (customNumericUpDown.DesiredSize.Width > ThresholdMaxWidth)
                {
                    ThresholdMaxWidth = customNumericUpDown.DesiredSize.Width;
                }
            }
        }
        foreach (object child2 in ThresholdGrid.Children)
        {
            if (child2 is CustomNumericUpDown customNumericUpDown2)
            {
                customNumericUpDown2.Width = ThresholdMaxWidth;
            }
        }
    }

    internal NumberFormatRibbonBar numberFormatRibbonBar;

    internal DropDownSelector numberStyle;

    internal DropDownSelector radixStyle;

    internal ButtonDropDown moreDecimalPlaces;

    internal ButtonDropDown lessDecimalPlaces;

    internal DropDownSelector displayPrecision;

    internal ButtonEx showTrailingZeros;

    internal DropDownSelector complexStyle;

    internal ScrollViewer ThresholdScrollView;

    internal Grid ThresholdGrid;

    internal CustomNumericUpDown ComplexThresholdUpDown;

    internal CustomNumericUpDown ZeroThresholdUpDown;

    internal CustomNumericUpDown ExponentialThresholdUpDown;

    internal Image ThresholdsSeparator;

    internal ButtonEx Part_NumberFormatRibbonBar_ClearFormat;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/numberformatribbonbar.xaml", UriKind.Relative);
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
                numberFormatRibbonBar = (NumberFormatRibbonBar)target;
                break;
            case 2:
                numberStyle = (DropDownSelector)target;
                break;
            case 3:
                radixStyle = (DropDownSelector)target;
                break;
            case 4:
                moreDecimalPlaces = (ButtonDropDown)target;
                break;
            case 5:
                lessDecimalPlaces = (ButtonDropDown)target;
                break;
            case 6:
                displayPrecision = (DropDownSelector)target;
                break;
            case 7:
                showTrailingZeros = (ButtonEx)target;
                break;
            case 8:
                complexStyle = (DropDownSelector)target;
                break;
            case 9:
                ThresholdScrollView = (ScrollViewer)target;
                break;
            case 10:
                ThresholdGrid = (Grid)target;
                break;
            case 11:
                ComplexThresholdUpDown = (CustomNumericUpDown)target;
                break;
            case 12:
                ZeroThresholdUpDown = (CustomNumericUpDown)target;
                break;
            case 13:
                ExponentialThresholdUpDown = (CustomNumericUpDown)target;
                break;
            case 14:
                ThresholdsSeparator = (Image)target;
                break;
            case 15:
                Part_NumberFormatRibbonBar_ClearFormat = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}

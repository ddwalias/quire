#nullable disable
#pragma warning disable

using System.ComponentModel;
using Quire.DevComponents.WpfRibbon;

using System;
using System.Collections;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class LabelDropDown
{
    public static readonly DependencyProperty CurrentDisplayLabelProperty = DependencyProperty.Register(
        "CurrentDisplayLabel",
        typeof(object),
        typeof(LabelDropDown),
        new FrameworkPropertyMetadata(HandleCurrentValueChange));

    public static readonly DependencyProperty CurrentLabelProperty = DependencyProperty.Register(
        "CurrentLabel",
        typeof(object),
        typeof(LabelDropDown),
        new FrameworkPropertyMetadata(HandleCurrentValueChange));

    public object CurrentDisplayLabel
    {
        get => GetValue(CurrentDisplayLabelProperty);
        set => SetValue(CurrentDisplayLabelProperty, value);
    }

    public object CurrentLabel
    {
        get => GetValue(CurrentLabelProperty);
        set => SetValue(CurrentLabelProperty, value);
    }

    public LabelDropDown()
    {
        InitializeComponent();
        double num = -1.0;
        Size availableSize = new Size(double.PositiveInfinity, double.PositiveInfinity);
        foreach (object item in (IEnumerable)labelsDropDown.Items)
        {
            if (item is ButtonEx buttonEx)
            {
                buttonEx.Checked += HandleButtonExChecked;
                buttonEx.Measure(availableSize);
                double width = buttonEx.DesiredSize.Width;
                if (width > num)
                {
                    num = width;
                }
            }
        }
        labelsDropDown.MinWidth = num;
        UpdateDropdownHeader();
    }

    static LabelDropDown()
    {
    }

    private void UpdateDropdownHeader()
    {
        ButtonEx buttonEx = FindCheckedMenuItem();
        object obj = ((buttonEx != null && CurrentDisplayLabel != null) ? buttonEx.Header : " - ");
        if (CurrentLabel == null)
        {
            obj = string.Format("({0})", obj);
        }
        labelsDropDown.Header = obj;
    }

    private ButtonEx FindCheckedMenuItem()
    {
        foreach (UIElement item in (IEnumerable)labelsDropDown.Items)
        {
            if (item is ButtonEx buttonEx && "autoMenuItem" != buttonEx.Name && buttonEx.IsChecked)
            {
                return buttonEx;
            }
        }
        return null;
    }

    internal LabelDropDown labelsDropDown;

    internal ButtonEx autoMenuItem;

    private bool _contentLoaded;

    public LabelDropDown()
    {
        InitializeComponent();
        double maxWidth = -1.0;
        Size availableSize = new Size(double.PositiveInfinity, double.PositiveInfinity);

        foreach (object item in (IEnumerable)labelsDropDown.Items)
        {
            if (item is ButtonEx buttonEx)
            {
                buttonEx.Checked += HandleButtonExChecked;
                buttonEx.Measure(availableSize);
                double width = buttonEx.DesiredSize.Width;
                if (width > maxWidth)
                {
                    maxWidth = width;
                }
            }
        }

        labelsDropDown.MinWidth = maxWidth;
        UpdateDropdownHeader();
    }

    private void HandleButtonExChecked(object sender, RoutedEventArgs e)
    {
        UpdateDropdownHeader();
    }

    protected static void HandleCurrentValueChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is LabelDropDown labelDropDown)
        {
            labelDropDown.UpdateDropdownHeader();
        }
    }

    private void UpdateDropdownHeader()
    {
        ButtonEx checkedMenuItem = FindCheckedMenuItem();
        object header = checkedMenuItem != null && CurrentDisplayLabel != null
            ? checkedMenuItem.Header
            : " - ";

        if (CurrentLabel == null)
        {
            header = string.Format("({0})", header);
        }

        labelsDropDown.Header = header;
    }

    private ButtonEx FindCheckedMenuItem()
    {
        foreach (UIElement item in (IEnumerable)labelsDropDown.Items)
        {
            if (item is ButtonEx buttonEx && "autoMenuItem" != buttonEx.Name && buttonEx.IsChecked)
            {
                return buttonEx;
            }
        }

        return null;
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/labeldropdown.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                labelsDropDown = (LabelDropDown)target;
                break;
            case 2:
                autoMenuItem = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}

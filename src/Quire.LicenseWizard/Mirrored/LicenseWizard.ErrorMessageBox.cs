#nullable disable
#pragma warning disable

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Navigation;

namespace Quire.LicenseWizard;

public partial class ErrorMessageBox
{
    public static readonly DependencyProperty ErrorMessageProperty = DependencyProperty.Register("ErrorMessage", typeof(string), typeof(ErrorMessageBox));

    public static readonly DependencyProperty ModeProperty = DependencyProperty.Register("Mode", typeof(string), typeof(ErrorMessageBox), new PropertyMetadata("Error", ModeChanged));

    public static readonly DependencyProperty IncludeLinkProperty = DependencyProperty.Register("IncludeLink", typeof(bool), typeof(ErrorMessageBox), new PropertyMetadata(true));

    public static readonly DependencyProperty LinkProperty = DependencyProperty.Register("Link", typeof(string), typeof(ErrorMessageBox), new PropertyMetadata("http://www.ptc.com/olm/contacts.htm"));

    internal ErrorMessageBox _this;

    internal Border BORDER;

    internal Image ERROR_ICON;

    internal Image WARINING_ICON;

    private bool _contentLoaded;

    public ErrorMessageBox()
    {
        InitializeComponent();
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public string ErrorMessage
    {
        get
        {
            return (string)GetValue(ErrorMessageProperty);
        }
        set
        {
            SetValue(ErrorMessageProperty, value);
            FirePropertyChanged("HasError");
        }
    }

    public string Mode
    {
        get
        {
            return (string)GetValue(ModeProperty);
        }
        set
        {
            SetValue(ModeProperty, value);
        }
    }

    public bool IncludeLink
    {
        get
        {
            return (bool)GetValue(IncludeLinkProperty);
        }
        set
        {
            SetValue(IncludeLinkProperty, value);
        }
    }

    public string Link
    {
        get
        {
            return (string)GetValue(LinkProperty);
        }
        set
        {
            SetValue(LinkProperty, value);
        }
    }

    private void FirePropertyChanged(string propertyName)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    private static void ModeChanged(DependencyObject owner, DependencyPropertyChangedEventArgs e)
    {
        if (owner is ErrorMessageBox errorMessageBox)
        {
            if ("Warning".Equals(errorMessageBox.Mode))
            {
                errorMessageBox.BORDER.BorderBrush = Brushes.Orange;
                errorMessageBox.WARINING_ICON.Visibility = Visibility.Visible;
                errorMessageBox.ERROR_ICON.Visibility = Visibility.Collapsed;
            }
            else
            {
                errorMessageBox.BORDER.BorderBrush = Brushes.Red;
                errorMessageBox.WARINING_ICON.Visibility = Visibility.Collapsed;
                errorMessageBox.ERROR_ICON.Visibility = Visibility.Visible;
            }
        }
    }

    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = e.Uri.AbsoluteUri,
                UseShellExecute = true
            });
            e.Handled = true;
        }
        catch
        {
        }
    }

    [DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire.LicenseWizard;component/errormessagebox.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [DebuggerNonUserCode]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                _this = (ErrorMessageBox)target;
                break;
            case 2:
                BORDER = (Border)target;
                break;
            case 3:
                ERROR_ICON = (Image)target;
                break;
            case 4:
                WARINING_ICON = (Image)target;
                break;
            case 5:
                ((Hyperlink)target).RequestNavigate += Hyperlink_RequestNavigate;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}

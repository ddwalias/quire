#nullable disable
#pragma warning disable

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Microsoft.Win32;
using Quire.License;
using Quire.LicenseWizard.Model;

namespace Quire.LicenseWizard;

public partial class ConfigureLicensePage
{
    private Brush _textForegroundBrush;

    private string _errorMessage;

    internal ConfigureLicensePage _this;

    internal RadioButton SERVER_CHOICE;

    internal TextBox LICENSE_SERVER;

    internal TextBox LICENSE_PORT;

    internal RadioButton FILE_CHOICE;

    internal TextBox LICENSE_FILE;

    internal RadioButton SOURCE_CHOICE;

    internal TextBox LICENSE_SOURCE;

    private bool _contentLoaded;

    public string Error
    {
        get
        {
            return _errorMessage;
        }
        set
        {
            _errorMessage = value;
            FirePropertyChanged("Error");
        }
    }

    public ConfigureLicensePage()
    {
        InitializeComponent();
        _textForegroundBrush = LICENSE_SERVER.Foreground;
    }

    internal override void NextPageExecuted(object target, ExecutedRoutedEventArgs e)
    {
        LicenseUriType licensePathForm = LicenseUriType.None;
        string licenseFile = null;
        Error = null;
        if (SERVER_CHOICE.IsChecked.Value)
        {
            licensePathForm = LicenseUriType.ServerAndPort;
            licenseFile = LICENSE_PORT.Text + "@" + LICENSE_SERVER.Text;
        }
        else if (FILE_CHOICE.IsChecked.Value)
        {
            licensePathForm = LicenseUriType.FilePath;
            licenseFile = LICENSE_FILE.Text;
        }
        else if (SOURCE_CHOICE.IsChecked.Value)
        {
            licensePathForm = LicenseUriType.SourceList;
            licenseFile = LICENSE_SOURCE.Text;
        }

        foreach (global::Quire.LicenseWizard.Model.ProductInfo installedProduct in UserData.InstalledProducts)
        {
            try
            {
                ProductSpy.InstallLicense(installedProduct, licensePathForm, licenseFile, UserData);
            }
            catch (Exception installException)
            {
                Error = string.Format(Resources["error.cannot.install.license"] as string, installedProduct.FullName, installException.Message);
            }
        }

        UserData.InstalledProducts = ProductSpy.InstalledProducts;
        if (Error == null)
        {
            base.NextPageExecuted(target, e);
        }
    }

    internal override void NextPageCanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        base.NextPageCanExecute(sender, e);
        int count = UserData.InstalledProducts.Count;
        e.CanExecute = e.CanExecute && count > 0 && ValidateInput();
    }

    private bool ValidateInput()
    {
        if (SERVER_CHOICE != null && SERVER_CHOICE.IsChecked.Value)
        {
            if (LICENSE_SERVER.Text == null || LICENSE_SERVER.Text.Trim().Length < 1)
            {
                return false;
            }

            if (LICENSE_PORT.Text == null || LICENSE_PORT.Text.Trim().Length < 4)
            {
                return false;
            }

            return true;
        }

        if (FILE_CHOICE != null && FILE_CHOICE.IsChecked.Value)
        {
            if (LICENSE_FILE.Text == null || !File.Exists(LICENSE_FILE.Text))
            {
                return false;
            }

            return true;
        }

        if (SOURCE_CHOICE != null && SOURCE_CHOICE.IsChecked.Value)
        {
            if (LICENSE_SOURCE.Text == null || LICENSE_SOURCE.Text.Trim().Length < 1)
            {
                return false;
            }

            return true;
        }

        return false;
    }

    internal override void OnNavigated()
    {
    }

    private void BrowseButtonClicked(object sender, RoutedEventArgs e)
    {
        string initialDirectory;
        try
        {
            initialDirectory = Path.GetDirectoryName(LICENSE_FILE.Text);
            if (!Directory.Exists(initialDirectory))
            {
                initialDirectory = ProductSpy.LicenseDirectory;
            }
        }
        catch (Exception)
        {
            initialDirectory = ProductSpy.LicenseDirectory;
        }

        OpenFileDialog openFileDialog = new OpenFileDialog
        {
            Title = (string)Resources["BrowseForLicense"],
            Filter = (string)Resources["LicenseFilesFilter"] + " (*.*)|*.*",
            InitialDirectory = initialDirectory
        };
        if (openFileDialog.ShowDialog() == true)
        {
            LICENSE_FILE.Text = openFileDialog.FileName;
            FILE_CHOICE.IsChecked = true;
        }
    }

    private void ServerChoiceChecked(object sender, RoutedEventArgs e)
    {
        if (LICENSE_SERVER != null && SERVER_CHOICE.IsChecked.Value)
        {
            LICENSE_SERVER.Focus();
            LICENSE_SERVER.Foreground = _textForegroundBrush;
            LICENSE_PORT.Foreground = _textForegroundBrush;
            LICENSE_FILE.Foreground = Brushes.LightGray;
            LICENSE_SOURCE.Foreground = Brushes.LightGray;
        }
    }

    private void FileChoiceChecked(object sender, RoutedEventArgs e)
    {
        if (LICENSE_FILE != null && FILE_CHOICE.IsChecked.Value)
        {
            LICENSE_FILE.Focus();
            LICENSE_SERVER.Foreground = Brushes.LightGray;
            LICENSE_PORT.Foreground = Brushes.LightGray;
            LICENSE_FILE.Foreground = _textForegroundBrush;
            LICENSE_SOURCE.Foreground = Brushes.LightGray;
        }
    }

    private void SourceChoiceChecked(object sender, RoutedEventArgs e)
    {
        if (LICENSE_SOURCE != null && SOURCE_CHOICE.IsChecked.Value)
        {
            LICENSE_SOURCE.Focus();
            LICENSE_SERVER.Foreground = Brushes.LightGray;
            LICENSE_PORT.Foreground = Brushes.LightGray;
            LICENSE_FILE.Foreground = Brushes.LightGray;
            LICENSE_SOURCE.Foreground = _textForegroundBrush;
        }
    }

    private void LicenseServerGotFocus(object sender, RoutedEventArgs e)
    {
        if (SERVER_CHOICE != null)
        {
            SERVER_CHOICE.IsChecked = true;
        }
    }

    private void LicensePortGotFocus(object sender, RoutedEventArgs e)
    {
        if (SERVER_CHOICE != null)
        {
            SERVER_CHOICE.IsChecked = true;
        }

        LICENSE_PORT.SelectAll();
    }

    private void LicenseFileGotFocus(object sender, RoutedEventArgs e)
    {
        if (FILE_CHOICE != null)
        {
            FILE_CHOICE.IsChecked = true;
        }
    }

    private void LicenseSourceGotFocus(object sender, RoutedEventArgs e)
    {
        if (SOURCE_CHOICE != null)
        {
            SOURCE_CHOICE.IsChecked = true;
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
        Uri resourceLocator = new Uri("/Quire.LicenseWizard;component/configurelicensepage.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [DebuggerNonUserCode]
    internal Delegate _CreateDelegate(Type delegateType, string handler)
    {
        return Delegate.CreateDelegate(delegateType, this, handler);
    }

    [DebuggerNonUserCode]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                _this = (ConfigureLicensePage)target;
                break;
            case 2:
                SERVER_CHOICE = (RadioButton)target;
                SERVER_CHOICE.Checked += ServerChoiceChecked;
                break;
            case 3:
                LICENSE_SERVER = (TextBox)target;
                LICENSE_SERVER.GotFocus += LicenseServerGotFocus;
                break;
            case 4:
                LICENSE_PORT = (TextBox)target;
                LICENSE_PORT.GotFocus += LicensePortGotFocus;
                break;
            case 5:
                FILE_CHOICE = (RadioButton)target;
                FILE_CHOICE.Checked += FileChoiceChecked;
                break;
            case 6:
                LICENSE_FILE = (TextBox)target;
                LICENSE_FILE.GotFocus += LicenseFileGotFocus;
                break;
            case 7:
                ((Button)target).Click += BrowseButtonClicked;
                break;
            case 8:
                SOURCE_CHOICE = (RadioButton)target;
                SOURCE_CHOICE.Checked += SourceChoiceChecked;
                break;
            case 9:
                LICENSE_SOURCE = (TextBox)target;
                LICENSE_SOURCE.GotFocus += LicenseSourceGotFocus;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}

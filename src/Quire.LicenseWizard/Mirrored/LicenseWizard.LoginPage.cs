#nullable disable
#pragma warning disable

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Navigation;
using Quire.IO;
using Quire.LicenseWizard.Model;

namespace Quire.LicenseWizard;

public partial class LoginPage
{
    private string _lng;

    private bool _haveAccount;

    private LicenseService _licenseService = new LicenseService();

    internal LoginPage _this;

    internal TextBlock PART_DESCRIPTION;

    internal RadioButton haveAccoutRadioButton;

    internal TextBox USERNAME;

    internal PasswordBox PASSWORD;

    internal RadioButton createAccountRadioButton;

    private bool _contentLoaded;

    public bool HaveAccount
    {
        get
        {
            return _haveAccount;
        }
        set
        {
            _haveAccount = value;
            FirePropertyChanged("HaveAccount");
        }
    }

    public LicenseService LicenseService => _licenseService;

    public string LinkPrivacy => "https://www.ptc.com/" + _lng + "/documents/policies/privacy";

    public string LinkPartner => "https://www.ptc.com/" + _lng + "/partners";

    public LoginPage()
    {
        _lng = Thread.CurrentThread.CurrentUICulture.Name.Split('-')[0].ToLower();
        InitializeComponent();
        LicenseService.Resources = Resources;
        LicenseService.PropertyChanged += LicenseServicePropertyChanged;
    }

    private void LicenseServicePropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName.Equals("IsComplete") && LicenseService.IsComplete)
        {
            base.NextPageExecuted(this, null);
        }
    }

    internal override void NextPageExecuted(object target, ExecutedRoutedEventArgs e)
    {
        if (haveAccoutRadioButton.IsChecked.Value)
        {
            PageModel pageModel = (PageModel)DataContext;
            pageModel.UserData.Password = PASSWORD.SecurePassword;
            LicenseService.BeginCheckCredentials(pageModel.UserData);
        }
        else
        {
            base.NextPageExecuted(this, null);
        }
    }

    internal override void NextPageCanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        base.NextPageCanExecute(sender, e);
        if (HaveAccount)
        {
            e.CanExecute &= PASSWORD.SecurePassword.Length > 0 && USERNAME.Text.Length > 0 && !_licenseService.IsBusy;
        }
        else
        {
            e.CanExecute &= !_licenseService.IsBusy;
        }
    }

    private void CancelExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        LicenseService.CurrentAction = Resources["action.cancel.pending"] as string;
        LicenseService.Cancel();
    }

    private void CancelCanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = true;
    }

    private void CreateAccountRadioButtonChecked(object sender, RoutedEventArgs e)
    {
        HaveAccount = false;
    }

    private void HaveAccoutRadioButtonChecked(object sender, RoutedEventArgs e)
    {
        HaveAccount = true;
    }

    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        if (e.Uri == null || e.Uri.AbsoluteUri.IsNullOrEmpty())
        {
            return;
        }

        UrlUtils.TryOpenUrl(e.Uri.AbsoluteUri, useBrowser: true);
        e.Handled = true;
    }

    [DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire.LicenseWizard;component/loginpage.xaml", UriKind.Relative);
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
                _this = (LoginPage)target;
                break;
            case 2:
                ((CommandBinding)target).Executed += CancelExecuted;
                ((CommandBinding)target).CanExecute += CancelCanExecute;
                break;
            case 3:
                PART_DESCRIPTION = (TextBlock)target;
                break;
            case 4:
                haveAccoutRadioButton = (RadioButton)target;
                haveAccoutRadioButton.Checked += HaveAccoutRadioButtonChecked;
                break;
            case 5:
                USERNAME = (TextBox)target;
                break;
            case 6:
                PASSWORD = (PasswordBox)target;
                break;
            case 7:
                createAccountRadioButton = (RadioButton)target;
                createAccountRadioButton.Checked += CreateAccountRadioButtonChecked;
                break;
            case 8:
                ((Hyperlink)target).RequestNavigate += Hyperlink_RequestNavigate;
                break;
            case 9:
                ((Hyperlink)target).RequestNavigate += Hyperlink_RequestNavigate;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}

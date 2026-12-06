#nullable disable
#pragma warning disable

using System;
using System.Collections;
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

public partial class CreatePTCAccountPage
{
    private string _lng;

    private LicenseService _licenseService = new LicenseService();

    private bool checkPassword;

    private bool checkEmail;

    private static readonly char[] at = new char[1] { '@' };

    internal CreatePTCAccountPage _this;

    internal TextBlock PART_DESCRIPTION;

    internal TextBox FIRSTNAME;

    internal TextBox LASTNAME;

    internal TextBox EMAIL;

    internal PasswordBox PASSWORD1;

    internal PasswordBox PASSWORD2;

    internal ErrorMessageBox dataFormatError;

    internal CheckBox STUDENT;

    internal TextBox TITLE;

    internal TextBox COMPANY;

    internal TextBox ADDRESS;

    internal TextBox CITY;

    internal Label STATE_LABEL;

    internal Label PROVINCE_LABEL;

    internal Label PERFECTURE_LABEL;

    internal ComboBox USSTATES;

    internal ComboBox CAPROVINCESS;

    internal ComboBox JPPERFECTURES;

    internal ComboBox NOSTATES;

    internal TextBox ZIPCODE;

    internal ComboBox COUNTRY;

    internal TextBox PHONE;

    internal CheckBox ACKNOWLEDGE;

    private bool _contentLoaded;

    public LicenseService LicenseService => _licenseService;

    public string LinkPrivacy => "https://www.ptc.com/" + _lng + "/documents/policies/privacy";

    public string LinkPartner => "https://www.ptc.com/" + _lng + "/partners";

    public CreatePTCAccountPage()
    {
        string countryCode = Thread.CurrentThread.CurrentUICulture.Name.Split('-')[1].ToLower();
        _lng = Thread.CurrentThread.CurrentUICulture.Name.Split('-')[0].ToLower();
        InitializeComponent();
        foreach (Locality item in (IEnumerable)COUNTRY.Items)
        {
            if (countryCode == item.Code.ToLower())
            {
                COUNTRY.SelectedValue = item;
                break;
            }
        }

        SetProvinceStateSelection();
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
        PageModel pageModel = (PageModel)DataContext;
        pageModel.UserData.Password = PASSWORD1.SecurePassword;
        pageModel.UserData.Country = (COUNTRY.SelectedValue as Locality).Code.ToLower();
        switch (pageModel.UserData.Country)
        {
            case "us":
                pageModel.UserData.State = (USSTATES.SelectedValue as Locality).Code.ToUpper();
                break;
            case "ca":
                pageModel.UserData.State = (CAPROVINCESS.SelectedValue as Locality).Code.ToUpper();
                break;
            case "jp":
                pageModel.UserData.State = (JPPERFECTURES.SelectedValue as Locality).Code;
                break;
            default:
                pageModel.UserData.State = null;
                break;
        }

        LicenseService.BeginCreateAccount(pageModel.UserData);
    }

    internal override void NextPageCanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        if ((checkPassword || PASSWORD1.Password.Length <= PASSWORD2.Password.Length) && PASSWORD1.Password != PASSWORD2.Password)
        {
            dataFormatError.ErrorMessage = Resources["error.password.mismatch"] as string;
        }
        else if (checkEmail && !IsEmail(EMAIL.Text))
        {
            dataFormatError.ErrorMessage = Resources["error.email.invalid"] as string;
        }
        else
        {
            dataFormatError.ErrorMessage = null;
        }

        e.CanExecute = !LicenseService.IsBusy;
        e.CanExecute &= PASSWORD1.Password.Equals(PASSWORD2.Password);
        e.CanExecute &= PASSWORD1.Password.Length > 0;
        e.CanExecute &= FIRSTNAME.Text.Length > 0;
        e.CanExecute &= LASTNAME.Text.Length > 0;
        e.CanExecute &= IsEmail(EMAIL.Text);
        e.CanExecute &= TITLE.Text.Length > 0;
        e.CanExecute &= COMPANY.Text.Length > 0;
        e.CanExecute &= ADDRESS.Text.Length > 0;
        e.CanExecute &= CITY.Text.Length > 0;
        e.CanExecute &= ZIPCODE.Text.Length > 0;
        e.CanExecute &= COUNTRY.Text.Length > 0;
        e.CanExecute &= PHONE.Text.Length > 0;
        if (ACKNOWLEDGE?.IsChecked.HasValue == true)
        {
            e.CanExecute &= ACKNOWLEDGE.IsChecked.Value;
        }
    }

    internal override void OnNavigated()
    {
        EMAIL.Text = (DataContext as PageModel).UserData.Username;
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

    private static bool IsEmail(string allegedEmail)
    {
        if (allegedEmail == null)
        {
            return false;
        }

        allegedEmail = allegedEmail.Trim();
        if (allegedEmail.Length < 3)
        {
            return false;
        }

        string[] parts = allegedEmail.Split(at);
        if (parts.Length != 2)
        {
            return false;
        }

        if (string.IsNullOrEmpty(parts[0]))
        {
            return false;
        }

        if (string.IsNullOrEmpty(parts[1]))
        {
            return false;
        }

        return true;
    }

    private void CountrySelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        SetProvinceStateSelection();
    }

    private void SetProvinceStateSelection()
    {
        Locality locality = COUNTRY.SelectedValue as Locality;
        if (locality == null)
        {
            return;
        }

        switch (locality.Code.ToLower())
        {
            case "us":
                STATE_LABEL.Visibility = Visibility.Visible;
                PROVINCE_LABEL.Visibility = Visibility.Collapsed;
                PERFECTURE_LABEL.Visibility = Visibility.Collapsed;
                NOSTATES.Visibility = Visibility.Collapsed;
                CAPROVINCESS.Visibility = Visibility.Collapsed;
                JPPERFECTURES.Visibility = Visibility.Collapsed;
                USSTATES.Visibility = Visibility.Visible;
                break;
            case "ca":
                STATE_LABEL.Visibility = Visibility.Collapsed;
                PROVINCE_LABEL.Visibility = Visibility.Visible;
                PERFECTURE_LABEL.Visibility = Visibility.Collapsed;
                NOSTATES.Visibility = Visibility.Collapsed;
                CAPROVINCESS.Visibility = Visibility.Visible;
                JPPERFECTURES.Visibility = Visibility.Collapsed;
                USSTATES.Visibility = Visibility.Collapsed;
                break;
            case "jp":
                STATE_LABEL.Visibility = Visibility.Collapsed;
                PROVINCE_LABEL.Visibility = Visibility.Collapsed;
                PERFECTURE_LABEL.Visibility = Visibility.Visible;
                NOSTATES.Visibility = Visibility.Collapsed;
                CAPROVINCESS.Visibility = Visibility.Collapsed;
                JPPERFECTURES.Visibility = Visibility.Visible;
                USSTATES.Visibility = Visibility.Collapsed;
                break;
            default:
                STATE_LABEL.Visibility = Visibility.Visible;
                PROVINCE_LABEL.Visibility = Visibility.Collapsed;
                PERFECTURE_LABEL.Visibility = Visibility.Collapsed;
                NOSTATES.Visibility = Visibility.Visible;
                CAPROVINCESS.Visibility = Visibility.Collapsed;
                USSTATES.Visibility = Visibility.Collapsed;
                break;
        }
    }

    private void PASSWORD2_LostFocus(object sender, RoutedEventArgs e)
    {
        checkPassword = true;
    }

    private void EMAIL_LostFocus(object sender, RoutedEventArgs e)
    {
        checkEmail = true;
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
        Uri resourceLocator = new Uri("/Quire.LicenseWizard;component/createptcaccountpage.xaml", UriKind.Relative);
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
                _this = (CreatePTCAccountPage)target;
                break;
            case 2:
                ((CommandBinding)target).Executed += CancelExecuted;
                ((CommandBinding)target).CanExecute += CancelCanExecute;
                break;
            case 3:
                PART_DESCRIPTION = (TextBlock)target;
                break;
            case 4:
                FIRSTNAME = (TextBox)target;
                break;
            case 5:
                LASTNAME = (TextBox)target;
                break;
            case 6:
                EMAIL = (TextBox)target;
                EMAIL.LostFocus += EMAIL_LostFocus;
                break;
            case 7:
                PASSWORD1 = (PasswordBox)target;
                break;
            case 8:
                PASSWORD2 = (PasswordBox)target;
                PASSWORD2.LostFocus += PASSWORD2_LostFocus;
                break;
            case 9:
                dataFormatError = (ErrorMessageBox)target;
                break;
            case 10:
                STUDENT = (CheckBox)target;
                break;
            case 11:
                TITLE = (TextBox)target;
                break;
            case 12:
                COMPANY = (TextBox)target;
                break;
            case 13:
                ADDRESS = (TextBox)target;
                break;
            case 14:
                CITY = (TextBox)target;
                break;
            case 15:
                STATE_LABEL = (Label)target;
                break;
            case 16:
                PROVINCE_LABEL = (Label)target;
                break;
            case 17:
                PERFECTURE_LABEL = (Label)target;
                break;
            case 18:
                USSTATES = (ComboBox)target;
                break;
            case 19:
                CAPROVINCESS = (ComboBox)target;
                break;
            case 20:
                JPPERFECTURES = (ComboBox)target;
                break;
            case 21:
                NOSTATES = (ComboBox)target;
                break;
            case 22:
                ZIPCODE = (TextBox)target;
                break;
            case 23:
                COUNTRY = (ComboBox)target;
                COUNTRY.SelectionChanged += CountrySelectionChanged;
                break;
            case 24:
                PHONE = (TextBox)target;
                break;
            case 25:
                ACKNOWLEDGE = (CheckBox)target;
                break;
            case 26:
                ((Hyperlink)target).RequestNavigate += Hyperlink_RequestNavigate;
                break;
            case 27:
                ((Hyperlink)target).RequestNavigate += Hyperlink_RequestNavigate;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}

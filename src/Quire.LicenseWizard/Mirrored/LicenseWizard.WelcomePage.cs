#nullable disable
#pragma warning disable

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Quire.Xml;

namespace Quire.LicenseWizard;

public partial class WelcomePage
{
    private string _sequenceType;

    internal WelcomePage _this;

    internal Label MathcadExpressLabel;

    internal RadioButton TrialLicenseChoice;

    internal Button TrialLicenseChoiceInfoButton;

    internal InfoPopup TrialLicenseChoiceInfoPopup;

    internal RadioButton NoLicenseChoice;

    internal Button NoLicenseChoiceInfoButton;

    internal InfoPopup NoLicenseChoiceInfoPopup;

    internal Label MathcadPrimeLabel;

    internal RadioButton ConfigureExistingChoice;

    internal Button ConfigureExistingChoiceInfoButton;

    internal InfoPopup ConfigureExistingChoiceInfoPopup;

    internal RadioButton PurchasedLicenseChoice;

    internal Button PurchasedLicenseChoiceInfoButton;

    internal InfoPopup PurchasedLicenseChoiceInfoPopup;

    private bool _contentLoaded;

    public string Error => null;

    public string ProductName { get; }

    public string SequenceType
    {
        get
        {
            return _sequenceType;
        }
        set
        {
            _sequenceType = value;
            FirePropertyChanged("SequenceType");
        }
    }

    public WelcomePage()
    {
        ProductName = string.Join(" ", "PTC Mathcad", XmlWorksheetData.AppVersionName);
        InitializeComponent();
    }

    public void SetupOptions(bool includeNoLicenseOption, bool includeTrialLicenseOption)
    {
        NoLicenseChoice.Visibility = includeNoLicenseOption ? Visibility.Visible : Visibility.Collapsed;
        TrialLicenseChoice.Visibility = includeTrialLicenseOption ? Visibility.Visible : Visibility.Collapsed;
        NoLicenseChoiceInfoButton.Visibility = includeNoLicenseOption ? Visibility.Visible : Visibility.Collapsed;
        TrialLicenseChoiceInfoButton.Visibility = includeTrialLicenseOption ? Visibility.Visible : Visibility.Collapsed;
        MathcadExpressLabel.Visibility = (includeTrialLicenseOption | includeNoLicenseOption) ? Visibility.Visible : Visibility.Collapsed;
    }

    private void PurchasedLicenseChoiceChecked(object sender, RoutedEventArgs e)
    {
        SequenceType = "puchased";
    }

    private void TrialLicenseChoiceChecked(object sender, RoutedEventArgs e)
    {
        SequenceType = "trial";
    }

    private void NoLicenseChoiceChecked(object sender, RoutedEventArgs e)
    {
        SequenceType = "free";
    }

    internal override void NextPageExecuted(object target, ExecutedRoutedEventArgs e)
    {
        UserData.IsTrialRequest = SequenceType == "trial";
        base.NextPageExecuted(target, e);
    }

    private void ShowPurchasedLicenseInfo(object sender, RoutedEventArgs e)
    {
        PurchasedLicenseChoiceInfoPopup.IsOpen = true;
    }

    private void ShowTrialLicenseChoiceInfo(object sender, RoutedEventArgs e)
    {
        TrialLicenseChoiceInfoPopup.IsOpen = true;
    }

    private void ShowNoLicenseChoiceInfo(object sender, RoutedEventArgs e)
    {
        NoLicenseChoiceInfoPopup.IsOpen = true;
    }

    private void ConfigureExistingChoiceChecked(object sender, RoutedEventArgs e)
    {
        SequenceType = "configure";
    }

    private void ShowConfigureExistingChoiceInfo(object sender, RoutedEventArgs e)
    {
        ConfigureExistingChoiceInfoPopup.IsOpen = true;
    }

    [DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire.LicenseWizard;component/welcomepage.xaml", UriKind.Relative);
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
                _this = (WelcomePage)target;
                break;
            case 2:
                MathcadExpressLabel = (Label)target;
                break;
            case 3:
                TrialLicenseChoice = (RadioButton)target;
                TrialLicenseChoice.Checked += TrialLicenseChoiceChecked;
                break;
            case 4:
                TrialLicenseChoiceInfoButton = (Button)target;
                TrialLicenseChoiceInfoButton.Click += ShowTrialLicenseChoiceInfo;
                break;
            case 5:
                TrialLicenseChoiceInfoPopup = (InfoPopup)target;
                break;
            case 6:
                NoLicenseChoice = (RadioButton)target;
                NoLicenseChoice.Checked += NoLicenseChoiceChecked;
                break;
            case 7:
                NoLicenseChoiceInfoButton = (Button)target;
                NoLicenseChoiceInfoButton.Click += ShowNoLicenseChoiceInfo;
                break;
            case 8:
                NoLicenseChoiceInfoPopup = (InfoPopup)target;
                break;
            case 9:
                MathcadPrimeLabel = (Label)target;
                break;
            case 10:
                ConfigureExistingChoice = (RadioButton)target;
                ConfigureExistingChoice.Checked += ConfigureExistingChoiceChecked;
                break;
            case 11:
                ConfigureExistingChoiceInfoButton = (Button)target;
                ConfigureExistingChoiceInfoButton.Click += ShowConfigureExistingChoiceInfo;
                break;
            case 12:
                ConfigureExistingChoiceInfoPopup = (InfoPopup)target;
                break;
            case 13:
                PurchasedLicenseChoice = (RadioButton)target;
                PurchasedLicenseChoice.Checked += PurchasedLicenseChoiceChecked;
                break;
            case 14:
                PurchasedLicenseChoiceInfoButton = (Button)target;
                PurchasedLicenseChoiceInfoButton.Click += ShowPurchasedLicenseInfo;
                break;
            case 15:
                PurchasedLicenseChoiceInfoPopup = (InfoPopup)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}

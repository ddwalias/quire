#nullable disable
#pragma warning disable

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Quire.License;
using Quire.LicenseWizard.Model;

namespace Quire.LicenseWizard;

public partial class AcquireLicensePage
{
    private readonly LicenseService _licenseService = new LicenseService();

    internal AcquireLicensePage _this;

    internal TextBlock PART_DESCRIPTION;

    private bool _contentLoaded;

    public LicenseService LicenseService => _licenseService;

    public AcquireLicensePage()
    {
        InitializeComponent();
        LicenseService.Resources = Resources;
        LicenseService.PropertyChanged += LicenseServicePropertyChanged;
    }

    private void LicenseServicePropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName.Equals("IsComplete") && LicenseService.IsComplete)
        {
            try
            {
                string licenseFile = ProductSpy.SaveLicense(LicenseService.LicenseText);
                foreach (global::Quire.LicenseWizard.Model.ProductInfo installedProduct in UserData.InstalledProducts)
                {
                    try
                    {
                        ProductSpy.InstallLicense(installedProduct, LicenseUriType.FilePath, licenseFile, UserData);
                    }
                    catch (Exception installException)
                    {
                        UserData.InstalledProducts = ProductSpy.InstalledProducts;
                        LicenseService.ErrorMessage = string.Format(Resources["error.cannot.install.license"] as string, installedProduct.FullName, installException.Message);
                        return;
                    }
                }

                UserData.InstalledProducts = ProductSpy.InstalledProducts;
                base.NextPageExecuted(this, null);
            }
            catch (Exception saveException)
            {
                UserData.InstalledProducts = ProductSpy.InstalledProducts;
                LicenseService.ErrorMessage = string.Format(Resources["error.cannot.save.license"] as string, saveException.Message);
            }
        }
    }

    internal override void NextPageExecuted(object target, ExecutedRoutedEventArgs e)
    {
        LicenseService.BeginGetLicense((DataContext as PageModel).UserData);
    }

    internal override void NextPageCanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        base.NextPageCanExecute(sender, e);
        e.CanExecute &= !LicenseService.IsBusy;
        if (e.CanExecute)
        {
            int count = UserData.InstalledProducts.Count;
            e.CanExecute = count > 0;
        }
    }

    internal override void OnNavigated()
    {
        LicenseService.IsComplete = false;
        LicenseService.CurrentAction = null;
        LicenseService.ErrorMessage = null;
        LicenseService.LicenseText = null;
        LicenseService.ProgressPercentage = 0;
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

    [DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire.LicenseWizard;component/acquirelicensepage.xaml", UriKind.Relative);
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
                _this = (AcquireLicensePage)target;
                break;
            case 2:
                ((CommandBinding)target).Executed += CancelExecuted;
                ((CommandBinding)target).CanExecute += CancelCanExecute;
                break;
            case 3:
                PART_DESCRIPTION = (TextBlock)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}

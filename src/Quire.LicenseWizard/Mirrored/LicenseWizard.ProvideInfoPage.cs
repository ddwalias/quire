#nullable disable
#pragma warning disable

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Quire.LicenseWizard.Model;

namespace Quire.LicenseWizard;

public partial class ProvideInfoPage
{
    internal TextBlock PART_DESCRIPTION;

    internal ProductCode PRODUCT_CODE;

    internal ComboBox HOST_ID;

    internal CheckBox HOME_USE;

    private bool _contentLoaded;

    public ProvideInfoPage()
    {
        InitializeComponent();
    }

    public void SetPreferredHostId(string hostId)
    {
        if (NetworkInterfaces.IsValidHostId(hostId))
        {
            HOST_ID.SelectedItem = hostId.ToUpperInvariant();
        }
    }

    internal override void NextPageExecuted(object target, ExecutedRoutedEventArgs e)
    {
        _ = DataContext;
        base.NextPageExecuted(target, e);
    }

    internal override void NextPageCanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        base.NextPageCanExecute(sender, e);
        if (UserData.ProductCode != null && UserData.ProductCode.StartsWithX)
        {
            HOME_USE.Visibility = Visibility.Visible;
        }
        else
        {
            HOME_USE.IsChecked = false;
            HOME_USE.Visibility = Visibility.Collapsed;
        }

        PageModel pageModel = DataContext as PageModel;
        e.CanExecute &= pageModel.UserData.ProductCode != null && pageModel.UserData.ProductCode.IsValid;
        e.CanExecute &= !string.IsNullOrEmpty(pageModel.UserData.HostId);
    }

    public void SetProductCode(string productCodeString)
    {
        if (productCodeString != null)
        {
            global::Quire.License.ProductCode productCode = new global::Quire.License.ProductCode
            {
                Code = productCodeString
            };
            PRODUCT_CODE.FIELD1.Text = productCode.Part1;
            PRODUCT_CODE.FIELD2.Text = productCode.Part2;
            PRODUCT_CODE.FIELD3.Text = productCode.Part3;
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
        Uri resourceLocator = new Uri("/Quire.LicenseWizard;component/provideinfopage.xaml", UriKind.Relative);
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
                PART_DESCRIPTION = (TextBlock)target;
                break;
            case 2:
                PRODUCT_CODE = (ProductCode)target;
                break;
            case 3:
                HOST_ID = (ComboBox)target;
                break;
            case 4:
                HOME_USE = (CheckBox)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}

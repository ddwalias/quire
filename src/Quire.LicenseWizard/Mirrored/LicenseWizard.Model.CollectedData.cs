#nullable disable
#pragma warning disable

using System.Collections.Generic;
using System.ComponentModel;
using System.Security;

namespace Quire.LicenseWizard.Model;

public partial class CollectedData
{
    private ICollection<ProductInfo> _installedProducts;

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Title { get; set; }

    public string Company { get; set; }

    public string Address { get; set; }

    public string City { get; set; }

    public string State { get; set; }

    public string ZipCode { get; set; }

    public string Country { get; set; }

    public string Phone { get; set; }

    public bool IsStudent { get; set; }

    public string Username { get; set; }

    public SecureString Password { get; set; }

    public global::Quire.License.ProductCode ProductCode { get; set; }

    public string HostId { get; set; }

    public bool IsHomeUse { get; set; }

    public bool IsTrialRequest { get; set; }

    public ICollection<ProductInfo> InstalledProducts
    {
        get
        {
            return _installedProducts;
        }
        set
        {
            _installedProducts = value;
            FirePropertyChanged("InstalledProducts");
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    private void FirePropertyChanged(string propertyName)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

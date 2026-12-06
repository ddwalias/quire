#nullable disable
#pragma warning disable

using System;
using System.ComponentModel;
using System.Linq;

namespace Quire.LicenseWizard.Model;

public partial class ProductInfo
{
    public ProductInfo(ProductName product, string fullName)
    {
        Name = product;
        FullName = fullName;
    }

    public ProductName Name { get; private set; }

    public string FullName { get; private set; }

    public bool HasLicense { get; set; }

    public event PropertyChangedEventHandler PropertyChanged;

    public void FirePropertyChanged(string propertyName)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public bool Equals(ProductInfo other)
    {
        return CompareTo(other) == 0;
    }

    public int CompareTo(ProductInfo other)
    {
        DebugTools.DevAssert(Name != ProductName.None && other.Name != ProductName.None, null);
        string version = FullName.Split().Last();
        string version2 = other.FullName.Split().Last();
        Version version3 = new Version(version);
        Version value = new Version(version2);
        if (Name >= other.Name)
        {
            if (Name <= other.Name)
            {
                return version3.CompareTo(value);
            }

            return 1;
        }

        return -1;
    }
}

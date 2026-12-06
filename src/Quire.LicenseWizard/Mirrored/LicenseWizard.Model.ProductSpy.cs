#nullable disable
#pragma warning disable

using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Quire.License;
using Quire.Properties;

namespace Quire.LicenseWizard.Model;

public static partial class ProductSpy
{
    public static ICollection<ProductInfo> InstalledProducts => FindProducts();

    public static string LicenseDirectory => Path.Combine(ConfigurationDirectory, "license");

    private static string ConfigurationDirectory => UserSettingsProvider.CommonConfigFolderName;

    private static ICollection<ProductInfo> FindProducts()
    {
        List<ProductInfo> products = new List<ProductInfo>();
        foreach (KeyValuePair<ProductName, Guid> upgradeCodeEntry in new Dictionary<ProductName, Guid> { { ProductName.MathcadPrime, MsiHelper.MathcadPrimeUpgradeCode } })
        {
            ProductName productName = upgradeCodeEntry.Key;
            foreach (Guid productCode in MsiHelper.EnumRelatedProducts(upgradeCodeEntry.Value))
            {
                string productDisplayName = MsiHelper.GetProductInfo(productCode, MsiHelper.InstallProperty.ProductName);
                string productVersion = MsiHelper.GetProductInfo(productCode, MsiHelper.InstallProperty.VersionString);
                if (productName == ProductName.MathcadPrime && !IsSupportedVersion(productVersion))
                {
                    continue;
                }

                if (productDisplayName.IsNotEmpty())
                {
                    ProductInfo product = new ProductInfo(productName, productDisplayName)
                    {
                        HasLicense = CheckLicense(productName)
                    };
                    if (!products.Contains(product))
                    {
                        products.Add(product);
                    }
                }
                else
                {
                    DebugTools.FailAssertion("No product name for product code {0}, product {1}", productCode, productName);
                }
            }
        }

        products.Sort();
        return products;
    }

    private static bool IsSupportedVersion(string productVersion)
    {
        Version minimumVersion = new Version(12, 0, 0, 0);
        if (Version.TryParse(productVersion, out Version version))
        {
            return version >= minimumVersion;
        }

        return false;
    }

    public static void InstallLicense(ProductInfo product, LicenseUriType licensePathForm, string licenseFile, CollectedData data)
    {
        if (product.Name == ProductName.MathcadPrime)
        {
            UpdateConfigFile(licensePathForm, licenseFile, data);
        }
        else
        {
            DebugTools.FailAssertion(product.Name.ToString());
        }
    }

    public static string SaveLicense(string licenseContent)
    {
        if (!Directory.Exists(LicenseDirectory))
        {
            Directory.CreateDirectory(LicenseDirectory);
        }

        string licensePath = Path.Combine(LicenseDirectory, "MathcadLicense.dat");
        int suffix = 1;
        while (File.Exists(licensePath))
        {
            licensePath = Path.Combine(LicenseDirectory, string.Format("MathcadLicense.{0}.dat", suffix));
            suffix++;
        }

        using (FileStream fileStream = new FileStream(licensePath, FileMode.Create))
        {
            using (StreamWriter streamWriter = new StreamWriter(fileStream))
            {
                streamWriter.WriteLine(licenseContent);
            }

            fileStream.Close();
        }

        return licensePath;
    }

    private static void UpdateConfigFile(LicenseUriType licensePathForm, string licensePath, CollectedData data)
    {
        string configFile = SettingsHelper.GetAllUsersMathcadPrimeConfigFile(copyIfNeeded: true);
        XmlDocument configDocument = new XmlDocument();
        configDocument.Load(configFile);
        foreach (XmlElement setting in (configDocument.GetElementsByTagName(SettingsHelper.LicenseSettingsNamespace).Item(0) as XmlElement).ChildNodes)
        {
            switch (setting.GetAttribute("name"))
            {
                case "LicensePathForm":
                    UpdateSettingValue(configDocument, setting, licensePathForm.ToString());
                    break;
                case "LicensePath":
                    UpdateSettingValue(configDocument, setting, licensePath);
                    break;
            }
        }

        configDocument.Save(configFile);
        if (licensePathForm == LicenseUriType.FilePath && data.ProductCode != null && !data.IsTrialRequest)
        {
            string productCodeString = data.ProductCode.ToString();
            IList<string> licenseHashCodes = LicenseManager.GetLicenseHashCodesFromFile(licensePath);
            if (licenseHashCodes.IsNotEmpty())
            {
                licenseHashCodes.Each((string hashCode) =>
                {
                    LicenseConfigProvider.SetProductCode(hashCode, productCodeString);
                });
            }
        }
    }

    private static void UpdateSettingValue(XmlDocument xmlDoc, XmlElement setting, string value)
    {
        XmlElement oldValue = setting.GetElementsByTagName("value").Item(0) as XmlElement;
        XmlElement newValue = xmlDoc.CreateElement("value");
        newValue.InnerText = value;
        setting.ReplaceChild(newValue, oldValue);
    }

    private static bool CheckLicense(ProductName product)
    {
        if (product == ProductName.MathcadPrime)
        {
            return CheckMathcadPrimeLicense();
        }

        DebugTools.FailAssertion(product.ToString());
        return false;
    }

    private static bool CheckMathcadPrimeLicense()
    {
        try
        {
            if (!SettingsHelper.GetMathcadPrimeLicenseUriTypeAndPath(out LicenseUriType licenseUriType, out string licensePath))
            {
                return false;
            }

            switch (licenseUriType)
            {
                case LicenseUriType.FilePath:
                    return File.Exists(licensePath);
                case LicenseUriType.ServerAndPort:
                case LicenseUriType.SourceList:
                    return !string.IsNullOrEmpty(licensePath);
                default:
                    return false;
            }
        }
        catch (Exception)
        {
            return false;
        }
    }
}

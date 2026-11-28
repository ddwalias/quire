#nullable disable

using System;
using System.Globalization;
using System.Windows;
using Quire.License;

namespace Quire;

internal partial class WindowTitleConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        LicenseType licenseType = (LicenseType)values[0];
        string titleText = values[1] as string;
        FrameworkElement resourcesElement = (parameter as FrameworkElement) ?? Application.Current.MainWindow;
        string applicationFullWindowTitle = SpiritMainWindow.GetApplicationFullWindowTitle(licenseType, resourcesElement, titleText);
        if (!string.IsNullOrEmpty(applicationFullWindowTitle))
        {
            return applicationFullWindowTitle;
        }

        return DependencyProperty.UnsetValue;
    }

    public WindowTitleConverter() { }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

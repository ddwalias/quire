#nullable disable
#pragma warning disable

using System;
using System.Globalization;
using System.Windows.Data;

namespace Quire.LicenseWizard;

internal partial class IndeterminateProgressTypeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int)
        {
            return (int)value <= 0;
        }

        return true;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

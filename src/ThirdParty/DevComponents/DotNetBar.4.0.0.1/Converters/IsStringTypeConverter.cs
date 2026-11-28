#nullable disable
using System.Globalization;
using System.Windows.Data;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon.Converters;

[ValueConversion(typeof(object), typeof(bool))]
public partial class IsStringTypeConverter
{
    [MirrorVerified("Release IL")]
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => new NotSupportedException("ConvertBack not supported by this converter.");

    [MirrorVerified("Release IL")]
    public IsStringTypeConverter() { }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string)
        {
            return true;
        }
        return false;
    }
}

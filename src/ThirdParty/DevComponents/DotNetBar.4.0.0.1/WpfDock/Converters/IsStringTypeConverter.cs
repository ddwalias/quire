#nullable disable
using System.Globalization;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock.Converters;

public partial class IsStringTypeConverter
{
    [MirrorVerified("Release IL")]
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => new NotSupportedException("ConvertBack not supported by this converter.");

    [MirrorVerified("Release IL")]
    public IsStringTypeConverter() { }

    [MirrorVerified("Release IL")]
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string)
        {
            return true;
        }

        return false;
    }
}

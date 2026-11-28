#nullable disable
using System.Globalization;
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon.Converters;

public partial class BoolToVisibilityConverter
{
    [MirrorVerified("Release IL")]
    public BoolToVisibilityConverter() { }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool flag = (bool)value;
        if (targetType == typeof(string))
        {
            return flag.ToString();
        }
        if (targetType == typeof(Visibility))
        {
            if (flag)
            {
                return Visibility.Visible;
            }
            return Visibility.Collapsed;
        }
        return null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Visibility)
        {
            if ((Visibility)value == Visibility.Visible)
            {
                return true;
            }
            return false;
        }
        throw new Exception("The method or operation is not implemented.");
    }
}

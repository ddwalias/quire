#nullable disable
using System.Globalization;
using System.Windows.Controls;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon.Converters;

public partial class ExpandPositionToDockConverter
{
    [MirrorVerified("Release IL")]
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => (eExpandPosition)Enum.Parse(typeof(eExpandPosition), value.ToString());

    [MirrorVerified("Release IL")]
    public ExpandPositionToDockConverter() { }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        eExpandPosition position = (eExpandPosition)value;
        if (targetType == typeof(string))
        {
            return position.ToString();
        }
        if (targetType == typeof(Dock))
        {
            switch (position)
            {
            case eExpandPosition.Bottom:
                return Dock.Bottom;
            case eExpandPosition.Left:
                return Dock.Left;
            case eExpandPosition.Right:
                return Dock.Right;
            case eExpandPosition.Top:
                return Dock.Top;
            }
        }
        return null;
    }
}

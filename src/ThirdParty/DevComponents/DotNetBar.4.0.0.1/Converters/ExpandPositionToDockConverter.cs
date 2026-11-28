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

    // The IL requires compare-and-branch chains here, not a switch jump table.
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        eExpandPosition position = (eExpandPosition)value;
        if (targetType == typeof(string))
        {
            return position.ToString();
        }
        if (targetType == typeof(Dock))
        {
            if (position == eExpandPosition.Bottom)
            {
                return Dock.Bottom;
            }
            if (position == eExpandPosition.Left)
            {
                return Dock.Left;
            }
            if (position == eExpandPosition.Right)
            {
                return Dock.Right;
            }
            if (position == eExpandPosition.Top)
            {
                return Dock.Top;
            }
        }
        return null;
    }
}

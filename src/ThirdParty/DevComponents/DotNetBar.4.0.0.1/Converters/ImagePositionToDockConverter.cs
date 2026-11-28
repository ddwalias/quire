#nullable disable
using System.Globalization;
using System.Windows.Controls;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon.Converters;

public partial class ImagePositionToDockConverter
{
    [MirrorVerified("Release IL")]
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => (eButtonImagePosition)Enum.Parse(typeof(eButtonImagePosition), value.ToString());

    [MirrorVerified("Release IL")]
    public ImagePositionToDockConverter() { }

    // The IL requires compare-and-branch chains here, not a switch jump table.
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        eButtonImagePosition position = (eButtonImagePosition)value;
        if (targetType == typeof(string))
        {
            return position.ToString();
        }
        if (targetType == typeof(Dock))
        {
            if (position == eButtonImagePosition.Bottom)
            {
                return Dock.Bottom;
            }
            if (position == eButtonImagePosition.Left)
            {
                return Dock.Left;
            }
            if (position == eButtonImagePosition.Right)
            {
                return Dock.Right;
            }
            if (position == eButtonImagePosition.Top)
            {
                return Dock.Top;
            }
        }
        return null;
    }
}

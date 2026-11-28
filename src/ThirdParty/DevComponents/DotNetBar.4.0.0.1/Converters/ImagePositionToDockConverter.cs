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

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        eButtonImagePosition position = (eButtonImagePosition)value;
        if (targetType == typeof(string))
        {
            return position.ToString();
        }
        if (targetType == typeof(Dock))
        {
            switch (position)
            {
            case eButtonImagePosition.Bottom:
                return Dock.Bottom;
            case eButtonImagePosition.Left:
                return Dock.Left;
            case eButtonImagePosition.Right:
                return Dock.Right;
            case eButtonImagePosition.Top:
                return Dock.Top;
            }
        }
        return null;
    }
}

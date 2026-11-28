#nullable disable
using System.Globalization;
using System.Windows.Controls.Primitives;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon.Converters;

public partial class PopupPlacementConverter
{
    [MirrorVerified("Release IL")]
    public PopupPlacementConverter() { }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        ePopupPlacement placement = (ePopupPlacement)value;
        if (targetType == typeof(string))
        {
            return placement.ToString();
        }
        if (targetType == typeof(PlacementMode))
        {
            switch (placement)
            {
                case ePopupPlacement.Bottom:
                    return PlacementMode.Bottom;
                case ePopupPlacement.Left:
                    return PlacementMode.Left;
                case ePopupPlacement.Right:
                    return PlacementMode.Right;
                case ePopupPlacement.Top:
                    return PlacementMode.Top;
                case ePopupPlacement.Custom:
                    return PlacementMode.Absolute;
            }
        }
        return null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (PlacementMode)value switch
        {
            PlacementMode.Left => (object)ePopupPlacement.Left,
            PlacementMode.Right => ePopupPlacement.Right,
            PlacementMode.Top => ePopupPlacement.Top,
            PlacementMode.Bottom => ePopupPlacement.Bottom,
            _ => ePopupPlacement.Custom,
        };
    }
}

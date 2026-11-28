#nullable disable
using System.Globalization;
using System.Windows.Controls.Primitives;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon.Converters;

public partial class PopupPlacementConverter
{
    [MirrorVerified("Release IL")]
    public PopupPlacementConverter() { }

    // The IL requires compare-and-branch chains here, not a switch jump table.
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        ePopupPlacement placement = (ePopupPlacement)value;
        if (targetType == typeof(string))
        {
            return placement.ToString();
        }
        if (targetType == typeof(PlacementMode))
        {
            if (placement == ePopupPlacement.Bottom)
            {
                return PlacementMode.Bottom;
            }
            if (placement == ePopupPlacement.Left)
            {
                return PlacementMode.Left;
            }
            if (placement == ePopupPlacement.Right)
            {
                return PlacementMode.Right;
            }
            if (placement == ePopupPlacement.Top)
            {
                return PlacementMode.Top;
            }
            if (placement == ePopupPlacement.Custom)
            {
                return PlacementMode.Absolute;
            }
        }
        return null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        PlacementMode mode = (PlacementMode)value;
        if (mode == PlacementMode.Left)
        {
            return ePopupPlacement.Left;
        }
        if (mode == PlacementMode.Right)
        {
            return ePopupPlacement.Right;
        }
        if (mode == PlacementMode.Top)
        {
            return ePopupPlacement.Top;
        }
        if (mode == PlacementMode.Bottom)
        {
            return ePopupPlacement.Bottom;
        }
        return ePopupPlacement.Custom;
    }
}

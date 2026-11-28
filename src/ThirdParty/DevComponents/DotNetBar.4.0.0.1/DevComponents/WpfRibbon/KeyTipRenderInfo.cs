using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace Quire.DevComponents.WpfRibbon;

internal partial class KeyTipRenderInfo
{
    public KeyTipColors EnabledColors;

    public KeyTipColors DisabledColors;

    public Typeface Typeface;

    public double FontSize;

    public string KeyTipsStack = "";

    public KeyTipsAdorner Adorner;

    public bool UseSpecKeyTipPositioning;

    public List<UIElement> ActiveKeyTipsElements;

    public bool RibbonMenuMode;
}

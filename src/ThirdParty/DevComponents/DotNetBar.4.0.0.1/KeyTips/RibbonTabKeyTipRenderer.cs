#nullable disable
using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon.KeyTips;

internal partial class RibbonTabKeyTipRenderer
{
    [MirrorVerified("Release IL")]
    public RibbonTabKeyTipRenderer() { }

    public override void Render(DrawingContext dc, object elem, KeyTipRenderInfo info)
    {
        if (!(elem is RibbonTab ribbonTab))
        {
            throw new InvalidOperationException("Renderer can render only objects of type RibbonTab while elem type is " + elem.GetType());
        }
        if (ribbonTab.Content == null || !(ribbonTab.Content is Panel))
        {
            return;
        }
        foreach (UIElement child in (ribbonTab.Content as Panel).Children)
        {
            if (child.Visibility == Visibility.Visible && child.IsVisible)
            {
                KeyTipRenderer renderer = KeyTipRenderFactory.GetRenderer(child);
                if (renderer != null)
                {
                    renderer.Render(dc, child, info);
                }
            }
        }
    }
}

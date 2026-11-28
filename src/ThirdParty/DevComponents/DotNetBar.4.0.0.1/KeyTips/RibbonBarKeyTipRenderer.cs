#nullable disable
using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon.KeyTips;

internal partial class RibbonBarKeyTipRenderer
{
    [MirrorVerified("Release IL")]
    public RibbonBarKeyTipRenderer() { }

    public override void Render(DrawingContext dc, object elem, KeyTipRenderInfo info)
    {
        if (!(elem is RibbonBar ribbonBar))
        {
            throw new InvalidOperationException("Renderer can render only objects of type RibbonBar while elem type is " + elem.GetType());
        }
        Size renderSize = ribbonBar.RenderSize;
        if (ribbonBar.ButtonPanel != null)
        {
            renderSize = ribbonBar.ButtonPanel.RenderSize;
        }
        foreach (object item in (IEnumerable)ribbonBar.Items)
        {
            UIElement element = item as UIElement;
            if (element != null && element.Visibility == Visibility.Visible && element.IsVisible)
            {
                if (element is Panel)
                {
                    ProcessPanel(element as Panel, dc, info, ribbonBar, renderSize);
                }
                else
                {
                    ProcessUIElement(element, dc, info, ribbonBar, renderSize);
                }
            }
        }
        if (ribbonBar.DialogLauncherVisible == Visibility.Visible && HasKeyTip(ribbonBar))
        {
            Point location = new Point(ribbonBar.RenderSize.Width - DefaultKeyTipSize.Width, ribbonBar.RenderSize.Height - 2.0);
            if (info.RibbonMenuMode)
            {
                location.Y = ribbonBar.RenderSize.Height - DefaultKeyTipSize.Height + 5.0;
            }
            location = ribbonBar.PointToScreen(location);
            location = info.Adorner.PointFromScreen(location);
            location.X = Math.Round(location.X) + 0.5;
            location.Y = Math.Round(location.Y) + 0.5;
            RenderKeyTip(dc, info, ribbonBar, location);
            RecordActiveKeyTip(ribbonBar, info);
        }
    }

    private void ProcessPanel(Panel panel, DrawingContext dc, KeyTipRenderInfo info, RibbonBar rb, Size rbSize)
    {
        foreach (UIElement child in panel.Children)
        {
            if (child.Visibility == Visibility.Visible && child.IsVisible)
            {
                if (child is Panel)
                {
                    ProcessPanel(child as Panel, dc, info, rb, rbSize);
                }
                else
                {
                    ProcessUIElement(child, dc, info, rb, rbSize);
                }
            }
        }
    }

    private void ProcessUIElement(UIElement e, DrawingContext dc, KeyTipRenderInfo info, RibbonBar rb, Size rbSize)
    {
        if (!HasKeyTip(e))
        {
            return;
        }
        if (info.UseSpecKeyTipPositioning)
        {
            Point location = e.PointToScreen(default);
            location = rb.PointFromScreen(location);
            Rect elemRect = new Rect(location, e.RenderSize);
            location = GetSpecKeyTipPosition(rbSize, elemRect);
            location = rb.PointToScreen(location);
            location = info.Adorner.PointFromScreen(location);
            if (info.RibbonMenuMode && location.Y < 0.0)
            {
                location.Y = 0.0;
            }
            location.X = Math.Round(location.X) + 0.5;
            location.Y = Math.Round(location.Y) + 0.5;
            RenderKeyTip(dc, info, e, location);
        }
        else
        {
            RenderKeyTip(dc, info, e);
        }
        RecordActiveKeyTip(e, info);
    }

    private Point GetSpecKeyTipPosition(Size ribbonBarSize, Rect elemRect)
    {
        Point result = new Point(elemRect.X + (elemRect.Width - DefaultKeyTipSize.Width) / 2.0, 0.0);
        if (elemRect.Y >= ribbonBarSize.Height * 0.699999988079071 || elemRect.Bottom >= ribbonBarSize.Height * 0.800000011920929)
        {
            result.Y = ribbonBarSize.Height - DefaultKeyTipSize.Height / 2.0;
        }
        else if (elemRect.Y <= ribbonBarSize.Height * 0.2)
        {
            result.Y = -DefaultKeyTipSize.Height * 0.3;
        }
        else
        {
            result.Y = (ribbonBarSize.Height - DefaultKeyTipSize.Height) / 2.0;
        }
        return result;
    }
}

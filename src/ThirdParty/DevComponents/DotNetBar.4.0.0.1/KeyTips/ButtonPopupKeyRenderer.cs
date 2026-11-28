#nullable disable
using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon.KeyTips;

internal partial class ButtonPopupKeyRenderer
{
    [MirrorVerified("Release IL")]
    public ButtonPopupKeyRenderer() { }

    public override void Render(DrawingContext dc, object elem, KeyTipRenderInfo info)
    {
        if (!(elem is ButtonDropDown buttonDropDown))
        {
            throw new InvalidOperationException("Renderer can render only objects of type ButtonDropDown while elem type is " + elem.GetType());
        }
        Size renderSize = buttonDropDown.Popup.RenderSize;
        foreach (object item in (IEnumerable)buttonDropDown.Items)
        {
            UIElement element = item as UIElement;
            if (element != null && element.Visibility == Visibility.Visible && element.IsVisible)
            {
                if (element is Panel)
                {
                    ProcessPanel(element as Panel, dc, info, buttonDropDown.Popup, renderSize);
                }
                else
                {
                    ProcessUIElement(element, dc, info, buttonDropDown.Popup, renderSize);
                }
            }
        }
    }

    protected virtual void ProcessPanel(Panel panel, DrawingContext dc, KeyTipRenderInfo info, Popup popup, Size popupSize)
    {
        foreach (UIElement child in panel.Children)
        {
            if (child.Visibility == Visibility.Visible && child.IsVisible)
            {
                if (child is Panel)
                {
                    ProcessPanel(child as Panel, dc, info, popup, popupSize);
                }
                else
                {
                    ProcessUIElement(child, dc, info, popup, popupSize);
                }
            }
        }
    }

    protected virtual void ProcessUIElement(UIElement e, DrawingContext dc, KeyTipRenderInfo info, Popup popup, Size popupSize)
    {
        try
        {
            Point location = e.PointToScreen(default);
            location = popup.PointFromScreen(location);
            Rect bounds = new Rect(location, e.RenderSize);
            location = new Point(bounds.X + 16.0, bounds.Bottom - DefaultKeyTipSize.Height * 0.92);
            location = popup.PointToScreen(location);
            location = info.Adorner.PointFromScreen(location);
            location.X = Math.Round(location.X) + 0.5;
            location.Y = Math.Round(location.Y) + 0.5;
            RenderKeyTip(dc, info, e, location);
            RecordActiveKeyTip(e, info);
        }
        catch (Exception)
        {
        }
    }
}

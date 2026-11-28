#nullable disable
using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon.KeyTips;

internal partial class AppMenuKeyTipRenderer
{
    [MirrorVerified("Release IL")]
    public AppMenuKeyTipRenderer() { }

    public override void Render(DrawingContext dc, object elem, KeyTipRenderInfo info)
    {
        if (!(elem is ApplicationMenu applicationMenu))
        {
            throw new InvalidOperationException("Renderer can render only objects of type ApplicationMenu while elem type is " + elem.GetType());
        }
        Size renderSize = applicationMenu.Popup.RenderSize;
        foreach (object item in (IEnumerable)applicationMenu.Items)
        {
            UIElement element = item as UIElement;
            if (element != null && element.Visibility == Visibility.Visible && element.IsVisible)
            {
                if (element is Panel)
                {
                    ProcessPanel(element as Panel, dc, info, applicationMenu.Popup, renderSize);
                }
                else
                {
                    ProcessUIElement(element, dc, info, applicationMenu.Popup, renderSize);
                }
            }
        }
        foreach (object item in applicationMenu.MruItems)
        {
            UIElement element = item as UIElement;
            if (element != null && element.Visibility == Visibility.Visible && element.IsVisible)
            {
                if (element is Panel)
                {
                    ProcessPanel(element as Panel, dc, info, applicationMenu.Popup, renderSize);
                }
                else
                {
                    ProcessUIElement(element, dc, info, applicationMenu.Popup, renderSize);
                }
            }
        }
        foreach (object item in applicationMenu.AppItems)
        {
            UIElement element = item as UIElement;
            if (element != null && element.Visibility == Visibility.Visible && element.IsVisible)
            {
                if (element is Panel)
                {
                    ProcessPanel(element as Panel, dc, info, applicationMenu.Popup, renderSize);
                }
                else
                {
                    ProcessUIElement(element, dc, info, applicationMenu.Popup, renderSize);
                }
            }
        }
    }
}
